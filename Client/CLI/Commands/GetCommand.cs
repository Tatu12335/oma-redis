
using Spectre.Console;
using Spectre.Console.Cli;

namespace Client.CLI.Commands
{
    public class GetCommand : AsyncCommand<GetCommand.Settings>
    {

        public class Settings : CommandSettings
        {
            [CommandArgument(0, "<key>")]
            required public string Key { get; set; }
        }
        public override async Task<int> ExecuteAsync(CommandContext context, Settings settings, CancellationToken cancellationToken)
        {
            try
            {
                await _aofReader.Deserilize(cancellationToken);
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
