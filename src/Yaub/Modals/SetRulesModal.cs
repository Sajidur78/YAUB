namespace Yaub.Modals;
using DSharpPlus.EventArgs;
using Yaub.Options;

public class SetRulesModal : IModal
{
    public async Task Build(DiscordInteractionResponseBuilder builder, InteractionContext interaction)
    {
        var existingRules = (await interaction.GetGuildObject<Rules>())?.Content;

        builder.WithTitle("Set Rules")
            .AddComponents(new TextInputComponent("Rules", "rules", 
                value: existingRules, style: TextInputStyle.Paragraph, required: true));
    }

    public async Task Submit(DiscordClient client, ModalSubmitEventArgs submitArgs, IServiceProvider services)
    {
        var interaction = submitArgs.Interaction;
        var newRules = submitArgs.Values["rules"];

        await interaction.DeferAsync(true);

        var storage = services.GetGuildStorage(interaction.GuildId!.Value);
        var rules = await storage.GetOrCreate<Rules>();

        rules.Content = newRules;
        var channel = (DiscordChannel?)null!;

        if (rules.ChannelId == 0)
        {
            foreach (var gChannel in interaction.Guild.Channels.Values)
            {
                if (gChannel.Type == ChannelType.Text &&
                    gChannel.Name.Contains("rules", StringComparison.InvariantCultureIgnoreCase))
                {
                    channel = gChannel;
                    rules.ChannelId = channel.Id;

                    break;
                }
            }
        }
        else
        {
            try
            {
                channel = await client.GetChannelAsync(rules.ChannelId);
            }
            catch (Exception)
            {
                rules.ChannelId = 0;
                await storage.Save(rules);
            }
        }

        if (channel is null)
        {
            await interaction.EditOriginalResponseAsync(new DiscordWebhookBuilder().WithContent("No rules channel found."));
            return;
        }

        newMessage:
        if (rules.MessageId == 0)
        {
            rules.MessageId = (await client.SendMessageAsync(channel, newRules)).Id;
        }
        else
        {
            try
            {
                var message = await channel.GetMessageAsync(rules.MessageId);
                await message.ModifyAsync(newRules);
            }
            catch (Exception)
            {
                rules.MessageId = 0;
                goto newMessage;
            }
        }

        await storage.Save(rules);

        await interaction.EditOriginalResponseAsync(new DiscordWebhookBuilder().WithContent("Rules updated successfully!"));
    }

    public void Dispose()
    {
        
    }
}