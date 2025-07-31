using FocaAi.Domain.IdentityContext.UseCases.User.CreateUser.Contracts;
using FocaAi.Domain.IdentityContext.ValueObjects;
using MediatR;

namespace FocaAi.Domain.IdentityContext.UseCases.User.CreateUser;

public class Handler : IRequestHandler<Request, Response>
{
    private readonly IRepository _repository;
    private readonly IService _service;

    public Handler(IRepository repository, IService service)
    {
        _repository = repository;
        _service = service;
    }

    public async Task<Response> Handle(Request request, CancellationToken cancellationToken)
    {

        #region 02. Recupera o perfil

        Entities.User user;
        Email email;
        Password password;
        
        try
        {
            email = new Email(request.Data.Email);
            password = new Password(request.Data.Password);
            user = new Entities.User(request.Data.FullName, email, password);
        }
        catch (Exception ex)
        {
            return new Response(ex.Message, 400);
        }
        #endregion

        #region 03. Verifica se o usuário existe no banco

        try
        {
            var exists = await _repository.AnyAsync(request.Data.Email, cancellationToken);
            if (exists)
                return new Response("Este E-mail já está em uso", 400);
        }
        catch
        {
            return new Response("Falha ao verificar E-mail cadastrado", 500);
        }

        #endregion
        
        #region 03. Checa se a senha é válida

        if (!user.Password.Challenge(request.Data.Password))
            return new Response("Usuário ou senha inválidos", 400);

        #endregion
        
        #region 04. Persiste os dados

        try
        {
            await _repository.SaveAsync(user, cancellationToken);
        }
        catch
        {
            return new Response("Falha ao persistir dados", 500);
        }

        #endregion
        #region 05. Envia E-mail de ativação
        
        try
        {
            await _service.SendVerificationEmailAsync(user, cancellationToken);
        }
        catch
        {
            // Do nothing
        }

        #endregion

        return new Response(
            "Conta criada",
            new ResponseData(user.Id.ToString(), user.FullName, user.Email));
    }

        
}