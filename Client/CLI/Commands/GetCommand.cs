using oma_redis.Services.Persistance;
using Spectre.Console;
using Spectre.Console.Cli;

namespace oma_redis.CLI.Commands
{
    public class GetCommand : AsyncCommand<GetCommand.Settings>
    {
        private readonly AOFReader _aofReader;
        public GetCommand(AOFReader aofReader)
        {
            this._aofReader = aofReader;
        }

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
