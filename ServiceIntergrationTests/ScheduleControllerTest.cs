using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using ServiceIntergrationTests.Handlers;

namespace ServiceIntergrationTests;

public class ScheduleControllerTest : IClassFixture<TestingWebApplicationFactory>
{
    
    private readonly TestingWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public ScheduleControllerTest(TestingWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }
    
    [Fact]
    public void AuthedGet_ScheduledPosts_ReturnPostsObject()
    {
        _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureTestServices(services =>
                {
                    services.AddAuthentication(defaultScheme: "TestScheme")
                        .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>(
                            "TestScheme", options => { });
                });
            })
            .CreateClient(new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false,
            });
        
        
    }

    [Fact]
    public void NOTAuthedGet_ScheduledPosts_Returns400()
    {
        
    }
}