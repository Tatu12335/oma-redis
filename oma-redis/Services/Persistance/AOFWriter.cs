using oma_redis.Interfaces;
using System.Text;

namespace oma_redis.Services.Persistance
{
    public class AOFWriter : IAOFWriter
    {
        private readonly string _aofFilePath = Path.Combine
            (Environment.GetFolderPath
            (Environment.SpecialFolder.LocalApplicationData)
            , "oma_redis", "appendonly.aof");
        // The upper looks like a obfuscation tactic xd, but it works so fine
        public AOFWriter()
        {
            if(!Directory.Exists(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "oma_redis")))
            {
                Directory.CreateDirectory(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "oma_redis"));
            }
            // This also looks like a obfuscation tactic, but it works so fine, and I don't want to change it

            if (!File.Exists(Path.Combine(_aofFilePath)))
            {
                File.Create(Path.Combine(_aofFilePath)).Dispose();
            }
        }
        public async Task WriteBytesAsync(byte[] bytes, CancellationToken cancellationToken)
        {
            // NOTE: No using statement here, because i want to return the fileStream to the caller, so they can dispose it when they are done with it.
            var fileStream = new FileStream(_aofFilePath, FileMode.Append, FileAccess.Write, FileShare.None);
            await fileStream.WriteAsync(bytes, 0, bytes.Length, cancellationToken);

        }
    }
}
