using Client.CLI.Commands;
using Client.CLI.Connections;
using Protocol.RESP_Encoding;
using Spectre.Console;
using Spectre.Console.Cli;

namespace Client
{
    class Program
    {
        static async Task<int> Main(string[] args)
        {
            var cancellationTokenSource = new CancellationTokenSource();
            TcpConnector connector = new TcpConnector();
            RESPDeserializer deserializer = new RESPDeserializer();
            RESPSerializer serializer = new RESPSerializer();
            

            Console.CancelKeyPress += (_, e) =>
            {
                e.Cancel = true;
                cancellationTokenSource.Cancel();
            };

            var app = new CommandApp();
            app.Configure(config =>
            {
                config.SetApplicationName("oma-redis-CLI");
                config.AddCommand<PingCommand>("ping");


                config.SetExceptionHandler((ex, context) =>
                {
                    AnsiConsole.MarkupLine($"[red]error:[/] {Markup.Escape(ex.Message)}");

#if DEBUG
                    AnsiConsole.WriteException(ex, ExceptionFormats.ShortenEverything | ExceptionFormats.ShowLinks);
#endif
                    return 1;
                });

            });

            return await app.RunAsync(args, cancellationTokenSource.Token);
        }
    }
}
