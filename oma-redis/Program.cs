using Microsoft.Extensions.DependencyInjection;
using oma_redis.CLI.Commands;
using oma_redis.Interfaces;
using oma_redis.Services.Middleware;
using oma_redis.Services.Networking;
using Spectre.Console.Cli;
class Program
{
    static async Task<int> Main(string[] args)
    {
        var services = new ServiceCollection();

        services.AddTransient<ITCP_Server, TCP_Server>();
        services.AddTransient<ServerStartCommand>();
        services.AddTransient<SetCommand>();
        var registrar = new TypeRegistrar(services);

        var ui = new CommandApp(registrar);

        ui.Configure(config =>
        {
            config.SetApplicationName("oma-redis");
            config.AddCommand<ServerStartCommand>("start-server");
            config.AddCommand<SetCommand>("set");
        });

        return await ui.RunAsync(args);

    }
}
