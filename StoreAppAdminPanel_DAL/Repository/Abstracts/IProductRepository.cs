using StoreAppAdminPanel_Domain.Entities.Concretes;

namespace StoreAppAdminPanel_DAL.Repository.Abstracts;

public interface IProductRepository:IGenericRepository<Product>
{
   public Task<List<Product>> GetProductsWithCategoryAsync();
}
