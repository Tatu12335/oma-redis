using oma_redis.Domain.Storage;
using oma_redis.Interfaces;
using System.Text;

namespace oma_redis.Services.Persistance
{
    public class AOFWriter : IAOFWriter
    {
        private readonly string _aofFileName = "appendonly.aof";
        private readonly string _aofFilePath = Path.Combine
            (Environment.GetFolderPath
            (Environment.SpecialFolder.LocalApplicationData)
            , "oma_redis" ,"appendonly.aof");
        // The upper looks like a obfuscation tactic xd, but it works so fine
        public AOFWriter()
        {
            if (!File.Exists(_aofFilePath))
            {
                File.Create(_aofFilePath).Dispose();
            }
        }

        public async Task AssembleBulkStringAsync(string value, CancellationToken cancellationToken)
        {
            var setCommandBytes = Encoding.UTF8.GetBytes($"*3\r\n$3\r\nSET\r\n${value.Length}\r\n{value}\r\n");
            await WriteBytesAsync(setCommandBytes, cancellationToken);
        }

        public async Task WriteBytesAsync(byte[] bytes, CancellationToken cancellationToken)
        {
            using (var fileStream = new FileStream(_aofFilePath, FileMode.Append, FileAccess.Write, FileShare.None))
            {
                await fileStream.WriteAsync(bytes, 0, bytes.Length, cancellationToken);
            }
        }
    }
}
