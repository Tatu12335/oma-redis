namespace Server.Services.Networking
{
    public class CommandProcessor
    {
        public byte[] ProcessCommand(byte[] wholeCommand)
        {
            ReadOnlySpan<byte> commandSpan = wholeCommand.AsSpan<byte>();
            if (commandSpan.SequenceEqual("SET"u8))

        }
    }
}
