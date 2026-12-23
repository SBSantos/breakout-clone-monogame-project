namespace Breakout.Objects.Entities;

public class Entity
{
    /// <summary>
    /// Get or set if this entity is active.
    /// </summary>
    /// <remarks>
    /// Default value is set to true.
    /// </remarks>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Activates this entity.
    /// </summary>
    public void Activate()
        => IsActive = true;

    /// <summary>
    /// Deactivate this entity.
    /// </summary>
    public void Deactivate()
        => IsActive = false;
}
