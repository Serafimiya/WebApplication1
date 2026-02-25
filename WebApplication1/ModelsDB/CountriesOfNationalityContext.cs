using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace WebApplication1.ModelsDB;

public partial class CountriesOfNationalityContext : DbContext
{
    public CountriesOfNationalityContext()
    {
    }

    public CountriesOfNationalityContext(DbContextOptions<CountriesOfNationalityContext> options)
        : base(options)
    {
    }

    public virtual DbSet<CountriesAlphabetically> CountriesAlphabeticallies { get; set; }

    public virtual DbSet<CountriesOfTheSkMN> CountriesOfTheSkMNs { get; set; }

    public virtual DbSet<CountriesWithoutPopulation> CountriesWithoutPopulations { get; set; }

    public virtual DbSet<Countries> Countries { get; set; }

    public virtual DbSet<CountryEthnicComposition> CountryEthnicCompositions { get; set; }

    public virtual DbSet<EthnicCompositionExpandedDatum> EthnicCompositionExpandedData { get; set; }

    public virtual DbSet<InformationAboutRussianGermansInArab> InformationAboutRussianGermansInArabs { get; set; }

    public virtual DbSet<NameNationalityLanguage> NameNationalityLanguages { get; set; }

    public virtual DbSet<NationalitiesInTheCountry> NationalitiesInTheCountries { get; set; }

    public virtual DbSet<Nationality> Nationalities { get; set; }

    public virtual DbSet<NumberOfNationalitiesRace> NumberOfNationalitiesRaces { get; set; }

    public virtual DbSet<RacesWithTheSameNationality> RacesWithTheSameNationalities { get; set; }

    public virtual DbSet<TheFirstTwoCountry> TheFirstTwoCountries { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server = localhost\\SQLEXPRESS; Database = CountriesOfNationality; Integrated Security = True; Encrypt = false");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CountriesAlphabetically>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("CountriesAlphabetically");

            entity.Property(e => e.Название).HasMaxLength(25);
        });

        modelBuilder.Entity<CountriesOfTheSkMN>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("CountriesOfTheSk/m/n");

            entity.Property(e => e.Материк).HasMaxLength(25);
            entity.Property(e => e.Название).HasMaxLength(25);
            entity.Property(e => e.Столица).HasMaxLength(25);
            entity.Property(e => e.ЧисленностьНаселенияМлн).HasColumnName("Численность населения (млн)");
        });

        modelBuilder.Entity<CountriesWithoutPopulation>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("CountriesWithoutPopulation");

            entity.Property(e => e.Материк).HasMaxLength(25);
            entity.Property(e => e.Название).HasMaxLength(25);
            entity.Property(e => e.Столица).HasMaxLength(25);
            entity.Property(e => e.ЧисленностьНаселенияМлн).HasColumnName("Численность населения (млн)");
        });

        modelBuilder.Entity<Countries>(entity =>
        {
            entity.HasKey(e => e.Idcountries).HasName("PK__Countrie__3214EC0758C5A299");

            entity.Property(e => e.Idcountries).HasColumnName("IDCountries");
            entity.Property(e => e.Capital).HasMaxLength(100);
            entity.Property(e => e.Continent).HasMaxLength(50);
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<CountryEthnicComposition>(entity =>
        {
            entity.HasKey(e => e.IdcountryEthnicComposition).HasName("PK__CountryE__3214EC07C242FB7D");

            entity.ToTable("CountryEthnicComposition");

            entity.Property(e => e.IdcountryEthnicComposition).HasColumnName("IDCountryEthnicComposition");
            entity.Property(e => e.Idcountries).HasColumnName("IDCountries");
            entity.Property(e => e.Idnationalities).HasColumnName("IDNationalities");

            entity.HasOne(d => d.IdcountriesNavigation).WithMany(p => p.CountryEthnicCompositions)
                .HasForeignKey(d => d.Idcountries)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Country");

            entity.HasOne(d => d.IdnationalitiesNavigation).WithMany(p => p.CountryEthnicCompositions)
                .HasForeignKey(d => d.Idnationalities)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Nationality");
        });

        modelBuilder.Entity<EthnicCompositionExpandedDatum>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("EthnicCompositionExpandedData");

            entity.Property(e => e.Национальность).HasMaxLength(25);
            entity.Property(e => e.Страна).HasMaxLength(25);
            entity.Property(e => e.ЧисленностьНародностей).HasColumnName("Численность народностей");
        });

        modelBuilder.Entity<InformationAboutRussianGermansInArab>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("InformationAboutRussianGermansInArabs");

            entity.Property(e => e.Название).HasMaxLength(25);
            entity.Property(e => e.Раса).HasMaxLength(25);
            entity.Property(e => e.Язык).HasMaxLength(25);
        });

        modelBuilder.Entity<NameNationalityLanguage>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("NameNationalityLanguage");

            entity.Property(e => e.Название).HasMaxLength(25);
            entity.Property(e => e.Язык).HasMaxLength(25);
        });

        modelBuilder.Entity<NationalitiesInTheCountry>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("NationalitiesInTheCountry");

            entity.Property(e => e.Страна).HasMaxLength(25);
        });

        modelBuilder.Entity<Nationality>(entity =>
        {
            entity.HasKey(e => e.Idnationalities).HasName("PK_Национальности");

            entity.Property(e => e.Idnationalities)
                .ValueGeneratedNever()
                .HasColumnName("IDNationalities");
            entity.Property(e => e.Language).HasMaxLength(25);
            entity.Property(e => e.Name).HasMaxLength(25);
            entity.Property(e => e.Race).HasMaxLength(25);
        });

        modelBuilder.Entity<NumberOfNationalitiesRace>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("NumberOfNationalitiesRaces");

            entity.Property(e => e.Раса).HasMaxLength(25);
        });

        modelBuilder.Entity<RacesWithTheSameNationality>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("RacesWithTheSameNationality");

            entity.Property(e => e.Раса).HasMaxLength(25);
        });

        modelBuilder.Entity<TheFirstTwoCountry>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("TheFirstTwoCountries");

            entity.Property(e => e.Материк).HasMaxLength(25);
            entity.Property(e => e.Название).HasMaxLength(25);
            entity.Property(e => e.Столица).HasMaxLength(25);
            entity.Property(e => e.ЧисленностьНаселенияМлн).HasColumnName("Численность населения (млн)");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
