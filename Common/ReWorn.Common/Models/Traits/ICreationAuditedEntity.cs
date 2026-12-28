namespace ReWorn.Common.Models.Traits;

public interface ICreationAuditedEntity
{
    long? CreatedBy { get; set; }
    DateTime CreatedAt { get; set; }
}
