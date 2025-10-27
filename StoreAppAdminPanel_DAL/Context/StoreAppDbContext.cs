using Microsoft.EntityFrameworkCore;
using StoreAppAdminPanel_Domain.Entities.Concretes;

namespace StoreAppAdminPanel_DAL.Context;

public class StoreAppDbContext :DbContext
{
    public StoreAppDbContext(DbContextOptions<StoreAppDbContext> options) : base(options)
    {

    }

    public DbSet<Product> Products { get; set; }
    public DbSet<Category> Categories { get; set; }

}
