using FocaAi.Application.IdentityContext.UseCases.Profile.Update.Contracts;
using MediatR;

namespace FocaAi.Application.IdentityContext.UseCases.Profile.Update;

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
            return new Response("Usuário não autenticado.", 401);

        var user = await _repository.FindByNameAsync(request.UserName);
        if (user is null)
            return new Response("Usuário não encontrado.", 404);

        var hasChanges = false;

        if (!string.IsNullOrWhiteSpace(request.Data.FullName) && request.Data.FullName != user.FullName)
        {
            user.FullName = request.Data.FullName;
            hasChanges = true;
        }

        if (!string.IsNullOrWhiteSpace(request.Data.Email) && request.Data.Email != user.Email)
        {
            var emailInUse = await _repository.IsEmailInUseByAnotherAsync(request.Data.Email!, request.UserName);
            if (emailInUse)
                return new Response("E-mail já está em uso por outro usuário.", 400);

            user.Email = request.Data.Email;
            hasChanges = true;
        }

        if (request.Data.PictureUrl != null && request.Data.PictureUrl != user.PictureUrl)
        {
            user.PictureUrl = request.Data.PictureUrl;
            hasChanges = true;
        }

        if (!hasChanges)
            return new Response("Nenhuma alteração detectada.", 200);

        user.LastUpdated = DateTime.UtcNow;

        var result = await _repository.UpdateAsync(user);
        if (result.Succeeded)
            return new Response("Detalhes atualizados com sucesso.", 200);

        var errors = string.Join("\n", result.Errors.Select(e => e.Description));
        return new Response(errors, 400);
    }
}