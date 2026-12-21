using System.Security.Cryptography.X509Certificates;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Protocol.RESP_Encoding
{
    public class RESPSerializer
    {
        public async Task<byte[]> AssembleBulkStringAsync(string command, List<string> commandArgumentList, CancellationToken cancellationToken)
        {
            byte[] commandBytes = Encoding.UTF8.GetBytes(command);
            // the name is neither good nor clear xd
            string commandToConvert = $"*{commandArgumentList.Count + 1}\r\n${commandBytes.Length}\r\n{command}\r\n";
            // Alot of commands compared to my usual amount, but im not so sure about this for loop solution it might work for now but if -
            // something breaks this will be my first suspect
            for (int i = 0; i < commandArgumentList.Count; i++)
            {
                var bytes = Encoding.UTF8.GetBytes(commandArgumentList[i]);
                commandToConvert += $"${bytes.Length}\r\n{commandArgumentList[i]}\r\n";
            }

            Console.WriteLine(commandToConvert);

            byte[] fullCommandInBytes = Encoding.UTF8.GetBytes(commandToConvert);
            
            return fullCommandInBytes;
        }
        public async Task<byte[]> AssembleSetBulkStringAsync(string value, string key, CancellationToken cancellationToken)
        {
            byte[] valueBytes = Encoding.UTF8.GetBytes(value);
            byte[] keyBytes = Encoding.UTF8.GetBytes(key);
            string setCommand = $"*3\r\n$3\r\nSET\r\n${keyBytes.Length}\r\n{key}\r\n${valueBytes.Length}\r\n{value}\r\n";
            var setCommandBytes = Encoding.UTF8.GetBytes(setCommand);
            return setCommandBytes;
        }
    }
}
