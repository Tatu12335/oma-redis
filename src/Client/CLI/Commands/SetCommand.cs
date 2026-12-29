using Protocol.RESP_Encoding;
using Spectre.Console;
using Spectre.Console.Cli;
namespace Client.CLI.Commands
{
    public class SetCommand : AsyncCommand<SetCommand.Settings>
    {
        private readonly RESPSerializer _respSerializer;
        public SetCommand(RESPSerializer respSerializer)
        {
            this._respSerializer = respSerializer;
        }

        public class Settings : CommandSettings
        {
            [CommandArgument(0, "<key>")]
            public string Key { get; set; }
            [CommandArgument(1, "<value>")]
            public string Value { get; set; }
        }
        public override async Task<int> ExecuteAsync(CommandContext context, Settings settings, CancellationToken cancellationToken)
        {
            List<string> commandArgsList = new List<string>();
            commandArgsList.Add(settings.Key);
            commandArgsList.Add(settings.Value);

            AnsiConsole.MarkupLine($"[blue]Setting key '{settings.Key}' to value '{settings.Value}'[/]");
            try
            {
                byte[] setCommandBytes = await _respSerializer.AssembleBulkStringAsync("set", commandArgsList, cancellationToken);


                return 0;
            }
            catch (OperationCanceledException)
            {
                AnsiConsole.MarkupLine("[yellow]⚠️Operation was canceled.[/]");
                return 1;
            }


        }

    }
}
