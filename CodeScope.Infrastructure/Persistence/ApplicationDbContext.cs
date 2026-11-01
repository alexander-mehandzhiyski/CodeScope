using Microsoft.EntityFrameworkCore;
using CodeScope.Domain.Entites;

namespace CodeScope.Infrastructure.Persistence
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<CodeAnalysis> CodeAnalyses { get; set; } = null!;
    }
}
