namespace TaskFlow.Domain.Entities;

/// <summary>Base class for all domain entities with a strongly-typed identifier.</summary>
/// <typeparam name="TId">The type of the entity identifier.</typeparam>
public abstract class Entity<TId> where TId : notnull
{
    /// <summary>Initializes a new entity with the specified identifier.</summary>
    /// <param name="id">The unique identifier for this entity.</param>
    protected Entity(TId id) => Id = id;

    /// <summary>Gets the unique identifier of this entity.</summary>
    public TId Id { get; }
}
