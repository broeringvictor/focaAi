namespace FocaAi.Application.IdentityContext.UseCases.Profile.Get;

public record ResponseData(
    string UserName,
    string? FullName,
    string? Email,
    string? PictureUrl,
    bool EmailConfirmed,
    DateTime? CreatedDate,
    DateTime? LastUpdated,
    string[] Roles
);

public class Response : Domain.SharedContext.UseCases.Response
{
    protected Response()
    {
    }

    public Response(string message, int statusCode)
    {
        Message = message;
        StatusCode = statusCode;
    }

    public Response(string message, ResponseData data)
    {
        Message = message;
        StatusCode = 200;
        Data = data;
    }

    public ResponseData? Data { get; set; }
}