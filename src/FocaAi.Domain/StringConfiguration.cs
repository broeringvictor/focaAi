namespace FocaAi.Domain;

public static class StringConfiguration
{
    public static SecretsConfiguration Secrets { get; set; } = new();
    public static EmailConfiguration Email { get; set; } = new();
    public static SendGridConfiguration SendGrid { get; set; } = new();
    public static DatabaseConfiguration Database { get; set; } = new();

    public static WebAppConfiguration WebApp { get; set; } = new();

    public static OpenAiConfiguration OpenAi { get; set; } = new();

    public static PaginedConfiguration Pagined { get; set; } = new();

    public static GoogleAuthConfiguration Google { get; set; } = new();
    
    public static AsaasPaymentConfiguration AsaasPayment { get; set; } = new();

    public class DatabaseConfiguration
    {
        public string ConnectionString { get; set; } = string.Empty;
    }

    public class WebAppConfiguration
    {
        public string DefaultUrl { get; set; } = string.Empty;
    }

    public class EmailConfiguration
    {
        public string DefaultFromEmail { get; set; } = "victorbroerings@gmail.com";
        public string DefaultFromName { get; set; } = "FocaAi";
    }

    public class SendGridConfiguration
    {
        public string ApiKey { get; set; } = string.Empty;
    }

    public class SecretsConfiguration
    {
        public string ApiKey { get; set; } = string.Empty;
        public string JwtPrivateKey { get; set; } = string.Empty;
        public string PasswordSaltKey { get; set; } = string.Empty;
    }

    public class OpenAiConfiguration
    {
        public string ApiKey { get; set; } = string.Empty;
    }

    public class PaginedConfiguration
    {
        public int DefaultPageSize { get; set; } = 1;
        public int MaxPageSize { get; set; } = 50;
    }

    public class GoogleAuthConfiguration
    {
        public string ClientId { get; set; } = string.Empty;
        public string ClientSecret { get; set; } = string.Empty;
    }
    
    public class AsaasPaymentConfiguration
    {
        public string ApiKey { get; set; } = string.Empty;
    }
}