using System.Collections.Concurrent;

namespace oma_redis.Domain.Storage
{
    public class KeyValueStorage
    {
        public ConcurrentDictionary<string, string> Storage { get; set; }

    }
}
