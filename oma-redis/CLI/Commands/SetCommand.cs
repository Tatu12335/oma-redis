using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Spectre.Console.Cli;
using oma_redis.Interfaces;
namespace oma_redis.CLI.Commands
{
    public class SetCommand : Command<SetCommand.Settings>
    {
        private readonly ISetOperations _setOperations;
        public SetCommand(ISetOperations setOperations)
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
        public override int Execute(CommandContext context, Settings settings, CancellationToken cancellationToken)
        {
            Console.WriteLine($"Setting key '{settings.Key}' to value '{settings.Value}'");
            return 0;
        }
    
    }
}
