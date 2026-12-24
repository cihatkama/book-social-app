using BookSocial.Catalog.Domain;
using Microsoft.EntityFrameworkCore;

namespace BookSocial.Catalog.Data;

public sealed class CatalogDbContext(DbContextOptions<CatalogDbContext> options) : DbContext(options)
{
    public const string Schema = "catalog";

    public DbSet<Work> Works => Set<Work>();
    public DbSet<Edition> Editions => Set<Edition>();
    public DbSet<Author> Authors => Set<Author>();
    public DbSet<WorkAuthor> WorkAuthors => Set<WorkAuthor>();
    public DbSet<ExternalRef> ExternalRefs => Set<ExternalRef>();
    public DbSet<ExternalSearch> ExternalSearches => Set<ExternalSearch>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.HasDefaultSchema(Schema);
        model.HasPostgresExtension("pg_trgm");

        model.Entity<Work>(work =>
        {
            work.Property(x => x.Id).ValueGeneratedNever();
            work.HasMany(x => x.Editions).WithOne().HasForeignKey(x => x.WorkId);
            work.HasIndex(x => x.SearchText).HasMethod("gin").HasOperators("gin_trgm_ops");
        });

        model.Entity<Edition>(edition =>
        {
            edition.Property(x => x.Id).ValueGeneratedNever();
            edition.HasIndex(x => x.Isbn13).IsUnique();
            edition.HasIndex(x => x.SearchTitle);
        });

        model.Entity<Author>(author =>
        {
            author.Property(x => x.Id).ValueGeneratedNever();
            author.HasIndex(x => x.SearchName).HasMethod("gin").HasOperators("gin_trgm_ops");
        });

        model.Entity<WorkAuthor>(link =>
        {
            link.HasKey(x => new { x.WorkId, x.AuthorId });
            link.HasOne(x => x.Work).WithMany(x => x.Authors).HasForeignKey(x => x.WorkId);
            link.HasOne(x => x.Author).WithMany(x => x.Works).HasForeignKey(x => x.AuthorId);
        });

        model.Entity<ExternalRef>(reference =>
        {
            reference.HasKey(x => new { x.Source, x.EntityType, x.ExternalId });
            reference.Property(x => x.EntityType).HasConversion<string>();
        });

        model.Entity<ExternalSearch>().HasKey(x => new { x.Source, x.Query, x.Language });
    }
}
