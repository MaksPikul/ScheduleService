
using System.Data.Common;
using MassTransit;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using SchedulingService.Consumers;
using SchedulingService.Data;
using SchedulingService.Dtos;
using StackExchange.Redis;
using Testcontainers.MsSql;
using Testcontainers.RabbitMq;
using Testcontainers.Redis;

namespace ServiceIntergrationTests;


// Need to seed docker containers

public class TestingWebApplicationFactory: 
    WebApplicationFactory<Program> ,
    IAsyncLifetime
{
    private readonly MsSqlContainer _dbContainer = new MsSqlBuilder()
        .WithImage("")
        .WithPassword("")
        .Build();
    
    private readonly RabbitMqContainer _qContainer =  new RabbitMqBuilder()
        .WithImage("")
        .WithHostname("")
        .WithUsername("")
        .WithPassword("")
        .Build();

    private readonly RedisContainer _cacheContainer = new RedisBuilder()
        .WithImage("")
        .Build();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        
        builder.ConfigureAppConfiguration((context, cfgBuilder) =>
        {
            // since Using Docker TestContainers, Don't need to replace services
            
            var overrides = new Dictionary<string, string>
            {
                ["ConnectionStrings:Redis"] = _cacheContainer.GetConnectionString(),
                ["ConnectionStrings:DefaultConnection"] = _cacheContainer.GetConnectionString(),
                ["RabbitMQ:Hostname"] = _qContainer.Hostname,
                ["RabbitMQ:Username"] = "username",
                ["RabbitMQ:Password"] = "password"
            };
            
            cfgBuilder.AddInMemoryCollection(overrides);
        });
    }
    
    public async Task InitializeAsync()
    {
        await _dbContainer.StartAsync();
        await _qContainer.StartAsync();
        await _cacheContainer.StartAsync();
    }

    public new async Task DisposeAsync()
    {
        await _dbContainer.StopAsync();
        await _qContainer.StopAsync();
        await _cacheContainer.StopAsync();
    }
}