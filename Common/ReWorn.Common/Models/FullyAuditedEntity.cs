using ReWorn.Common.Models.Traits;

namespace ReWorn.Common.Models;

public abstract class FullyAuditedEntity<TKey> : AuditedEntity<TKey>, IDeletionAuditedEntity
    where TKey : notnull
{
    public virtual long? DeletedBy { get; set; }
    public virtual DateTime? DeletedAt { get; set; }
    public virtual bool Deleted { get; set; }
}
