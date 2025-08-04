using MediatR;

namespace FocaAi.Domain.IdentityContext.UseCases.User.SetNewPassword;


public record Request(SetNewPasswordDto Data) : IRequest<Response>;