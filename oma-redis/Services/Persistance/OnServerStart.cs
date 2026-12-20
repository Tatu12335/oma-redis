using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace oma_redis.Services.Persistance
{
    public class OnServerStart
    {
        private readonly string _aofFilePath = Path.Combine
            (Environment.GetFolderPath
            (Environment.SpecialFolder.LocalApplicationData)
            , "oma_redis", "appendonly.aof");
        // The upper looks like a obfuscation tactic xd, but it works so fine
        // Also handle these exceptions in the CLI layer
        public OnServerStart()
        {
            if (!Directory.Exists(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "oma_redis")))
            {
                throw new DirectoryNotFoundException("⚠️Warning: DirectoryNotFound");
               
            }
            // This also looks like a obfuscation tactic, but it works so fine, and I don't want to change it

            if (!File.Exists(Path.Combine(_aofFilePath)))
            {
                throw new FileNotFoundException("⚠️Warning: FileNotFound");
            }
        }

        public async Task RecoverStateFromAOF(CancellationToken cancellationToken)
        {
            using (var fS = new FileStream(_aofFilePath, FileMode.Append, FileAccess.Read, FileShare.None));
            

        }
    }
}
