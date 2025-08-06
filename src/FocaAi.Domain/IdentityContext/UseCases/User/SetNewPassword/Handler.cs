using FocaAi.Domain.IdentityContext.UseCases.User.SetNewPassword.Contracts;
using FocaAi.Domain.IdentityContext.ValueObjects;
using MediatR;

namespace FocaAi.Domain.IdentityContext.UseCases.User.SetNewPassword;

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

        #region 02. Faz a verificação do Reset Password Code
        try
        {
            //TODO: Criar mecanismo para evitar que o usuário tente spamar o código de verificação.

            if(request.Data.VerificationCode != user.Password.ResetCode)
                return new Response("Código de verificação inválido", 400);
            
            user.ChangePassword(request.Data.Password);
            
            // Regenera o código de reset para invalidar o código atual
            user.Password.RegenerateResetCode();
            
            repository.Update(user);
            

            return new Response("Senha alterada com sucesso!", 200);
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