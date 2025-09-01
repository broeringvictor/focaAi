using FocaAi.Application.IdentityContext.UseCases.Email.ConfirmEmail.Contracts;
using MediatR;

namespace FocaAi.Application.IdentityContext.UseCases.Email.ConfirmEmail;

public class Handler : IRequestHandler<Request, Response>
{
    private readonly IRepository _repository;

    public Handler(IRepository repository)
    {
        _repository = repository;
    }

    public async Task<Response> Handle(Request request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.UserName))
            return new Response("Nome de usuário é obrigatório.", 400);
        if (string.IsNullOrWhiteSpace(request.Token))
            return new Response("Token é obrigatório.", 400);

        var user = await _repository.FindByNameAsync(request.UserName);
        if (user is null)
            return new Response("Invalid credentials supplied.", 400);
        if (user.EmailConfirmed)
            return new Response("Email já confirmado.", 400);
        var result = await _repository.ConfirmEmailAsync(user, request.Token);
        if (result.Succeeded)
            return new Response("Email confirmation successful, you can now login.", 200);

        var errors = string.Join("\n", result.Errors.Select(e => e.Description));
        return new Response(errors, 400);
    }
}