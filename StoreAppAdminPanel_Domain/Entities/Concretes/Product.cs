using StoreAppAdminPanel_Domain.Entities.Abstracts;

namespace StoreAppAdminPanel_Domain.Entities.Concretes;

public class Product : Entity
{
    public string? Name { get; set; }
    public string? Description { get; set; }
    public float? Price { get; set; }

    public int? CategoryId { get; set; }
    public Category? Category { get; set; }
}
