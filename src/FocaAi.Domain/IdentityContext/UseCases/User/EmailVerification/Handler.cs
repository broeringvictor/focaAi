using FocaAi.Domain.IdentityContext.UseCases.User.EmailVerification.Contracts;
using MediatR;

namespace FocaAi.Domain.IdentityContext.UseCases.User.EmailVerification;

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

        #region 02. Faz a verificação do e-mail
        try
        {
            // Código de verificação é chegado no ValueObject EmailVerification, se ele não lançar nenhuma exceção
            // é porque o código é válido.
            user.Email.Verification.Verify(request.Data.VerificationCode);
            repository.Update(user); 
            

            return new Response("E-mail verificado com sucesso!", 200);
        }
        catch (Exception e)
        {
            // Captura as exceções de negócio lançadas pelo ValueObject
            // e as retorna como um Bad Request (400), pois o erro foi do cliente.
            return new Response(e.Message, 400);
        }
        #endregion
    }
}