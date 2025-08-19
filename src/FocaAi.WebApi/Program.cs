//   Ponto de entrada da aplicação (Entry Point).
//   Este arquivo é responsável por configurar e inicializar a aplicação web, incluindo:
//   1. Registro de Serviços: Configuração da injeção de dependência para todos os serviços da aplicação.
//   2. Construção da Aplicação: Criação da instância da aplicação web.
//   3. Pipeline de Middleware: Definição da ordem em que as requisições HTTP são processadas.
//   4. Mapeamento de Endpoints: Definição das rotas da API.
//   5. Execução da Aplicação: Inicialização do servidor web.


using FocaAi.WebApi.Extensions;
using FocaAi.WebApi.Extensions.AppBuilder;
using FocaAi.WebApi.Extensions.ServiceBuilder;




var builder = WebApplication.CreateSlimBuilder(args);

#region 1. Registro de Serviços (Dependency Injection)

// Adiciona serviços de configuração essenciais como Logging e CORS
builder.Services.AddServicesLogging(builder); // Configura o Serilog
builder.Services.AddCORsServices(builder.Configuration); // Adiciona a política de CORS "AllowSpecificOrigins"

// Adiciona serviços de API, como Documentação (OpenAPI/Scalar)
builder.Services.OpenApiServices(); // Configura o OpenAPI/Scalar

// Adiciona os handlers principais da aplicação (Banco de Dados, MediatR, OpenAI, etc.)
builder.AddBuilderHandler(); // Método que agrupa várias configurações

// Adiciona o contexto de Identidade, Autenticação JWT e E-mail
builder.Services.AddServicesJwtIdentity(builder.Configuration);
builder.Services.AddEmailSender(builder.Configuration); //

// Adiciona os contextos de domínio específicos
builder.Services.AddStudyContext(); // Registra repositórios e serviços do domínio 'Study'
builder.Services.AddInternalContext(); // Registra serviços para endpoints internos de desenvolvimento

#endregion

#region 2. Construção da Aplicação

var app = builder.Build();

#endregion

#region 3. Configuração do Pipeline de Middleware

// O método ConfigureMiddleware centraliza toda a configuração de pipeline (CORS, Auth, Cache, etc.)
app.ConfigureMiddleware(app.Environment); // Contém UseCors, UseAuthentication, UseAuthorization, etc. na ordem correta

#endregion

#region 4. Mapeamento de Endpoints

// Configura a UI do OpenAPI (Scalar)
app.AppOpenApiConfig(); // Configura a UI do Scalar e o redirecionamento da rota "/"

// Mapeia todos os endpoints de autenticação e da aplicação
app.ConfigureEndpoints(); // Mapeia todos os endpoints de autenticação (Login, Admin, Lockout, etc.)
app.MapStudyApiV1(); // Mapeia os endpoints do domínio 'Study'
app.MapInternalDevEndpoints(); // Mapeia os endpoints de desenvolvimento

#endregion

#region 5. Execução da Aplicação

app.Run();

#endregion

// Necessário para testes de integração
public partial class Program { }