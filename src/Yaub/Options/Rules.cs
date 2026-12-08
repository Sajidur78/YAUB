namespace Yaub.Options;

[Serializeable]
public class Rules : ISerializable
{
    public static string StorageKey => "RULES_OPTIONS";

    public ulong ChannelId { get; set; }
    public ulong MessageId { get; set; }
    public string Content { get; set; } = string.Empty;
}