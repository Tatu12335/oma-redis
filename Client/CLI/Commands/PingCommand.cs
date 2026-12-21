using Client.CLI.Connections;
using Protocol.RESP_Encoding;
using Spectre.Console;
using Spectre.Console.Cli;
using System.ComponentModel;
using System.Linq.Expressions;
using System.Net;
using System.Net.Sockets;
using System.Reflection.Metadata;

namespace Client.CLI.Commands
{
    public class PingCommand : AsyncCommand<PingCommand.Settings>
    {
        private readonly TcpConnector _tcpConnector;
        private readonly RESPSerializer _respSerializer;

        public PingCommand()
        {
            this._tcpConnector = new TcpConnector();
            this._respSerializer = new RESPSerializer();
        }
        public class Settings : CommandSettings
        {
            [CommandOption("--host|-h")]
            [DefaultValue("127.0.0.1")]
            public string host { get; set; }

            [CommandOption("--port|-p")]
            [DefaultValue(6379)]
            required public int port { get; set; }
        }

        public override async Task<int> ExecuteAsync(CommandContext context, Settings settings, CancellationToken cancellationToken)
        {
            List<string> commandArgsList = new List<string>();
            commandArgsList.Add(settings.host);
            commandArgsList.Add($"{settings.port}");

            IPEndPoint ipEndpoint = _tcpConnector.CreateIPEndpoint(settings.host, settings.port);

            try
            {
                byte[] bulkStringBytes = await _respSerializer.AssembleBulkStringAsync("ping", commandArgsList, cancellationToken);
                _tcpConnector.ConnectSocket(ipEndpoint);
                await _tcpConnector.SendAndReceive(bulkStringBytes, cancellationToken);

                return 0;
            }
            catch (SocketException soex)
            {
                AnsiConsole.MarkupLine($"[yellow]⚠️warning: server doesnt accept connections right now[/]");
                Console.WriteLine(soex.SocketErrorCode + soex.Message);
                return 1;
            }
            catch (OperationCanceledException)
            {
                AnsiConsole.MarkupLine($"[yellow]⚠️warning: Operation cancelled[/]");
                return 0;
            }
            // As with the server, the Spectre.Console exception middleware will catch every other error than those listed above
        }
    }
}
