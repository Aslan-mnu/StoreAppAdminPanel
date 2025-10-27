using Microsoft.EntityFrameworkCore;
using StoreAppAdminPanel_DAL.Context;
using StoreAppAdminPanel_DAL.Repository.Abstracts;
using StoreAppAdminPanel_Domain.Entities.Concretes;

namespace StoreAppAdminPanel_DAL.Repository.Concretes;

public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
{
    

    public CategoryRepository(StoreAppDbContext context) : base(context)
    {
    }
    public async Task<Category?> GetCategoryByNameAsync(string name)
    {
        return await _context.Categories.FirstOrDefaultAsync(c => c.Name == name);
    }
}


