using Domain.Primitives;

public abstract class AuditableEntity<TId> : Entity<TId>
{
    public string CreatedBy { get; set; } 
    public string? EditedBy { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? EditedAt { get; set; }

    protected AuditableEntity(TId id) : base(id)
    {
    }
    protected AuditableEntity() { }
}


