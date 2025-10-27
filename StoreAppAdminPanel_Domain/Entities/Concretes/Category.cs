using StoreAppAdminPanel_Domain.Entities.Abstracts;

namespace StoreAppAdminPanel_Domain.Entities.Concretes;

public class Category : Entity
{
    public string? Name { get; set; }

    public ICollection<Product>? Products { get; set; }
}
