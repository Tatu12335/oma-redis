using System.Collections.Concurrent;

namespace Server.Domain.Storage
{
    public class KeyValueStorage
    {
        public ConcurrentDictionary<string, string> Storage { get; set; }

    }
}
