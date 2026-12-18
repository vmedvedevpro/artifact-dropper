using ArtifactDropper.Bot.Configuration;
using ArtifactDropper.Bot.Drop;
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
        /// Everything a deployment sets, checked before the bot takes its first update: a fork that forgot the channel
        /// or the link of the bonus stops with the name of the setting, instead of greeting people it cannot reward.
        /// </summary>
        public IServiceCollection AddDropOptions(IConfiguration configuration)
        {
            services.AddOptions<TelegramOptions>()
                    .Bind(configuration.GetSection(nameof(TelegramOptions)))
                    .ValidateDataAnnotations()
                    .ValidateOnStart();

            // The items of the list are not reached by the attributes, so the channels are checked here, one rule each.
            services.AddOptions<DropOptions>()
                    .Bind(configuration.GetSection(nameof(DropOptions)))
                    .ValidateDataAnnotations()
                    .Validate(
                        o => o.Channels.All(c => c.HasChatId),
                        "Every item of DropOptions:Channels needs a ChatId: the @username of the channel or its numeric id")
                    .Validate(
                        o => o.Channels.All(c => c.HasLink),
                        "A channel of DropOptions:Channels set by its numeric id needs a Url, and a Url has to be an absolute "
                        + "http(s) link")
                    .Validate(
                        o => o.Channels.All(c => !string.IsNullOrWhiteSpace(c.ButtonText)),
                        "Every item of DropOptions:Channels needs a ButtonText")
                    .ValidateOnStart();

            return services;
        }

        /// <summary>
        /// The leads in a SQLite file: no server to run next to the bot, and the file lives in a volume that outlasts
        /// the container.
        /// </summary>
        public IServiceCollection AddDatabase(IConfiguration configuration) =>
            services.AddDbContext<DatabaseContext>(o => o.UseSqlite(configuration.GetConnectionString(DatabaseConnectionName))
                                                         .UseSnakeCaseNamingConvention())
                    .AddScoped<DatabaseInitializer>();

        /// <summary>
        /// The guard of the channels is registered before the receiver: hosted services start in this order, and long
        /// polling must not begin while the bot is unable to check a subscription.
        /// </summary>
        public IServiceCollection AddTelegram()
        {
            services.AddHttpClient(nameof(ITelegramBotClient)).AddTypedClient<ITelegramBotClient>(TelegramClient);

            return services.AddSingleton<IUpdateHandler, DropUpdateHandler>()
                           .AddUpdateRoutes()
                           .AddHostedService<ChannelAdminGuard>()
                           .AddHostedService<UpdateReceiver>();
        }

        /// <summary>
        /// One handler per route, registered under the route as its key: the router resolves the key it read off the
        /// update in the scope it opens for it. A route left without a handler would drop its updates without a word,
        /// which is why a test walks every route through this registration.
        /// </summary>
        public IServiceCollection AddUpdateRoutes() =>
            services.AddKeyedScoped<IUpdateRouteHandler, StartHandler>(UpdateRoute.Start)
                    .AddKeyedScoped<IUpdateRouteHandler, CheckPressHandler>(UpdateRoute.CheckPress);

        /// <summary>The check of the subscription and the delivery of the bonus, shared by both routes.</summary>
        public IServiceCollection AddDrop()
        {
            services.TryAddSingleton(TimeProvider.System);

            return services.AddScoped<SubscriptionCheck>()
                           .AddScoped<BonusDelivery>();
        }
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
