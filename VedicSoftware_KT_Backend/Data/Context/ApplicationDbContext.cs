using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace VedicSoftware_KT_Backend;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> optionsBuilder) : base(optionsBuilder)
    {
    }


    //public virtual DbSet<Geographic> Geographics => Set<Geographic>();
    public virtual DbSet<Panchang> Panchang { get; set; }
    public virtual DbSet<AvakhadaChakra> AvakhadaChakra { get; set; }
    //public virtual DbSet<SunAspects> SunAspects => Set<SunAspects>();
    //public virtual DbSet<MoonAspects> MoonAspects => Set<MoonAspects>();
    //public virtual DbSet<MarsAspects> MarsAspects => Set<MarsAspects>();
    //public virtual DbSet<MercuryAspects> MercuryAspects => Set<MercuryAspects>();
    //public virtual DbSet<JupiterAspects> JupiterAspects => Set<JupiterAspects>();
    //public virtual DbSet<VenusAspects> VenusAspects => Set<VenusAspects>();
    //public virtual DbSet<SaturnAspects> SaturnAspects => Set<SaturnAspects>();
    //public virtual DbSet<RahuAspects> RahuAspects => Set<RahuAspects>();
    //public virtual DbSet<KetuAspects> KetuAspects => Set<KetuAspects>();
    //public virtual DbSet<UranusAspects> UranusAspects => Set<UranusAspects>();
    //public virtual DbSet<NeptuneAspects> NeptuneAspects => Set<NeptuneAspects>();
    //public virtual DbSet<PlutoAspects> PlutoAspects => Set<PlutoAspects>();
    public virtual DbSet<PlantsAspects> PlantsAspects => Set<PlantsAspects>();


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        //modelBuilder.Entity<Geographic>(entity =>
        //{
        //    entity.Property(c => c.Chaugadhiya)
        //        .HasConversion(z => JsonConvert.SerializeObject(z), z => JsonConvert.DeserializeObject<List<string>>(z));

        //    entity.Property(h => h.Hora)
        //        .HasConversion(z => JsonConvert.SerializeObject(z), z => JsonConvert.DeserializeObject<List<string>>(z));

        //    entity.Property(r => r.Rahu_Kaal)
        //        .HasConversion(z => JsonConvert.SerializeObject(z), z => JsonConvert.DeserializeObject<List<DateTime>>(z));

        //    entity.Property(r => r.Karan)
        //        .HasConversion(z => JsonConvert.SerializeObject(z), z => JsonConvert.DeserializeObject<List<string>>(z));
        //});

        modelBuilder.Entity<Panchang>(entity =>
        {
            entity.HasKey(e => e.Date);

            entity.Property(e => e.Date)
                .HasMaxLength(255)
                .ValueGeneratedNever();

            entity.Property(e => e.Jupiter).HasMaxLength(255);

            entity.Property(e => e.JupiterDirection)
                .HasColumnName("Jupiter direction")
                .HasMaxLength(255);

            entity.Property(e => e.Ketu).HasMaxLength(255);

            entity.Property(e => e.KetuDirection)
                .HasColumnName("Ketu direction")
                .HasMaxLength(255);

            entity.Property(e => e.Mars).HasMaxLength(255);

            entity.Property(e => e.MarsDirection)
                .HasColumnName("Mars direction")
                .HasMaxLength(255);

            entity.Property(e => e.MercDirection)
                .HasColumnName("Merc direction")
                .HasMaxLength(255);

            entity.Property(e => e.Mercury).HasMaxLength(255);

            entity.Property(e => e.Moon).HasMaxLength(255);

            entity.Property(e => e.Neptune).HasMaxLength(255);

            entity.Property(e => e.Pluto).HasMaxLength(255);

            entity.Property(e => e.Rahu).HasMaxLength(255);

            entity.Property(e => e.RahuDirection)
                .HasColumnName("Rahu direction")
                .HasMaxLength(255);

            entity.Property(e => e.Saturn).HasMaxLength(255);

            entity.Property(e => e.SaturnDirection)
                .HasColumnName("Saturn direction")
                .HasMaxLength(255);

            entity.Property(e => e.Sun).HasMaxLength(255);

            entity.Property(e => e.Uranus).HasMaxLength(255);

            entity.Property(e => e.Venus).HasMaxLength(255);

            entity.Property(e => e.VenusDirection)
                .HasColumnName("Venus direction")
                .HasMaxLength(255);
        });

        modelBuilder.Entity<AvakhadaChakra>(entity =>
        {
            entity.HasKey(e => e.Sno);

            entity.Property(e => e.ConstellationNakshatra)
                .HasColumnName("Constellation/Nakshatra")
                .HasMaxLength(255);

            entity.Property(e => e.ElementsTatvaNakshatra)
                .HasColumnName("Elements (Tatva) nakshatra")
                .HasMaxLength(255);

            entity.Property(e => e.ElementsTatvaZodiac)
                .HasColumnName("Elements(Tatva) Zodiac")
                .HasMaxLength(255);

            entity.Property(e => e.EndDegree)
                .HasColumnName("End Degree")
                .HasMaxLength(255);

            entity.Property(e => e.FirstAlphabetLetter)
                .HasColumnName("First Alphabet letter")
                .HasMaxLength(255);

            entity.Property(e => e.GanaAsPerNakshatra)
                .HasColumnName("Gana (as per Nakshatra)")
                .HasMaxLength(255);

            entity.Property(e => e.LifeAim)
                .HasColumnName("Life Aim")
                .HasMaxLength(255);

            entity.Property(e => e.NadiNakshatra)
                .HasColumnName("Nadi (Nakshatra)")
                .HasMaxLength(255);

            entity.Property(e => e.NakshatraNameToBeDisplayed)
                .HasColumnName("Nakshatra Name to be displayed")
                .HasMaxLength(255);

            entity.Property(e => e.StartDegree)
                .HasColumnName("Start degree")
                .HasMaxLength(255);

            entity.Property(e => e.VarnaAsPerZodiac)
                .HasColumnName("Varna(as per zodiac)")
                .HasMaxLength(255);

            entity.Property(e => e.VasyaZodiacSign)
                .HasColumnName("Vasya(Zodiac sign)")
                .HasMaxLength(255);

            entity.Property(e => e.YoniNakshatra)
                .HasColumnName("Yoni (Nakshatra)")
                .HasMaxLength(255);

            entity.Property(e => e.ZodiacSign)
                .HasColumnName("Zodiac Sign")
                .HasMaxLength(255);
        });

    }

    //public override int SaveChanges()
    //{
    //    foreach (var entry in ChangeTracker.Entries())
    //    {
    //        var entity = entry.Entity;

    //        if (entry.State == EntityState.Deleted) //&& entity is ISoftDelete
    //        {
    //            entry.State = EntityState.Modified;
    //            entity.GetType().GetProperty("IsDelete")?.SetValue(entity, true);
    //        }
    //        //else
    //        //{
    //        //    //entry.State = EntityState.Unchanged;
    //        //    entity.GetType().GetProperty("IsDelete")?.SetValue(entity, false);
    //        //}
    //    }
    //    return base.SaveChanges();
    //}

}
