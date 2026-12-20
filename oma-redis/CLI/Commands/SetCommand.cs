using oma_redis.Interfaces;
using oma_redis.Services.RESP_Encoding;
using Spectre.Console;
using Spectre.Console.Cli;
namespace oma_redis.CLI.Commands
{
    public class SetCommand : AsyncCommand<SetCommand.Settings>
    {
        private readonly IAOFWriter _setOperations;
        private readonly RESPSerializer _respSerializer;
        public SetCommand(IAOFWriter setOperations, RESPSerializer respSerializer)
        {
            this._setOperations = setOperations;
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
            AnsiConsole.MarkupLine($"[blue]Setting key '{settings.Key}' to value '{settings.Value}'[/]");
            try
            {
                // Sorry for that the value and the key are in a odd order
                var setCommandBytes = await _respSerializer.AssembleSetBulkStringAsync(settings.Value, settings.Key, cancellationToken);
                await _setOperations.WriteBytesAsync(setCommandBytes, cancellationToken);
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
