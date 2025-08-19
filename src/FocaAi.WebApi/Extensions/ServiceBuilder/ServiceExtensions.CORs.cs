namespace FocaAi.WebApi.Extensions.ServiceBuilder
{
    public static class ServiceExtensionsCoRs
    {
        public static void AddCORsServices(this IServiceCollection services, IConfiguration configuration)
        {
            // retrieve the list of allowed origins from the configuration
            var corsWhitelistedDomains = configuration.GetSection("CORsWhitelistedDomains").Get<string[]>();

            // configure CORS
            services.AddCors(options =>
            {
                options.AddPolicy("AllowSpecificOrigins",
                    policyBuilder =>
                    {
                        // apply the allowed origins from the configuration
                        if (corsWhitelistedDomains != null)
                            policyBuilder.WithOrigins(corsWhitelistedDomains)
                                .AllowAnyMethod() // Allow all HTTP methods
                                .AllowAnyHeader() // Allow all headers
                                .AllowCredentials(); // Allow credentials (cookies)
                    });
            });

            services.AddCors();
        }
    }
}
