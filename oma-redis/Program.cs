using Microsoft.Extensions.DependencyInjection;
using Protocol.RESP_Encoding;
using Server.Interfaces;
using Server.Middleware;
using Server.ServerCommands;
using Server.Services;
using Server.Services.Networking;
using Server.Services.Persistance;
using Spectre.Console;
using Spectre.Console.Cli;
namespace Server
{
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
                config.SetApplicationName("oma-redis");
                config.AddCommand<ServerStartCommand>("start-server");
            });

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
}