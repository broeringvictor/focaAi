using FocaAi.Domain.IdentityContext.UseCases.User.EmailVerification.Contracts;
using MediatR;

namespace FocaAi.Domain.IdentityContext.UseCases.User.EmailVerification;

public class Handler(IRepository repository) : IRequestHandler<Request, Response>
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

        #region 02. Verifica se o e-mail já foi verificado
        if (user.Email.Verification.IsActive)
        {
            return new Response("Seu e-mail já foi verificado. Você pode fazer login normalmente.", 200);
        }
        #endregion

        #region 03. Verifica se o código não expirou
        if (user.Email.Verification.ExpiresAt < DateTime.UtcNow)
        {
            return new Response("Código de verificação expirado. Solicite um novo código.", 400);
        }
        #endregion

        #region 04. Verifica o código e ativa o e-mail

        try
        {
            user.Email.Verification.Verify(request.Data.VerificationCode);
            repository.Update(user); 
    
            return new Response("E-mail verificado com sucesso! Agora você pode fazer login.", 200);
        }
        catch (Exception e)
        {
            return new Response(e.Message, 400);
        }

        #endregion
    }
}