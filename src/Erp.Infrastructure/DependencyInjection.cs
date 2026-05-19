using Erp.Application.Abstractions;
using Erp.Domain.Trucks.StateMachine;
using Erp.Domain.Trucks.States;
using Erp.Infrastructure.Persistence;
using Erp.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Erp.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<AppDbContext>(options => options.UseSqlite(connectionString));
        services.AddScoped<ITruckRepository, TruckRepository>();

        services.AddSingleton<ITruckState, OutOfServiceTruckState>();
        services.AddSingleton<ITruckState, LoadingTruckState>();
        services.AddSingleton<ITruckState, ToJobTruckState>();
        services.AddSingleton<ITruckState, AtJobTruckState>();
        services.AddSingleton<ITruckState, ReturningTruckState>();
        services.AddSingleton<ITruckStateResolver, TruckStateResolver>();
        services.AddSingleton<ITruckStateMachine, TruckStateMachine>();

        return services;
    }
}