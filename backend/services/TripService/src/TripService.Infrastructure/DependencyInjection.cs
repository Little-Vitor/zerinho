using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using TripService.Application.Interfaces;
using TripService.Domain.Services;
using TripService.Infrastructure.ExternalServices;
using TripService.Infrastructure.Messaging;
using TripService.Infrastructure.Persistence;
using TripService.Infrastructure.Persistence.Repositories;
using TripService.Infrastructure.Security;
using TripService.Infrastructure.Storage;

namespace TripService.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<TripDbContext>(options =>
            options.UseNpgsql(
                configuration.GetConnectionString("TripDatabase"),
                npgsqlOptions => npgsqlOptions.MigrationsHistoryTable("__EFMigrationsHistory", "trips")));

        services.Configure<RabbitMqOptions>(configuration.GetSection(RabbitMqOptions.SectionName));
        services.Configure<UserServiceOptions>(configuration.GetSection(UserServiceOptions.SectionName));

        services.AddScoped<ITripRepository, TripRepository>();
        services.AddScoped<ITripParticipantRepository, TripParticipantRepository>();
        services.AddScoped<IInvitationRepository, InvitationRepository>();
        services.AddScoped<INotificationRepository, NotificationRepository>();

        services.AddSingleton<IInvitationTokenGenerator, InvitationTokenGenerator>();
        services.AddSingleton<IIntegrationEventPublisher, RabbitMqEventPublisher>();
        services.AddSingleton<IFileStorage, LocalFileStorage>();

        services.AddHttpClient<IUserLookupService, UserLookupService>((sp, client) =>
        {
            var options = sp.GetRequiredService<IOptions<UserServiceOptions>>().Value;
            client.BaseAddress = new Uri(options.BaseUrl);
        });

        return services;
    }
}
