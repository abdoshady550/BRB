using BRB.Application.Common.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BRB.IntegrationTests.TestInfrastructure;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly ContainerFixture _containers;
    private readonly string _databaseName;

    public CustomWebApplicationFactory(ContainerFixture containers)
    {
        _containers = containers;
        _databaseName = $"BRB_Test_{Guid.NewGuid():N}";
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        var sqlConn = new Microsoft.Data.SqlClient.SqlConnectionStringBuilder(
            _containers.SqlConnectionString)
        {
            InitialCatalog = _databaseName
        }.ConnectionString;

        builder.ConfigureAppConfiguration((context, config) =>
        {
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = sqlConn,
                ["RabbitMQ:HostName"] = _containers.RabbitHostName,
                ["RabbitMQ:Port"] = _containers.RabbitPort.ToString(),
                ["Serilog:MinimumLevel:Default"] = "Warning",
            });
        });

        builder.ConfigureServices(services =>
        {
            var jwtDescriptor = services.SingleOrDefault(s => s.ServiceType == typeof(IJwtService));
            if (jwtDescriptor is not null)
                services.Remove(jwtDescriptor);
            services.AddScoped<IJwtService, TestJwtService>();
        });
    }
}
