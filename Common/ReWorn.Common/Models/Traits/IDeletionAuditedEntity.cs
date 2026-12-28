namespace ReWorn.Common.Models.Traits;

public interface IDeletionAuditedEntity : ISoftDeleted
{
    long? DeletedBy { get; set; }
    DateTime? DeletedAt { get; set; }
}
