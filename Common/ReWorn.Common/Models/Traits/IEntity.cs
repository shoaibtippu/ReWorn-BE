namespace ReWorn.Common.Models.Traits;

public interface IEntity<TKey> where TKey : notnull
{
    TKey Id { get; set; }
    bool IsTransient();
}
