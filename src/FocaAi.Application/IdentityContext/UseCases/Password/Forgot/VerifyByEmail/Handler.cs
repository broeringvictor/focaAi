using FocaAi.Application.IdentityContext.UseCases.Password.Forgot.VerifyByEmail.Contracts;
using MediatR;

namespace FocaAi.Application.IdentityContext.UseCases.Password.Forgot.VerifyByEmail;

public class Handler : IRequestHandler<Request, Response>
{
    private readonly IRepository _repository;

    public Handler(IRepository repository)
    {
        _repository = repository;
    }

    public async Task<Response> Handle(Request request, CancellationToken cancellationToken)
    {
        var data = request.Data;
        if (string.IsNullOrWhiteSpace(data.Email) || string.IsNullOrWhiteSpace(data.Token) ||
            string.IsNullOrWhiteSpace(data.NewPassword))
            return new Response("Dados inválidos.", 400);

        var user = await _repository.FindByEmailAsync(data.Email);
        if (user is null)
            return new Response("Token inválido ou expirado.", 400);

        try
        {
            var result = await _repository.ResetPasswordAsync(user, data.Token, data.NewPassword);
            if (result.Succeeded)
                return new Response("Senha redefinida com sucesso.", 200);

            var errors = string.Join("\n", result.Errors.Select(e => e.Description));
            return new Response(errors, 400);
        }
        catch
        {
            return new Response("Token inválido ou expirado.", 400);
        }
    }
}