using System.Text.RegularExpressions;

namespace Protocol.RESP_Encoding
{
    public class RESPDeserializer
    {
        public ReadOnlySpan<byte> ParseBulkStringBytesAsync(byte[] data)
        {
            ReadOnlySpan<byte> span = data.AsSpan<byte>();
            HashSet<int> hashset = new HashSet<int>();
            Dictionary<int, int> keyValuePairs = new Dictionary<int, int>();
            int[] munyms = {1,1,1 };
            char s = 's';
            for (int i = 0; i < span.Length; i++)
            {
                hashset.Add()
            }
  
            return null;
        }

    }
}
