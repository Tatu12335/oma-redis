using Microsoft.Extensions.DependencyInjection;
using oma_redis.Domain.Storage;
using oma_redis.Interfaces;
using oma_redis.Services.Middleware;
using oma_redis.Services.Networking;
using oma_redis.Services.Persistance;
using oma_redis.Services.RESP_Encoding;
using Spectre.Console;
using
using Spectre.Console.Cli;
class Program
{
    static async Task<int> Main(string[] args)
    {
        var services = new ServiceCollection();


        // DOMAIN OBJECTS
        services.AddSingleton<KeyValueStorage>();
        services.AddSingleton<TypeIdentifier>();

        // INTERFACES and IMPLEMENTATIONS
        services.AddSingleton<ITCP_Server, TCP_Server>();
        services.AddSingleton<IAOFWriter, AOFWriter>();

        // SERVICES
        services.AddSingleton<AOFReader>();
        services.AddSingleton<RESPSerializer>();
        services.AddSingleton<RESPDeserializer>();
        services.AddSingleton<OnServerStart>();


        CancellationTokenSource cts = new CancellationTokenSource();

        Console.CancelKeyPress += (_, e) =>
        {
            e.Cancel = true;
            cts.Cancel();
        };
        var registrar = new TypeRegistrar(services);

        var ui = new CommandApp(registrar);

            ui.Configure(config =>
            {
                config.SetApplicationName("oma-redis-server");
                config.AddCommand<ServerStartCommand>("start-server");

            config.SetExceptionHandler((ex, context) =>
            {
                AnsiConsole.MarkupLine($"[red]error:[/] {Markup.Escape(ex.Message)}");

#if DEBUG
                AnsiConsole.WriteException(ex, ExceptionFormats.ShortenEverything | ExceptionFormats.ShowLinks);
#endif
                return 1;
            });
        });
        return await ui.RunAsync(args, cts.Token);
    }
}
