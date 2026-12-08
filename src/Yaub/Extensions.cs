namespace Yaub;
using DSharpPlus.SlashCommands;

public static class Extensions
{
    public static Task<T> GetOrCreateGuildObject<T>(this InteractionContext context) where T : ISerializable, new()
        => GetGuildStorage(context).GetOrCreate<T>();

    public static Task<T> GetOrCreateGuildObject<T>(this InteractionContext context, string key) where T : new()
        => GetGuildStorage(context).GetOrCreate<T>(key);

    public static Task<T?> GetGuildObject<T>(this InteractionContext context) where T : ISerializable
        => GetGuildStorage(context).Get<T>();

    public static Task<T?> GetGuildObject<T>(this InteractionContext context, string key)
        => GetGuildStorage(context).Get<T>(key);

    public static Storage GetGuildStorage(this InteractionContext context)
        => GetGuildStorage(context.Services, context.Guild.Id);

    public static Storage GetGuildStorage(this CommandContext context)
        => GetGuildStorage(context.Services, context.Guild.Id);

    public static Storage GetGuildStorage(this IServiceProvider services, ulong id)
        => services.GetRequiredService<StorageCollection>().Get($"guild/{id}");

    public static Storage GetGuildStorage(this StorageCollection storage, ulong guildId)
        => storage.Get($"guild/{guildId}");
}