using FocaAi.Domain.IdentityContext.UseCases.User.SendResetPasswordCode.Contracts;
using MediatR;

namespace FocaAi.Domain.IdentityContext.UseCases.User.SendResetPasswordCode;

public class Handler(IRepository repository, IService service) : IRequestHandler<Request, Response>
{
    public async Task<Response> Handle(Request request, CancellationToken cancellationToken)
    {

        #region 01. Recupera o perfil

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
        #region 02. Envia o código de verificação

        try
        {
            
            await service.SendVerificationEmailAsync(user, cancellationToken);
        }
        catch (Exception e)
        {

            return new Response(e.Message, 400);
        }

        #endregion
        
        return new Response("E-mail enviado com sucesso!", 200);
    }
}