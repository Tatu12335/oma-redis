using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace oma_redis.Services.RESP_Encoding
{
    public class RESPDeserializer
    {
        public ReadOnlySpan<byte> ParseBulkStringBytesAsync(byte[] data)
        {
            ReadOnlySpan<byte> span = data.AsSpan<byte>();
            var success = int.TryParse(span, out int result);
            
            for (int i = 0; i < span.Length; i++)
            {
                           
            }

            return null;
        }
          
    }
}
