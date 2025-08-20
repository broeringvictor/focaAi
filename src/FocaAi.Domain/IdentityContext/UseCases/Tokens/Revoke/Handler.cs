using FocaAi.Domain.IdentityContext.UseCases.Auth.Shared.Contracts;
using MediatR;

namespace FocaAi.Domain.IdentityContext.UseCases.Tokens.Revoke
{
    public class Handler : IRequestHandler<Request, Response>
    {
        private readonly FocaAi.Domain.IdentityContext.UseCases.Tokens.Revoke.Contracts.IRepository _repository;
        private readonly IJwtTokenService _jwtTokenService;

        public Handler(FocaAi.Domain.IdentityContext.UseCases.Tokens.Revoke.Contracts.IRepository repository, IJwtTokenService jwtTokenService)
        {
            _repository = repository;
            _jwtTokenService = jwtTokenService;
        }

        public async Task<Response> Handle(Request request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.JwtToken))
                return new Response("JWT não fornecido.", 400);

            var principal = _jwtTokenService.GetPrincipalFromExpiredToken(request.JwtToken);
            var userName = principal.Identity?.Name;
            if (string.IsNullOrWhiteSpace(userName))
                return new Response("JWT inválido.", 401);

            var user = await _repository.FindByNameAsync(userName);
            if (user is null)
                return new Response("Usuário inválido.", 401);

            var ok = await _repository.ClearRefreshTokenAsync(user);
            if (!ok)
                return new Response("Falha ao revogar o token.", 500);

            return new Response("JWT revogado com sucesso.", 200);
        }
    }
}
