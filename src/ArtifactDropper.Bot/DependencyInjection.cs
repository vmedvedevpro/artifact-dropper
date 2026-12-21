using ArtifactDropper.Bot.Configuration;
using ArtifactDropper.Bot.Drops;
using ArtifactDropper.Bot.Form;
using ArtifactDropper.Bot.Persistence;
using ArtifactDropper.Bot.Updates;
using ArtifactDropper.Bot.Updates.Handlers;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

using Telegram.Bot;
using Telegram.Bot.Polling;

namespace ArtifactDropper.Bot;

internal static class DependencyInjection
{
    private const string DatabaseConnectionName = "Database";

    extension(IServiceCollection services)
    {
        /// <summary>
        /// The token and every text, checked before the bot takes its first update: a fork whose settings lost a text
        /// stops with the name of it, instead of sending people an empty message.
        /// </summary>
        public IServiceCollection AddDropOptions(IConfiguration configuration)
        {
            services.AddOptions<TelegramOptions>()
                    .Bind(configuration.GetSection(nameof(TelegramOptions)))
                    .ValidateDataAnnotations()
                    .ValidateOnStart();

            services.AddOptions<DropOptions>()
                    .Bind(configuration.GetSection(nameof(DropOptions)))
                    .ValidateDataAnnotations()
                    .ValidateOnStart();

            services.AddOptions<FormOptions>()
                    .Bind(configuration.GetSection(nameof(FormOptions)))
                    .ValidateDataAnnotations()
                    .ValidateOnStart();

            return services;
        }

        /// <summary>The users, the drops and the leads, in PostgreSQL.</summary>
        public IServiceCollection AddDatabase(IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString(DatabaseConnectionName);

            if (string.IsNullOrWhiteSpace(connectionString))
                throw new InvalidOperationException($"ConnectionStrings:{DatabaseConnectionName} is not set");

            return services.AddDbContext<DatabaseContext>(o => o.UseNpgsql(connectionString).UseSnakeCaseNamingConvention())
                           .AddScoped<DatabaseInitializer>();
        }

        public IServiceCollection AddTelegram()
        {
            services.AddHttpClient(nameof(ITelegramBotClient)).AddTypedClient<ITelegramBotClient>(TelegramClient);

            return services.AddSingleton<IUpdateHandler, DropUpdateHandler>()
                           .AddUpdateRoutes()
                           .AddHostedService<UpdateReceiver>();
        }

        /// <summary>
        /// One handler per route, registered under the route as its key: the router resolves the key it read off the
        /// update in the scope it opens for it. A route left without a handler would drop its updates without a word,
        /// which is why a test walks every route through this registration.
        /// </summary>
        public IServiceCollection AddUpdateRoutes() =>
            services.AddKeyedScoped<IUpdateRouteHandler, StartHandler>(UpdateRoute.Start)
                    .AddKeyedScoped<IUpdateRouteHandler, IntroHandler>(UpdateRoute.Intro)
                    .AddKeyedScoped<IUpdateRouteHandler, AddHandler>(UpdateRoute.Add)
                    .AddKeyedScoped<IUpdateRouteHandler, ChannelSharedHandler>(UpdateRoute.ChannelShared)
                    .AddKeyedScoped<IUpdateRouteHandler, ListHandler>(UpdateRoute.List)
                    .AddKeyedScoped<IUpdateRouteHandler, TextHandler>(UpdateRoute.Text)
                    .AddKeyedScoped<IUpdateRouteHandler, CheckPressHandler>(UpdateRoute.CheckPress)
                    .AddKeyedScoped<IUpdateRouteHandler, DeletePressHandler>(UpdateRoute.DeletePress);

        /// <summary>
        /// What the routes share. The channels picked and waiting for a bonus are a singleton: they are what the updates
        /// of one admin have in common, and a scope of each update would forget them. The username behind the links is
        /// asked once for the same reason.
        /// </summary>
        public IServiceCollection AddDrops()
        {
            services.TryAddSingleton(TimeProvider.System);

            return services.AddSingleton<PendingChannels>()
                           .AddSingleton<BotLinks>()
                           .AddScoped<ChannelAdmins>()
                           .AddScoped<ManagedDrops>()
                           .AddScoped<SubscriptionCheck>()
                           .AddScoped<SubscriberMessages>()
                           .AddScoped<BonusDelivery>()
                           .AddScoped<DropCards>();
        }

        /// <summary>The page an admin edits a drop on, over what the routes share.</summary>
        public IServiceCollection AddForm() => services.AddSingleton<FormVisitors>().AddScoped<DropForm>();
    }

    /// <summary>
    /// No retry on the <c>HttpClient</c> underneath: a message repeated after a timeout may have gone through the first
    /// time and would arrive twice. The one refusal that is repeated is flood control, by the client itself, which reads
    /// the wait off the refusal (<see cref="TelegramFloodControl"/>).
    /// </summary>
    private static TelegramBotClient TelegramClient(HttpClient httpClient, IServiceProvider provider)
    {
        var options = new TelegramBotClientOptions(provider.GetRequiredService<IOptions<TelegramOptions>>().Value.BotToken)
                      {
                          RetryThreshold = TelegramFloodControl.LongestWaitSeconds, RetryCount = TelegramFloodControl.Attempts
                      };

        return new TelegramBotClient(options, httpClient);
    }
}
