using Microsoft.EntityFrameworkCore;
using TestConfig.Domain.Entities;
using TestConfig.Infrastructure.Converters;

namespace TestConfig.Infrastructure;

public class ConfigDbContext(DbContextOptions<ConfigDbContext> options) : DbContext(options)
{
    public DbSet<Configuration> Configurations { get; set; }
    public DbSet<ConfigurationVersion> ConfigurationVersions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Configuration>(cfg =>
        {
            cfg.HasKey(c => c.Id);

            cfg.Property(c => c.Id)
                .ValueGeneratedNever();
            
            cfg.Ignore(c => c.Versions);
            
            cfg.OwnsMany<ConfigurationVersion>("_versions", v =>
            {
                v.WithOwner()
                    .HasForeignKey(cv => cv.ConfigurationId);
                
                v.HasKey(cv => cv.Id);
                
                v.Property(cv => cv.Id)
                    .ValueGeneratedNever();
            
                v.Property(cv => cv.Settings)
                    .HasColumnType("jsonb")
                    .HasConversion<JsonSettingsConverter>();
            });
        });
        
        base.OnModelCreating(modelBuilder);
    }
}