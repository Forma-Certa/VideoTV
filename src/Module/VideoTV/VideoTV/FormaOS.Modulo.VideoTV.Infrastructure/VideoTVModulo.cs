
using FormaOs.Modulo.VideoTV.Domain.Grupos;
using FormaOs.Modulo.VideoTV.Domain.Videos;
using FormaOS.Modulo.VideoTV.Application.Services;
using FormaOS.Modulo.VideoTV.Infrastructure.Grupos;
using FormaOS.Modulo.VideoTV.Infrastructure.Services;
using FormaOS.Modulo.VideoTV.Infrastructure.Videos;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;

namespace FormaOS.Modulo.VideoTV.Infrastructure;
public static class VideoTVModulo
{
    public static IServiceCollection AddVideoTVModulo(
       this IServiceCollection services,
       IConfiguration configuration)
    {
        services.AddDomainEventHandlers();
        services.AddEventoIntegracaoHandlers();
        services.AddInfrastructure(configuration);
        services.AddEndpoints(Endpoints.AssemblyReference.Assembly);
        return services;

    }
    private static void AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<VideoTVDbContext>((sp, options) =>
            options
                .UseNpgsql(
                    configuration.GetConnectionString("Database"),
                    npgsqlOptions => npgsqlOptions
                        .MigrationsHistoryTable(HistoryRepository.DefaultTableName, Schemas.VideoTV))
                .AddInterceptors(sp.GetRequiredService<InsertOutboxMessagesInterceptor>())
                .UseLowerCaseNamingConvention()
                 .ConfigureWarnings(w => w.Ignore(RelationalEventId.PendingModelChangesWarning)));

        services.AddSingleton<IArquivoServices, ArquivoService>();
        services.AddSingleton<IGrupoPlaybackStateStore, GrupoPlaybackStateStore>();
        services.AddSingleton<IVideoConnectionTracker, VideoConnectionTracker>();
        services.AddTransient<IVideoRepositorio, VideoRepositorio>();
        services.AddTransient<IGrupoRepositorio, GrupoRepositorio>();
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<VideoTVDbContext>());
        services.AddSingleton<ModuloInfo>(configuration.GetRequiredSection("videotv:ModuloInfo").Get<ModuloInfo>()!);
        ModuloConfig moduloConfig = configuration.GetRequiredSection("videotv:ModuloConfiguracoes").Get<ModuloConfig>()!;
        // A pasta de armazenamento dos vídeos precisa existir (no Docker ela é um volume).
        Directory.CreateDirectory(moduloConfig.CaminhoVideos);
        services.AddSingleton<ModuloConfig>(moduloConfig);
        services.Configure<OutboxOptions>(configuration.GetSection("videotv:Outbox"));
        services.ConfigureOptions<ConfigureProcessOutboxJob>();
        services.Configure<InboxOptions>(configuration.GetSection("videotv:Inbox"));
        services.ConfigureOptions<ConfigureProcessInboxJob>();
    }

    private static void AddDomainEventHandlers(this IServiceCollection services)
    {
        Type[] domainEventHandlers = Application.AssemblyReference.Assembly
            .GetTypes()
            .Where(t => t.IsAssignableTo(typeof(IDomainEventHandler)))
            .ToArray();

        foreach (Type domainEventHandler in domainEventHandlers)
        {
            services.TryAddScoped(domainEventHandler);

            Type domainEvent = domainEventHandler
                .GetInterfaces()
                .Single(i => i.IsGenericType)
                .GetGenericArguments()
                .Single();

            Type closedIdempotentHandler = typeof(IdempotentDomainEventHandler<>).MakeGenericType(domainEvent);

            services.Decorate(domainEventHandler, closedIdempotentHandler);
        }
    }
    private static void AddEventoIntegracaoHandlers(this IServiceCollection services)
    {
        Type[] integrationEventHandlers = Endpoints.AssemblyReference.Assembly
            .GetTypes()
            .Where(t => t.IsAssignableTo(typeof(IEventoIntegracaoHandler)))
            .ToArray();

        foreach (Type integrationEventHandler in integrationEventHandlers)
        {
            services.TryAddScoped(integrationEventHandler);

            Type integrationEvent = integrationEventHandler
                .GetInterfaces()
                .Single(i => i.IsGenericType)
                .GetGenericArguments()
                .Single();

            Type closedIdempotentHandler =
                typeof(IdempotentIntegrationEventHandler<>).MakeGenericType(integrationEvent);

            services.Decorate(integrationEventHandler, closedIdempotentHandler);
        }
    }
}
