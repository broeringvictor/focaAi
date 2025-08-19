using System;
using System.Net.Http;
using FocaAi.WebApi.IntegrationTests.Support;
using Xunit;

namespace FocaAi.WebApi.IntegrationTests.Support;

public class HttpClientFixture : IDisposable
{
    public TestWebAppFactory Factory { get; }
    public HttpClient Client { get; }

    public HttpClientFixture()
    {
        Factory = new TestWebAppFactory();
        Client = Factory.CreateClient(new Microsoft.AspNetCore.Mvc.Testing.WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });
    }

    public void Dispose()
    {
        Client.Dispose();
        Factory.Dispose();
    }
}

[CollectionDefinition(nameof(IntegrationCollection))]
public class IntegrationCollection : ICollectionFixture<HttpClientFixture> { }

