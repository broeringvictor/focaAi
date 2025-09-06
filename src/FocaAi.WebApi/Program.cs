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
using FocaAi.WebApi.Middleware;
using System.IO;

var builder = WebApplication.CreateSlimBuilder(args);

// Bind performance logging options (optional section)
builder.Services.Configure<PerformanceLoggingOptions>(builder.Configuration.GetSection("PerformanceLogging"));

// Garantir diretórios de logs (produção e desenvolvimento) antes de configurar Serilog
try
{
    var baseDir = AppContext.BaseDirectory;
    string[] logDirs =
    [
        Path.Combine(baseDir, "logs"),
        Path.Combine(baseDir, "logs", "dev"),
        Path.Combine(baseDir, "logs", "dev", "json")
    ];
    foreach (var d in logDirs)
    {
        if (!Directory.Exists(d)) Directory.CreateDirectory(d);
    }
}
catch { /* Se falhar, Serilog tentará criar depois; ignoramos para não bloquear startup */ }

#region 1. Registro de Serviços (Dependency Injection)

// Adiciona serviços de configuração essenciais como Logging e CORS
builder.Services.AddServicesLogging(builder); // Configura o Serilog
builder.Services.AddCORsServices(builder.Configuration); // Adiciona a política de CORS "AllowSpecificOrigins"

// Adiciona serviços de API, como Documentação (OpenAPI/Scalar)
builder.Services.OpenApiServices(); // Configura o OpenAPI/Scalar

// Adiciona os handlers principais da aplicação (Banco de Dados, MediatR, OpenAI, etc.)
builder.AddBuilderHandler();

// Adiciona o contexto de Identidade, Autenticação JWT e E-mail
builder.Services.AddServicesJwtIdentity(builder.Configuration);


// Adiciona os contextos de domínio específicos
builder.Services.AddApplicationServices(builder.Configuration);


// Required for AuthService (revoked-token cache) and email helpers using HttpContext
builder.Services.AddMemoryCache();
builder.Services.AddHttpContextAccessor();

// Output Caching (required by app.UseOutputCache())
builder.Services.AddOutputCache();

#endregion

#region 2. Construção da Aplicação

var app = builder.Build();

// Loga quando a aplicação iniciar (útil pois CreateSlimBuilder não mostra "Now listening on...")
app.Lifetime.ApplicationStarted.Register(() =>
{
    var urls = app.Urls?.Any() == true ? string.Join(", ", app.Urls) : "http://localhost:5000; https://localhost:5001";
    app.Logger.LogInformation("FocaAi.WebApi iniciado. Ambiente: {Env}. Escutando em: {Urls}",
        app.Environment.EnvironmentName, urls);
});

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

#endregion

#region 5. Execução da Aplicação

app.Run();

#endregion

// Necessário para testes de integração
public partial class Program
{
}