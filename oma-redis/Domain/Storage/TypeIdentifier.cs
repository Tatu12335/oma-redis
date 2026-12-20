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
