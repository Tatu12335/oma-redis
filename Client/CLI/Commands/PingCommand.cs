using Spectre.Console.Cli;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oma_redis.CLI.Commands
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
