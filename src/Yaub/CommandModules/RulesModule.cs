namespace Yaub.CommandModules;
using Yaub.Modals;
using Yaub.Options;

[SlashCommandGroup("rules", "Commands for managing the server rules", false)]
[SlashCommandPermissions(Permissions.ManageGuild | Permissions.ManageChannels)]
public class RulesModule : ApplicationCommandModule
{
    [SlashCommand("info", "Get rules info")]
    public async Task GetInfo(InteractionContext context)
    {
        var storage = context.GetGuildStorage();
        var rules = await storage.Get<Rules>();
        if (rules == null)
        {
            await context.CreateResponseAsync("No rules set.", true);
            return;
        }

        var messageBuilder = new StringBuilder();
        messageBuilder.AppendLine($"Channel: <#{rules.ChannelId}>");

        if (rules.MessageId != 0)
        {
            var messageUrl = $"https://discord.com/channels/{context.Guild.Id}/{rules.ChannelId}/{rules.MessageId}";
            messageBuilder.AppendLine($"Message: {messageUrl}");
        }

        await context.CreateResponseAsync(messageBuilder.ToString(), true);
    }

    [SlashCommand("channel", "Set the channel for the rules message")]
    public async Task SetChannel(InteractionContext context, [Option("channel", "The rules channel")] DiscordChannel channel)
    {
        var storage = context.GetGuildStorage();
        
        var rules = await storage.GetOrCreate<Rules>();
        rules.ChannelId = channel.Id;

        await storage.Save(rules);

        await context.CreateResponseAsync($"Rules channel set to <#{channel.Id}>", true);
    }

    [SlashCommand("set", "Set the rules for the server")]
    public async Task SetRules(InteractionContext context)
    {
        var modals = context.Services.GetRequiredService<ModalHandler>();

        await modals.Send<SetRulesModal>(context);
    }
}