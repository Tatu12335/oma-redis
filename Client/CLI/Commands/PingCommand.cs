using Client.CLI.Connections;
using Client.CLI.Objects;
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
            public int port { get; set; } 
        }

        public override async Task<int> ExecuteAsync(CommandContext context, Settings settings, CancellationToken cancellationToken)
        {
            // Decided to keep the list as a local variable with "new", so that the list is accessable by the correct program
            List<string> _commandArgsList = new List<string>();
            _commandArgsList.Add(settings.host);
            _commandArgsList.Add($"{settings.port}");

            IPEndPoint ipEndpoint = _tcpConnector.CreateIPEndpoint(settings.host, settings.port);
            try
            {
                _respSerializer.AssembleBulkStringAsync("ping", _commandArgsList, cancellationToken);
                //_tcpConnector.ConnectSocket(ipEndpoint);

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
