using Client.CLI.Commands;
using Spectre.Console.Cli;

namespace Client
{
    class Program
    {
        static async Task<int> Main(string[] args)
        {
            var cancellationTokenSource = new CancellationTokenSource();

            Console.CancelKeyPress += (_, e) =>
            {
                e.Cancel = true; 
                cancellationTokenSource.Cancel();
            };

            var app = new CommandApp();
            app.Configure(config =>
            {
                config.SetApplicationName("oma-redis-CLI");
                config.AddCommand<PingCommand>("");
                
            });

            return await app.RunAsync(args, cancellationTokenSource.Token);
        }
    }
}
