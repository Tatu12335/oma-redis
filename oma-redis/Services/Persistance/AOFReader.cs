using oma_redis.Services.RESP_Encoding;
using Spectre.Console;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace oma_redis.Services.Persistance
{
    public class AOFReader
    {
        private readonly RESPDeserializer _respDeserializer;
        public AOFReader(RESPDeserializer respDeserializer)
        {
            this._respDeserializer = respDeserializer;
        }

        private readonly string _filePath = Path.Combine
            (Environment.GetFolderPath
            (Environment.SpecialFolder.LocalApplicationData)
            , "oma_redis", "appendonly.aof");

        public AOFReader()
        {
            // Find a better place for the console printing in here, probably CLI Layer
            if (!Directory.Exists(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "oma_redis")))
            {
                AnsiConsole.MarkupLine("[yellow]⚠️Directory for AOF file does not exist. Creating directory...[/]");
                Directory.CreateDirectory(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "oma_redis"));
            }
            if (!File.Exists(Path.Combine(_filePath)))
            {
                AnsiConsole.MarkupLine("[yellow]⚠️AOF file does not exist. Creating file...[/]");
                File.Create(Path.Combine(_filePath)).Dispose();
            }
        }
        public async Task Deserilize(CancellationToken cancellationToken)
        {
            var bytes = await ReadBytesAsync(cancellationToken);
            _respDeserializer.ParseBulkStringAsync(bytes);
        }
        public async Task<byte[]> ReadBytesAsync(CancellationToken cancellationToken)
        {
            using (var fileStream = new FileStream(_filePath, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                byte[] bytes = new byte[fileStream.Length];
                await fileStream.ReadAsync(bytes, 0, bytes.Length, cancellationToken);
                return bytes;
            }
        }
    }
}
