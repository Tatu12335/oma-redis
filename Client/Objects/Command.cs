using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Client.CLI.Objects
{
    public class Command
    {
        public string command { get; set; }
        public List<string> CommandArgumentList { get; set; }
    }
}
