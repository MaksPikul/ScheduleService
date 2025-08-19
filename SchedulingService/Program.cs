using System.Security.Claims;
using MassTransit;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.IdentityModel.Tokens;
using SchedulingService.Config;
using SchedulingService.Consumers;
using SchedulingService.Data;
using SchedulingService.Dtos;
using SchedulingService.Exceptions;
using SchedulingService.Models;
using SchedulingService.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services
    .AddIdentity<AppUser, IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>();

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme =
        options.DefaultChallengeScheme =
            options.DefaultForbidScheme =
                options.DefaultScheme =
                    options.DefaultSignInScheme =
                        options.DefaultSignOutScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuer = builder.Configuration["JWT:Issuer"],
        ValidateAudience = true,
        ValidAudience = builder.Configuration["JWT:Audience"],
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(
            System.Text.Encoding.UTF8.GetBytes(builder.Configuration["JWT:SigningKey"])
        )
    };
    
    options.Events = new JwtBearerEvents
    {
        OnTokenValidated = context =>
        {
            var claimsIdentity = context.Principal?.Identity as ClaimsIdentity;

            var userId = claimsIdentity?.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
            {
                // Fail authentication if no userId
                context.Fail("Token must contain a valid 'userId' claim.");
            }

            return Task.CompletedTask;
        }
    };
});



builder.Services.AddOptions<RabMqConfig>()
    .Bind(builder.Configuration.GetSection("RabbitMQ"))
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

builder.Services.AddStackExchangeRedisCache(options =>
{
    string connectionString = builder.Configuration.GetConnectionString("Redis") ??
        throw new InvalidOperationException("Redis connection string is missing");
    
    options.Configuration = connectionString;
});

// https://masstransit.io/documentation/configuration
builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<StorePostConsumer>();
    x.AddConsumer<DeletePostConsumer>();
    
    x.AddDelayedMessageScheduler();
        
    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host("", "", h =>
        {
            h.Username("");
            h.Password("");
        });

        cfg.ReceiveEndpoint("schedule", ep =>
        {
            ep.Bind("");
            ep.Bind<PostUploadDto>();
        });
        
        cfg.ReceiveEndpoint("mark-deleted", ep =>
        {
            ep.Bind("");
            ep.Bind<PostDeleteDto>();
        });
        
        cfg.ConfigureEndpoints(context);
    });
});

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// Never Before Seen Decorator Pattern on the repository
builder.Services.AddScoped<IPostRepo>(provider => {
    
    var context = provider.GetRequiredService<AppDbContext>();
    var cache = provider.GetRequiredService<IDistributedCache>();
    var logger = provider.GetRequiredService<ILogger<CachedPostRepo>>();

    return new CachedPostRepo(
        new PostRepo(context),
        cache,
        logger
    );
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseExceptionHandler();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

public partial class Program {}