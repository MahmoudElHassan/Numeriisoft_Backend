using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Reflection.Emit;

namespace VedicSoftware_KT_Backend;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> optionsBuilder) : base(optionsBuilder)
    {
    }


    public virtual DbSet<Geographic> Geographics => Set<Geographic>();


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Geographic>().Property(c => c.Chaugadhiya)
            .HasConversion(v => JsonConvert.SerializeObject(v), v => JsonConvert.DeserializeObject<List<string>>(v));

        modelBuilder.Entity<Geographic>().Property(h => h.Hora)
            .HasConversion(z => JsonConvert.SerializeObject(z), z => JsonConvert.DeserializeObject<List<string>>(z));
    }

    public override int SaveChanges()
    {
        foreach (var entry in ChangeTracker.Entries())
        {
            var entity = entry.Entity;

            if (entry.State == EntityState.Deleted) //&& entity is ISoftDelete
            {
                entry.State = EntityState.Modified;
                entity.GetType().GetProperty("IsDelete")?.SetValue(entity, true);
            }
            else
            {
                //entry.State = EntityState.Modified;
                entity.GetType().GetProperty("IsDelete")?.SetValue(entity, false);
            }
        }
        return base.SaveChanges();
    }
}
