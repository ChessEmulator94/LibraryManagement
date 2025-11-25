namespace LibraryManagement.Domain.Infrastructure;

/// <summary>
/// Base class for event-sourced aggregates
/// </summary>
public abstract class EventSourced<TAggregate, TId>
    where TAggregate : EventSourced<TAggregate, TId>, new()
{
    private readonly List<object> _uncommittedEvents = [];

    protected EventSourced(TId id)
    {
        Id = id;
    }

    public TId Id { get; }

    public IReadOnlyList<object> UncommittedEvents => _uncommittedEvents.AsReadOnly();

    /// <summary>
    /// Apply an event and add it to uncommitted events
    /// </summary>
    protected Result<TAggregate> ApplyEvent(object @event)
    {
        ApplyChange(@event, isNew: true);
        return Result.For((TAggregate)this);
    }

    /// <summary>
    /// Load aggregate from historical events
    /// </summary>
    public void LoadFromHistory(IEnumerable<object> events)
    {
        foreach (var @event in events)
        {
            ApplyChange(@event, isNew: false);
        }
    }

    private void ApplyChange(object @event, bool isNew)
    {
        // Use reflection to call the appropriate When method
        var method = GetType().GetMethod("When", [@event.GetType()]);
        method?.Invoke(this, [@event]);

        if (isNew)
        {
            _uncommittedEvents.Add(@event);
        }
    }

    public void MarkEventsAsCommitted()
    {
        _uncommittedEvents.Clear();
    }
}