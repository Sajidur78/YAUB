using DSharpPlus.EventArgs;

namespace Yaub;

public class ModalHandler
{
    public TimeSpan ExpiryDuration { get; set; } = TimeSpan.FromMinutes(30);

    public Dictionary<string, ModalInfo> Modals { get; set; } = [];

    public Task Send<T>(InteractionContext interaction) where T : IModal, new()
        => Send<T>(new T(), interaction);

    public async Task Send<T>(IModal modal, InteractionContext interaction) where T : IModal
    {
        var info = RegisterModal(modal);

        var response = new DiscordInteractionResponseBuilder().WithCustomId(info.Id);

        await modal.Build(response, interaction).ConfigureAwait(false);

        await interaction.CreateResponseAsync(InteractionResponseType.Modal, response).ConfigureAwait(false);
    }

    public async Task HandleSubmit(DiscordClient client, IServiceProvider services, ModalSubmitEventArgs submitEvent)
    {
        var interaction = submitEvent.Interaction;
        if (!Modals.TryGetValue(interaction.Data.CustomId, out var modalInfo))
        {
            await interaction.CreateResponseAsync(InteractionResponseType.ChannelMessageWithSource, 
                new DiscordInteractionResponseBuilder().WithContent("Invalid modal submission.").AsEphemeral()).ConfigureAwait(false);

            return;
        }

        await modalInfo.Modal.Submit(client, submitEvent, services).ConfigureAwait(false);
        
        Modals.Remove(modalInfo.Id);
        modalInfo.Modal.Dispose();
    }

    public ModalInfo RegisterModal(IModal modal)
    {
        var info = new ModalInfo(modal);
        Modals.Add(info.Id, info);

        return info;
    }

    public void CollectGarbage()
    {
        var now = DateTime.UtcNow;
        var expiredKeys = new List<string>();

        foreach (var kvp in Modals)
        {
            if (now - kvp.Value.CreatedAt > ExpiryDuration)
            {
                expiredKeys.Add(kvp.Key);
            }
        }

        foreach (var key in expiredKeys)
        {
            Modals[key].Modal.Dispose();
            Modals.Remove(key);
        }
    }
}

public class ModalInfo(IModal modal)
{
    public string Id { get; set; } = Guid.CreateVersion7().ToString();
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public IModal Modal { get; set; } = modal;
}