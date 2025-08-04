namespace FocaAi.Domain.IdentityContext.UseCases.User.SendResetPasswordCode;

public class Response : SharedContext.UseCases.Response
{
    protected Response()
    {
    }

    public Response(
        string message, 
        int statusCode)
        
    {
        Message = message;
        StatusCode = statusCode;
    }



    
}

