using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.Services.Commands
{
    public class CommandRegistry
    {
        public FrozenDictionary<string, byte[]> FrozenCommandRegistry { get; set; }  
        public CommandRegistry(FrozenDictionary<string, byte[]> frozenCommandRegistry)
        {
            this.FrozenCommandRegistry = frozenCommandRegistry;
        }
        public byte[] TryGet(string key)
        { 
            for (int i = 0; i < FrozenCommandRegistry.Count; i++)
            {
                   
            }
        }
    }
}
