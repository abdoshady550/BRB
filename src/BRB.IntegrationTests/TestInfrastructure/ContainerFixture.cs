using Testcontainers.MsSql;
using Testcontainers.RabbitMq;

namespace BRB.IntegrationTests.TestInfrastructure;

public class ContainerFixture : IAsyncLifetime
{
    private MsSqlContainer? _sqlContainer;
    private RabbitMqContainer? _rabbitMqContainer;

    public string SqlConnectionString { get; private set; } = string.Empty;
    public string RabbitHostName { get; private set; } = "localhost";
    public int RabbitPort { get; private set; } = 5672;

    public async Task InitializeAsync()
    {
        _sqlContainer = new MsSqlBuilder()
            .WithImage("mcr.microsoft.com/mssql/server:2022-latest")
            .WithPassword("StrongPass@123")
            .Build();
        await _sqlContainer.StartAsync();
        SqlConnectionString = _sqlContainer.GetConnectionString();

        _rabbitMqContainer = new RabbitMqBuilder()
            .WithImage("rabbitmq:4-management")
            .Build();
        await _rabbitMqContainer.StartAsync();
        RabbitHostName = _rabbitMqContainer.Hostname;
        RabbitPort = _rabbitMqContainer.GetMappedPublicPort(5672);
    }

    public async Task DisposeAsync()
    {
        if (_sqlContainer is not null)
            await _sqlContainer.DisposeAsync();
        if (_rabbitMqContainer is not null)
            await _rabbitMqContainer.DisposeAsync();
    }
}
