namespace TravelOps.Domain.Entities;

public abstract class BaseEntity
{
    public Guid Id { get; protected set; }
    public Guid TenantId { get; protected set; }
    public DateTime CreatedAt { get; protected set; }
    public DateTime UpdatedAt { get; protected set; }

    protected BaseEntity()
    {
        Id = Guid.NewGuid();
        CreatedAt = DateTime.Now;
        UpdatedAt = DateTime.Now;
    }

    protected BaseEntity(Guid tenantId) : this()
    {
        TenantId = tenantId;
    }

    public void UpdateTimestamp()
    {
        UpdatedAt = DateTime.Now;
    }
}