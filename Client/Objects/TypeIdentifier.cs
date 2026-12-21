namespace Client.CLI.Objects;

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
