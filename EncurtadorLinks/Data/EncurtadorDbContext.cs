using EncurtadorLinks.Models;
using Microsoft.EntityFrameworkCore;

namespace EncurtadorLinks.Data
{
    public class EncurtadorDbContext(DbContextOptions<EncurtadorDbContext> options) : DbContext(options)
    {
        public DbSet<Link> Links => Set<Link>();

        protected override void OnModelCreating(ModelBuilder modelBuilder) {
            modelBuilder.Entity<Link>(link =>
            {
                link.Property(x => x.Codigo).HasMaxLength(Link.TamanhoCodigo).IsUnicode(false);
                link.HasIndex(x => x.Codigo).IsUnique();
                link.Property(x => x.UrlOriginal).HasMaxLength(Link.TamanhoLimiteUrl);
            });
        }

    }
}
