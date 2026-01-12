using CustomerApi.Data;
using CustomerApi.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Testcontainers.PostgreSql;
using Testcontainers.RabbitMq;
using Testcontainers.Redis;

namespace Customer.Api.Tests.Integration;

public class CustomerApiFactory : WebApplicationFactory<IApiMarker>, IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgreSqlContainer =
        new PostgreSqlBuilder()
            .WithDatabase("customerDb")
            .WithUsername("customerAdmin")
            .WithPassword("CustomerAdmin1234!")
            .Build();
    private readonly RedisContainer _redisContainer = 
        new RedisBuilder()
            .WithImage("redis")
            .WithCleanUp(true)
            .Build();
        
    private readonly RabbitMqContainer _rabbitMqContainer =
        new RabbitMqBuilder()
            .WithImage("rabbitmq")
            .WithCleanUp(true)
            .Build();
    
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureLogging(logging =>
        {
            logging.ClearProviders();
        });
        builder.ConfigureTestServices(services =>
        {
            //PostgreSql
            services.RemoveAll<DbContextOptions<CustomerDbContext>>();
            services.RemoveAll<CustomerDbContext>();
            services.AddDbContext<CustomerDbContext>(options =>
                options.UseNpgsql(_postgreSqlContainer.GetConnectionString()));
            
            //Redis
            services.RemoveAll<StackExchange.Redis.ConnectionMultiplexer>();
            services.AddSingleton(_=>
                StackExchange.Redis.ConnectionMultiplexer.Connect(_redisContainer.GetConnectionString()));
            
            //RabbitMQ
            services.RemoveAll<RabbitMQ.Client.IConnectionFactory>();
            services.AddSingleton(_ =>
            {
                var factory = new RabbitMQ.Client.ConnectionFactory
                {
                    Uri = new Uri(_rabbitMqContainer.GetConnectionString())
                };
                return factory;
            });
            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = TestAuthHandler.Scheme;
                options.DefaultChallengeScheme = TestAuthHandler.Scheme;
            })
            .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>(TestAuthHandler.Scheme,_=> { });
        });
    }

    public async Task InitializeAsync()
    {
        //Containers start
        await _postgreSqlContainer.StartAsync();
        // await _redisContainer.StartAsync();
        // await _rabbitMqContainer.StartAsync();
        
        //EF core migrations
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<CustomerDbContext>();
        await db.Database.MigrateAsync();
    }

    public new async Task DisposeAsync()
    {
       //Stop Containers
       await _postgreSqlContainer.DisposeAsync();
       // await _redisContainer.DisposeAsync();
       // await _rabbitMqContainer.DisposeAsync();
    }
}