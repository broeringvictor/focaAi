using FocaAi.Application.PaymentContext.Vouncher.Create.Contracts;
using FocaAi.Domain.PaymentContext.Entities;
using MediatR;

namespace FocaAi.Application.PaymentContext.Vouncher.Create;

public sealed class Handler(IRepository repository) : IRequestHandler<Command, Response>
{
    public async Task<Response> Handle(Command request, CancellationToken ct)
    {
        // Garantir unicidade do código
        var existing = await repository.GetVoucherByCodeAsync(request.Code, ct);
        if (existing is not null)
            throw new InvalidOperationException("Já existe um voucher com este código.");

        // Guard mínimo para e-mail vindo dos claims
        if (string.IsNullOrWhiteSpace(request.CreatedByEmail))
            throw new ArgumentException("E-mail do criador é obrigatório.", nameof(request.CreatedByEmail));

        // Cria o voucher conforme VO e regras existentes
        var voucher = Voucher.Create(
            codeRaw: request.Code,
            amount: request.Amount,
            title: request.Title,
            description: request.Description,
            note: request.Note,
            startDateUtc: request.StartDateUtc,
            endDateUtc: request.EndDateUtc,
            createdByEmail: request.CreatedByEmail
        );

        await repository.AddAsync(voucher, ct);
        await repository.SaveChangesAsync(ct);

        var d = voucher.DiscountValidity;
        var data = new ResponseData(
            voucher.Id,
            voucher.Code,
            voucher.Amount,
            d.StartDateUtc,
            d.EndDateUtc,
            voucher.IsActive,
            voucher.IsUsed
        );

        return new Response("Voucher criado com sucesso.", data);
    }
}
