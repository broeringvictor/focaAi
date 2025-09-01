using FocaAi.Application.IdentityContext.UseCases.Profile.Get.Contracts;
using MediatR;

namespace FocaAi.Application.IdentityContext.UseCases.Profile.Get;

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

        var roles = await _repository.GetRolesAsync(user);

        var data = new ResponseData(
            user.UserName!,
            user.FullName,
            user.Email,
            user.PictureUrl,
            user.EmailConfirmed,
            user.CreatedDate,
            user.LastUpdated,
            roles.ToArray()
        );

        return new Response("Perfil obtido com sucesso.", data);
    }
}