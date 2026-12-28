namespace ReWorn.Common.Models.Traits;

public interface IModificationAuditedEntity
{
    long? ModifiedBy { get; set; }
    DateTime ModifiedAt { get; set; }
}
