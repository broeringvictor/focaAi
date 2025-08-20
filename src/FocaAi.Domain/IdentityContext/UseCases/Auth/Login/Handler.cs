using FocaAi.Domain.IdentityContext.UseCases.Auth.Login.Contracts;
using FocaAi.Domain.IdentityContext.UseCases.Auth.Shared.Contracts;
using MediatR;
using Microsoft.Extensions.Configuration;

namespace FocaAi.Domain.IdentityContext.UseCases.Auth.Login;

public class Handler : IRequestHandler<Request, Response>
{
    private readonly IRepository _authRepository;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IConfiguration _configuration; 

    public Handler(
        IRepository authRepository,
        IJwtTokenService jwtTokenService,
        IConfiguration configuration)
    {
        _authRepository = authRepository;
        _jwtTokenService = jwtTokenService;
        _configuration = configuration;
    }

    public async Task<Response> Handle(Request request, CancellationToken cancellationToken)
    {
        var identityUser = await _authRepository.FindByEmailAsync(request.Data.Email);

        if (identityUser is null)
            return new Response("E-mail ou senha inválidos.", 400);
        
        if (!await _authRepository.IsEmailConfirmedAsync(identityUser))
            return new Response("Seu e-mail ainda não foi confirmado.", 403);

        if (await _authRepository.IsLockedOutAsync(identityUser))
        {
            var lockoutTime = _authRepository.GetDefaultLockoutTimeSpan();
            return new Response($"Sua conta está bloqueada. Tente novamente em {lockoutTime.TotalMinutes} minutos.", 403);
        }

        var loginResult = await _authRepository.CheckPasswordSignInAsync(identityUser, request.Data.Password, request.Data.IsPersistent);

        if (loginResult.Succeeded)
        {
            var roles = await _authRepository.GetRolesAsync(identityUser);

            // **INÍCIO DA REATORAÇÃO (ESTILO FAIL-FAST)**
            // Se as chaves não existirem no appsettings.json, o .Value será nulo,
            // e o int.Parse() lançará uma exceção (ArgumentNullException), interrompendo a execução.
            int accessTokenExpireMins = int.Parse(_configuration.GetSection("Jwt:JWT_TOKEN_EXPIRE_MINS").Value!);
            int refreshTokenExpireDays = int.Parse(_configuration.GetSection("Jwt:REFRESH_TOKEN_EXPIRE_DAYS").Value!);
            // **FIM DA REATORAÇÃO**

            // 2. Gerar ambos os tokens
            var accessToken = _jwtTokenService.GenerateJwtToken(identityUser, roles, accessTokenExpireMins); 
            var refreshToken = _jwtTokenService.GenerateRefreshToken();

            var accessTokenExpires = DateTime.UtcNow.AddMinutes(accessTokenExpireMins);
            var refreshTokenExpires = DateTime.UtcNow.AddDays(refreshTokenExpireDays);

            // 3. Persistir o refresh token no usuário via repositório
            await _authRepository.UpdateUserRefreshTokenAsync(identityUser.Id.ToString(), refreshToken, refreshTokenExpires);

            // 4. Montar a nova ResponseData com todas as informações
            var responseData = new ResponseData(
                Roles: roles.ToArray(),
                AccessToken: accessToken,
                RefreshToken: refreshToken,
                AccessTokenExpires: accessTokenExpires,
                RefreshTokenExpires: refreshTokenExpires
            );

            return new Response(message: "Login realizado com sucesso.", responseData);
        }

        if (loginResult.IsLockedOut)
            return new Response("Conta bloqueada devido a múltiplas tentativas inválidas.", 403);
        
        if (loginResult.IsNotAllowed)
            return new Response("Login não permitido para esta conta. Contate o suporte.", 403);

        return new Response("E-mail ou senha inválidos.", 400);
    }
}