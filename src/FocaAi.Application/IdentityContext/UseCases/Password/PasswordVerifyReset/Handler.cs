using System.Security.Claims;
using FocaAi.Application.IdentityContext.UseCases.Auth.Shared.Contracts;
using FocaAi.Application.IdentityContext.UseCases.Password.PasswordVerifyReset.Contracts;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace FocaAi.Application.IdentityContext.UseCases.Password.PasswordVerifyReset;

public class Handler : IRequestHandler<Request, Response>
{
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IRepository _repository;

    public Handler(IRepository repository, IJwtTokenService jwtTokenService)
    {
        _repository = repository;
        _jwtTokenService = jwtTokenService;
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
            return new Response("JWT Bearer is not valid during password reset.", 400);
        }

        var userName = principal?.Identity?.Name;
        if (string.IsNullOrWhiteSpace(userName))
            return new Response("JWT Bearer is not valid during password reset.", 400);

        var user = await _repository.FindByNameAsync(userName);
        if (user is null)
            return new Response("Invalid user.", 400);

        // Optional: check old password first for extra safety
        var oldOk = await _repository.CheckPasswordAsync(user, request.OldPassword);
        if (!oldOk)
            return new Response("Old password is incorrect.", 400);

        IdentityResult result;
        try
        {
            result = await _repository.ResetPasswordAsync(user, request.Token, request.NewPassword);
        }
        catch
        {
            return new Response("Invalid or expired token.", 400);
        }

        if (result.Succeeded)
            return new Response("Password was reset successfully.", 200);

        var errors = string.Join("\n", result.Errors.Select(e => e.Description));
        return new Response(errors, 400);
    }
}