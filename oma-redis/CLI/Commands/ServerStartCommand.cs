using oma_redis.Interfaces;
using Spectre.Console;
using Spectre.Console.Cli;
using System.ComponentModel;
using System.Net;
using System.Net.Sockets;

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
            [CommandOption("--port|-p")]
            [Description("The port number to start the server on (Optional), defaults to 6379")]
            [DefaultValue(6379)]
            public int Port { get; set; }
        }

        public override async Task<int> ExecuteAsync(CommandContext context, Settings settings, CancellationToken cancellationToken)
        {
            // Starting the server, and accepting connections will be handled by different try/catch blocks
            // decided to keep them at the same try/catch because the result will be about the same.

            try
            {
                _tcpServer.StartServer(settings.Port);
                _tcpServer.AcceptConnections(cancellationToken);
            }
         
            catch (SocketException soex)
            {
                AnsiConsole.MarkupLine($"[red]❌ Failed to start server on port: {settings.Port}, SocketErrorCode: {soex.SocketErrorCode}[/]");
                return 1;
            }
           
            catch(OperationCanceledException ocex)
            {
                AnsiConsole.MarkupLine($"[yellow]⚠️ Server stopped accepting connections on port: {settings.Port}[/]");
                return 0;
            }
          
            // Other exceptions are handled by Spectre.Console.Cli

            AnsiConsole.MarkupLine($"[green]✔️ Server started on port {settings.Port}[/]");
            return 0;
        }
    }
}
