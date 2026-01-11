using EShop.Core;
using Microsoft.EntityFrameworkCore;
using EShop.Data.Models;
namespace EShop.Infrastructure 
{

    public class EShopDbContext : DbContext
    {
        public EShopDbContext(DbContextOptions<EShopDbContext> options) 
            : base(options)
        {
        }
        public DbSet<Order> Order { get; set; } = null!;
        public DbSet<Product> Product { get; set; } = null!;
        public DbSet<User> User { get; set; } = null!;
    }
}