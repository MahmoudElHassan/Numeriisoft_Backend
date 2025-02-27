using Microsoft.EntityFrameworkCore;

namespace VedicSoftware_KT_Backend;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> optionsBuilder) : base(optionsBuilder)
    {
    }


    public virtual DbSet<Panchang> Panchang { get; set; }
    public virtual DbSet<AvakhadaChakra> AvakhadaChakra { get; set; }
    public virtual DbSet<PlantsAspects> PlantsAspects { get; set; }
    public virtual DbSet<HinduMonths> HINDUMONTHS { get; set; }
    public virtual DbSet<HinduSeason> HINDUSEASONS { get; set; }
    public virtual DbSet<Chandrabala> CHANDRABALA { get; set; }
    public virtual DbSet<Tarabala> TARABALA { get; set; }
    public virtual DbSet<VastuInteriors> VastuInteriors { get; set; }
    public virtual DbSet<Muhurat> MUHURAT { get; set; }
    public virtual DbSet<MobileTwoDigits> MobileTwoDigits { get; set; }
    public virtual DbSet<DAILYREPORT> DAILYREPORT_ENG { get; set; }
    public virtual DbSet<NumberDescriptions> NumberDescriptions_ENG { get; set; }
    public virtual DbSet<PANCHPAKSHI> PANCHPAKSHI { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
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

}
