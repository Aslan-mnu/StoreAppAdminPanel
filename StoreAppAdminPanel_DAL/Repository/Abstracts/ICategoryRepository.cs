using StoreAppAdminPanel_Domain.Entities.Concretes;

namespace StoreAppAdminPanel_DAL.Repository.Abstracts;

public interface ICategoryRepository:IGenericRepository<Category>
{
    public Task<Category?> GetCategoryByNameAsync(string name);
}
