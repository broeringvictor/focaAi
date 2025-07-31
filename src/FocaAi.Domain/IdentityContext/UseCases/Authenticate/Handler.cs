using FocaAi.Domain.IdentityContext.UseCases.Authenticate.Contracts;
using MediatR;

namespace FocaAi.Domain.IdentityContext.UseCases.Authenticate;

public class Handler(IRepository repository) : IRequestHandler<Request, Response>
{
    public async Task<Response> Handle(Request request, CancellationToken cancellationToken)
    {

        #region 02. Recupera o perfil

        Entities.User? user;
        try
        {
            user = await repository.GetUserByEmailAsync(request.Data.Email, cancellationToken);
            if (user is null)
                return new Response("Perfil não encontrado", 404);
        }
        catch (Exception e)
        {
            return new Response("Não foi possível recuperar seu perfil", 500);
        }

        #endregion

        #region 03. Checa se a senha é válida

        if (!user.Password.Challenge(request.Data.Password))
            return new Response("Usuário ou senha inválidos", 400);

        #endregion

        #region 04. Checa se a conta está verificada

        try
        {
            if (!user.Email.Verification.IsActive)
                return new Response("Conta inativa", 400);
        }
        catch
        {
            return new Response("Não foi possível verificar seu perfil", 500);
        }

        #endregion

        #region 05. Retorna os dados

        try
        {
            var data = new ResponseData(
                user.Id.ToString(),
                user.FullName,
                String.Empty, 
                user.Roles.Select(x => x.Name).ToArray(),
                user.Email
            );

            return new Response(string.Empty, data);
        }
        catch
        {
            return new Response("Não foi possível obter os dados do perfil", 500);
        }

        #endregion
    }
}