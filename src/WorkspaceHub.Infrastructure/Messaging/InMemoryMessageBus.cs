using System.Collections.Concurrent;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using WorkspaceHub.Application.Interfaces;

namespace WorkspaceHub.Infrastructure.Messaging;

public class InMemoryMessageBus : IMessageBus
{
    private readonly ConcurrentDictionary<string, ConcurrentQueue<string>> _topics = new();
    private readonly ILogger<InMemoryMessageBus> _logger;

    public InMemoryMessageBus(ILogger<InMemoryMessageBus> logger)
    {
        _logger = logger;
    }

    public Task PublishAsync<T>(T message, string topic, CancellationToken cancellationToken = default) where T : class
    {
        var queue = _topics.GetOrAdd(topic, _ => new ConcurrentQueue<string>());
        var serialized = JsonSerializer.Serialize(message);

        queue.Enqueue(serialized);

        _logger.LogInformation(
            "Message published to topic '{Topic}': {MessageType} — {MessagePreview}",
            topic,
            typeof(T).Name,
            serialized.Length > 200 ? serialized[..200] + "..." : serialized);

        return Task.CompletedTask;
    }

    public bool TryDequeue(string topic, out string? message)
    {
        message = null;
        if (_topics.TryGetValue(topic, out var queue))
            return queue.TryDequeue(out message);
        return false;
    }
}
