using ReWorn.Common.Models.Traits;

namespace ReWorn.Common.Models;

public abstract class AuditedEntity<TKey> : Entity<TKey>, ICreationAuditedEntity, IModificationAuditedEntity
    where TKey : notnull
{
    public virtual long? CreatedBy { get; set; }
    public virtual DateTime CreatedAt { get; set; }
    public virtual long? ModifiedBy { get; set; }
    public virtual DateTime ModifiedAt { get; set; }
}
