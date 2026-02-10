namespace WorkspaceHub.Application.Interfaces;

/// <summary>
/// Abstraction over the message bus (Azure Service Bus).
/// Enables asynchronous, loosely-coupled communication between services.
/// Infrastructure provides the real implementation; tests can use an in-memory version.
/// </summary>
public interface IMessageBus
{
    /// <summary>
    /// Publishes a message to a topic/queue for asynchronous processing.
    /// </summary>
    /// <typeparam name="T">The message payload type.</typeparam>
    /// <param name="message">The message to publish.</param>
    /// <param name="topic">The topic or queue name.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task PublishAsync<T>(T message, string topic, CancellationToken cancellationToken = default) where T : class;
}
