
using Protocol.RESP_Encoding;
using Spectre.Console;
using Spectre.Console.Cli;

namespace Client.CLI.Commands
{
    public class GetCommand : AsyncCommand<GetCommand.Settings>
    {
        private RESPSerializer _respSerializer;
        public GetCommand()
        {
            this._respSerializer = new RESPSerializer();
        }
        public class Settings : CommandSettings
        {
            [CommandArgument(0, "<key>")]
            required public string Key { get; set; }
        }
        public override async Task<int> ExecuteAsync(CommandContext context, Settings settings, CancellationToken cancellationToken)
        {
            List<string> _commandArgsList = new List<string>();
            _commandArgsList.Add(settings.Key);

            try
            {
                _respSerializer.AssembleBulkStringAsync("get", _commandArgsList, cancellationToken);
            }

            catch (OperationCanceledException)
            {
                AnsiConsole.MarkupLine("[yellow]⚠️Operation was canceled.[/]");
                return 1;
            }

            return 0;
        }
    }
}
