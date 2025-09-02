using FocaAi.Application.IdentityContext.Profile.Update.Contracts;
using MediatR;

namespace FocaAi.Application.IdentityContext.Profile.Update;

public class Handler : IRequestHandler<Command, Response>
{
    private readonly IRepository _repository;

    public Handler(IRepository repository)
    {
        _repository = repository;
    }

    public async Task<Response> Handle(Command command, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(command.UserName))
            return new Response("Usuário não autenticado.", 401);

        var user = await _repository.FindByNameAsync(command.UserName);
        if (user is null)
            return new Response("Usuário não encontrado.", 404);

        var hasChanges = false;

        if (!string.IsNullOrWhiteSpace(command.Data.FullName) && command.Data.FullName != user.FullName)
        {
            user.FullName = command.Data.FullName;
            hasChanges = true;
        }

        if (!string.IsNullOrWhiteSpace(command.Data.Email) && command.Data.Email != user.Email)
        {
            var emailInUse = await _repository.IsEmailInUseByAnotherAsync(command.Data.Email!, command.UserName);
            if (emailInUse)
                return new Response("E-mail já está em uso por outro usuário.", 400);

            user.Email = command.Data.Email;
            hasChanges = true;
        }

        if (command.Data.PictureUrl != null && command.Data.PictureUrl != user.PictureUrl)
        {
            user.PictureUrl = command.Data.PictureUrl;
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