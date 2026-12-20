using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oma_redis.Services.RESP_Encoding
{
    public class RESPSerializer
    {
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
