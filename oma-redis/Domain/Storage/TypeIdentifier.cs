using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.Domain.Storage
{
    public class TypeIdentifier
    {
        public enum DataType
        {
            SimpleString = (byte)'+',
            Error = (byte)'-',
            Integer = (byte)':',
            BulkString = (byte)'$',
            Array = (byte)'*'
        }
    }
}
