namespace FocaAi.Domain.IdentityContext.UseCases.Auth.Login;

public record ResponseData(
    string[] Roles,
    string AccessToken,
    string RefreshToken,
    DateTime AccessTokenExpires,
    DateTime RefreshTokenExpires
);
    
public class Response : SharedContext.UseCases.Response
{
    public ResponseData? Data { get; set; }
    
    protected Response() { }
    
    public Response(string message, int statusCode)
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
}