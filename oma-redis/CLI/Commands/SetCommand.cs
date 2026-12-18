using oma_redis.Interfaces;
using Spectre.Console;
using Spectre.Console.Cli;
namespace oma_redis.CLI.Commands
{
    public class SetCommand : AsyncCommand<SetCommand.Settings>
    {
        private readonly IAOFWriter _setOperations;
        public SetCommand(IAOFWriter setOperations)
        {
            _setOperations = setOperations;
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
            AnsiConsole.WriteLine($"[blue]Setting key '{settings.Key}' to value '{settings.Value}'[/]");
            try
            {
                await _setOperations.AssembleBulkStringAsync(settings.Value, settings.Key, cancellationToken);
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
