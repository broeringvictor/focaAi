using FocaAi.Domain.IdentityContext.UseCases.User.ResendVerification.Contracts;
using MediatR;

namespace FocaAi.Domain.IdentityContext.UseCases.User.ResendVerification;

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

        #region 02. Limita o número de requisições

        try
        {
            if (user.Email.Verification.IsActive)
            {
                return new Response("Você já verificou seu e-mail, pode ficar tranquilo e entrar no sistema.",
                    200);
            }

            if (user.Email.Verification.ExpiresAt.HasValue)
            {
                DateTime now = DateTime.UtcNow;
                DateTime? minimumTimeForNextRequest = user.Email.Verification.ExpiresAt.Value.AddMinutes(-4);
                if (now < minimumTimeForNextRequest)
                {
                    return new Response("Você já solicitou um código de verificação recentemente. Tente novamente mais tarde.",
                        429);
                }
            }
        }
        catch (Exception e)
        {
            return new Response("Não foi possível seu antigo código", 500);
        }


        #endregion

        #region 03. Gera um novo código de verificação

        try
        {

            user.Email.ResendVerification();
            repository.Update(user);

        }
        catch (Exception e)
        {
            // Captura as exceções de negócio lançadas pelo ValueObject
            // e as retorna como um Bad Request (400), pois o erro foi do cliente.
            return new Response(e.Message, 400);
        }

        #endregion

        #region 04. Envia o e-mail de verificação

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
