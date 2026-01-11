using EShop.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Instagram.Infrastructure
{
    public class InstagramDbContextFactory : IDesignTimeDbContextFactory<EShopDbContext>
    {
        public EShopDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<EShopDbContext>();
            optionsBuilder.UseSqlServer("Server=.;Database=EShopDB;Trusted_Connection=True;");

            return new EShopDbContext(optionsBuilder.Options);
        }
    }
}
