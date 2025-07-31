using System.Text.Json.Serialization;
using MediatR;

namespace FocaAi.Domain.IdentityContext.UseCases.User.CreateUser;


public record Request(CreateUserDto Data) : IRequest<Response>;