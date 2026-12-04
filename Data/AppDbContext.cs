using IncidentCopilotService.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace IncidentCopilotService.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext
{
    public DbSet<RunbookChunk> RunbookChunks { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Automatically enables CREATE EXTENSIONS IF NOT EXISTS vector
        modelBuilder.HasPostgresExtension("vector");
        //base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<RunbookChunk>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Embedding).HasColumnType("vector(1536)");
        });
    }
}