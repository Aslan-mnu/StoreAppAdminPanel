using Microsoft.EntityFrameworkCore;
using StoreAppAdminPanel_DAL.Context;
using StoreAppAdminPanel_DAL.Repository.Abstracts;
using StoreAppAdminPanel_Domain.Entities.Concretes;

namespace StoreAppAdminPanel_DAL.Repository.Concretes;

public class ProductRepository:GenericRepository<Product>,IProductRepository
{
    private readonly StoreAppDbContext _context;

    public ProductRepository(StoreAppDbContext context):base(context)
    {
        _context = context;
    }
  

    public Task<List<Product>> GetProductsWithCategoryAsync()
    {

        return _context.Products.Include(p => p.Category).ToListAsync();
    }
}
