using Microsoft.EntityFrameworkCore;

namespace WebCode.Models
{
    public class WebCodeDbContext:DbContext
    {
        public WebCodeDbContext(DbContextOptions dbContextOptions) : base(dbContextOptions) { }
        public DbSet<Material > Materials { get; set; }
    }
}
