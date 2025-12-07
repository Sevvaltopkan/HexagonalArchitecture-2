using HexagonalSample.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HexagonalSample.Persistence.EFData
{
    public class MyContext : DbContext
    {
        public MyContext(DbContextOptions<MyContext> options):base(options)
        {

        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }

    }
}
