using oma_redis.Interfaces;
using Spectre.Console;
using Spectre.Console.Cli;

namespace oma_redis.CLI.Commands
{
    public class ServerStartCommand : AsyncCommand<ServerStartCommand.Settings>
    {
        private readonly ITCP_Server _tcpServer;
        public ServerStartCommand(ITCP_Server tcpServer)
        {
            _tcpServer = tcpServer;
        }

        public class Settings : CommandSettings
        {
            [CommandArgument(0, "<port>")]
            public int Port { get; set; }
        }

        public override async Task<int> ExecuteAsync(CommandContext context, Settings settings, CancellationToken cancellationToken)
        {
           
            await _tcpServer.StartServerAsync(settings.Port);
            AnsiConsole.MarkupLine($"[green]✔️ Server started on port {settings.Port}[/]");
            return 0;
        }
    }
}
