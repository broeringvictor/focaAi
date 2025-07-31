using System.Text.Json.Serialization;
using MediatR;

namespace FocaAi.Domain.IdentityContext.UseCases.Authenticate;


public record Request(AuthenticateDto Data) : IRequest<Response>;