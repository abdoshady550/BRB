using BRB.Application.Common.Mappings;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace BRB.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        MappingConfig.Configure();

        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

        return services;
    }
}
