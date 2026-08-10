using ExpenseService.Application.Interfaces;
using ExpenseService.Domain.Services;
using ExpenseService.Infrastructure.ExternalServices;
using ExpenseService.Infrastructure.Persistence;
using ExpenseService.Infrastructure.Persistence.Repositories;
using ExpenseService.Infrastructure.Storage;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ExpenseService.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ExpenseDbContext>(options =>
            options.UseNpgsql(
                configuration.GetConnectionString("ExpenseDatabase"),
                npgsqlOptions => npgsqlOptions.MigrationsHistoryTable("__EFMigrationsHistory", "expenses")));

        services.Configure<TripServiceOptions>(configuration.GetSection(TripServiceOptions.SectionName));

        services.AddScoped<IExpenseRepository, ExpenseRepository>();
        services.AddScoped<IExpenseParticipantRepository, ExpenseParticipantRepository>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<IExpenseAttachmentRepository, ExpenseAttachmentRepository>();
        services.AddScoped<ISettlementPaymentRepository, SettlementPaymentRepository>();
        services.AddScoped<IAuditLogRepository, AuditLogRepository>();

        services.AddSingleton<IFileStorage, LocalFileStorage>();

        services.AddHttpClient<ITripValidationService, TripValidationService>((sp, client) =>
        {
            var options = sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<TripServiceOptions>>().Value;
            client.BaseAddress = new Uri(options.BaseUrl);
        });

        return services;
    }
}
