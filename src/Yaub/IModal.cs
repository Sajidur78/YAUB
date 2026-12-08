namespace Yaub;
using DSharpPlus.EventArgs;

public interface IModal : IDisposable
{
    Task Submit(DiscordClient client, ModalSubmitEventArgs submitEvent, IServiceProvider services);
    Task Build(DiscordInteractionResponseBuilder builder, InteractionContext interaction);
}