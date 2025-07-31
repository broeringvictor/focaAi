using System.Text.Json.Serialization;
using FocaAi.Domain.IdentityContext.UseCases.Authenticate;
using FocaAi.Domain.IdentityContext.UseCases.User.CreateUser;

namespace FocaAi.WebApi;

[JsonSerializable(typeof(FocaAi.Domain.IdentityContext.UseCases.User.CreateUser.Request))]
[JsonSerializable(typeof(FocaAi.Domain.IdentityContext.UseCases.User.CreateUser.Response))]
[JsonSerializable(typeof(CreateUserDto))]
[JsonSerializable(typeof(FocaAi.Domain.IdentityContext.UseCases.Authenticate.Request))]
[JsonSerializable(typeof(FocaAi.Domain.IdentityContext.UseCases.Authenticate.Response))]
[JsonSerializable(typeof(AuthenticateDto))]
[JsonSerializable(typeof(FocaAi.Domain.IdentityContext.UseCases.Authenticate.ResponseData))]
[JsonSerializable(typeof(FocaAi.Domain.IdentityContext.UseCases.User.CreateUser.ResponseData))]
public partial class AppJsonContext : JsonSerializerContext
{
}