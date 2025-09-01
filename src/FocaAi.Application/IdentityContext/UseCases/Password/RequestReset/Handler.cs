using System.Security.Claims;
using FocaAi.Application.IdentityContext.Enums;
using FocaAi.Application.IdentityContext.UseCases.Auth.Shared.Contracts;
using FocaAi.Application.IdentityContext.UseCases.Password.RequestReset.Contracts;
using FocaAi.Application.Shared.Contracts;
using MediatR;

namespace FocaAi.Application.IdentityContext.UseCases.Password.RequestReset;

public class Handler : IRequestHandler<Request, Response>
{
    private readonly IEmailService _emailService;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IRepository _repository;

    public Handler(IRepository repository, IJwtTokenService jwtTokenService, IEmailService emailService)
    {
        _repository = repository;
        _jwtTokenService = jwtTokenService;
        _emailService = emailService;
    }

    public async Task<Response> Handle(Request request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.JwtToken))
            return new Response("JWT token is required.", 400);

        ClaimsPrincipal principal;
        try
        {
            principal = _jwtTokenService.GetPrincipalFromExpiredToken(request.JwtToken);
        }
        catch
        {
            return new Response("JWT Bearer is not valid during password request.", 400);
        }

        var userName = principal?.Identity?.Name;
        if (string.IsNullOrWhiteSpace(userName))
            return new Response("JWT Bearer is not valid during password request.", 400);

        var user = await _repository.FindByNameAsync(userName);
        if (user is null)
            return new Response("Invalid user.", 400);

        var token = await _repository.GeneratePasswordResetTokenAsync(user);

        await _emailService.SendTransactionalEmailAsync(new EmailRequest(user, EmailType.PasswordReset, token));

        return new Response($"A password reset request has been sent to user - {userName}.", 200);
    }
}