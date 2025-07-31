namespace FocaAi.Domain.IdentityContext.UseCases.Authenticate;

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

    public Response(string message, ResponseData data)
    {
        Message = message;
        StatusCode = 201;
        Data = data;
    }

    public ResponseData? Data { get; set; }
}

public record ResponseData(string Id, string FullName, string Token , string[] Roles, string Email);