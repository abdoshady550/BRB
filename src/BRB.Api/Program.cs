using BRB.Api.Middleware;
using BRB.Application;
using BRB.Infrastructure;
using BRB.Infrastructure.Persistence;
using JasperFx.CodeGeneration.Model;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Serilog;
using Wolverine;
using Wolverine.RabbitMQ;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, config) =>
{
    config.ReadFrom.Configuration(context.Configuration);
});

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddControllers();

builder.Services.AddOpenApi("v1", options =>
{
    options.AddDocumentTransformer((document, context, ct) =>
    {
        document.Info.Title = "Barber Booking Platform API";
        document.Info.Version = "v1";
        document.Info.Description = "Production-grade barber booking SaaS platform backend.";
        document.Servers =
        [
            new() { Url = "https://localhost:7167", Description = "Local Development" },
        ];
        return Task.CompletedTask;
    });
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.Host.UseWolverine(opts =>
{
    opts.Discovery.IncludeAssembly(typeof(BRB.Application.DependencyInjection).Assembly);

    opts.ServiceLocationPolicy = ServiceLocationPolicy.AllowedButWarn;

    var rabbitConfig = builder.Configuration.GetSection("RabbitMQ");
    opts.UseRabbitMq(rabbit =>
    {
        rabbit.HostName = rabbitConfig["HostName"] ?? "localhost";
        if (int.TryParse(rabbitConfig["Port"], out var port)) rabbit.Port = port;
        rabbit.VirtualHost = rabbitConfig["VirtualHost"] ?? "/";
        rabbit.UserName = rabbitConfig["UserName"] ?? "guest";
        rabbit.Password = rabbitConfig["Password"] ?? "guest";
    }).AutoProvision();

    opts.PublishAllMessages().ToRabbitTopics("brb.events", exchange =>
    {
        exchange.BindTopic("notification.#").ToQueue("brb.notifications");
        exchange.BindTopic("payment.#").ToQueue("brb.payments");
        exchange.BindTopic("booking.#").ToQueue("brb.bookings");
        exchange.BindTopic("wallet.#").ToQueue("brb.wallets");
    });

    opts.ListenToRabbitQueue("brb.notifications");
    opts.ListenToRabbitQueue("brb.payments");
    opts.ListenToRabbitQueue("brb.bookings");
    opts.ListenToRabbitQueue("brb.wallets");
});

builder.Services.Configure<HostOptions>(o => o.BackgroundServiceExceptionBehavior = BackgroundServiceExceptionBehavior.Ignore);
builder.Services.AddHealthChecks();

var app = builder.Build();

app.UseMiddleware<CorrelationIdMiddleware>();
app.UseMiddleware<RequestLoggingMiddleware>();
app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseSerilogRequestLogging();
app.UseHttpsRedirection();

app.UseCors("AllowAll");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

    app.MapOpenApi();
    app.MapScalarApiReference(options =>
    {
        options.WithTitle("Barber Booking API")
                .WithTheme(ScalarTheme.Mars);
    });

app.MapHealthChecks("/health");

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();

    var seeder = scope.ServiceProvider.GetRequiredService<DataSeeder>();
    await seeder.SeedAsync();
}

app.Run();

public partial class Program { }
