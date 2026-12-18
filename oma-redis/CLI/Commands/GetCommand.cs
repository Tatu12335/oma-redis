using Spectre.Console;
using Spectre.Console.Cli;

namespace oma_redis.CLI.Commands
{
    public class GetCommand : AsyncCommand<GetCommand.Settings>
    {
        public class Settings : CommandSettings
        {
            [CommandArgument(0, "<key>")]
            public string Key { get; set; }
        }
        public override async Task<int> ExecuteAsync(CommandContext context, Settings settings, CancellationToken cancellationToken)
        {
            try
            {

            }

            catch (Exception ex)
            {
                AnsiConsole.MarkupLine($"[red]❌ Error occurred while getting key '{settings.Key}': {ex.Message}[/]");
                return 1;
            }

            return 0;
        }
    }
}
