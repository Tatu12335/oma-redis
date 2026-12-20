using Spectre.Console.Cli;

namespace Client.CLI.Commands
{
    public class PingCommand : AsyncCommand<PingCommand.Settings>
    {
        public class Settings : CommandSettings
        {

        }

        public override async Task<int> ExecuteAsync(CommandContext context, Settings settings, CancellationToken cancellationToken)
        {
            return 0;
        }
    }
}
