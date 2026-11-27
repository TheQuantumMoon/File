using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using HWT.EntityFramework.Entities;
namespace HWT.EntityFramework;

public partial class ProjectdbContext : DbContext
{
    public ProjectdbContext()
    {
    }

    public ProjectdbContext(DbContextOptions<ProjectdbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<DatasetVersie> DatasetVersies { get; set; }

    public virtual DbSet<Gebruiker> Gebruikers { get; set; }

    public virtual DbSet<Locatie> Locaties { get; set; }

    public virtual DbSet<Meting> Metings { get; set; }

    public virtual DbSet<Parameter> Parameters { get; set; }

    public virtual DbSet<Project> Projects { get; set; }

    public virtual DbSet<Staalname> Staalnames { get; set; }

    public virtual DbSet<WijzigingLog> WijzigingLogs { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DatasetVersie>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("dataset_versie_pkey");

            entity.ToTable("dataset_versie");

            entity.HasIndex(e => new { e.ProjectId, e.VersieNummer }, "dataset_versie_project_versie_uk").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.BestandPadOfUrl).HasColumnName("bestand_pad_of_url");
            entity.Property(e => e.BronBestandNaam).HasColumnName("bron_bestand_naam");
            entity.Property(e => e.GeuploadDoorId).HasColumnName("geupload_door_id");
            entity.Property(e => e.GeuploadOp)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("geupload_op");
            entity.Property(e => e.ProjectId).HasColumnName("project_id");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasColumnName("status");
            entity.Property(e => e.TemplateType)
                .HasMaxLength(50)
                .HasColumnName("template_type");
            entity.Property(e => e.VersieNummer).HasColumnName("versie_nummer");

            entity.HasOne(d => d.GeuploadDoor).WithMany(p => p.DatasetVersies)
                .HasForeignKey(d => d.GeuploadDoorId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("dataset_versie_geupload_door_id_fkey");

            entity.HasOne(d => d.Project).WithMany(p => p.DatasetVersies)
                .HasForeignKey(d => d.ProjectId)
                .HasConstraintName("dataset_versie_project_id_fkey");
        });

        modelBuilder.Entity<Gebruiker>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("gebruiker_pkey");

            entity.ToTable("gebruiker");

            entity.HasIndex(e => e.Email, "gebruiker_email_key").IsUnique();

            entity.HasIndex(e => e.HogentId, "gebruiker_hogent_id_key").IsUnique();

            entity.HasIndex(e => e.IdentityserverId, "gebruiker_identityserver_id_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AangemaaktOp)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("aangemaakt_op");
            entity.Property(e => e.Email)
                .HasMaxLength(254)
                .HasColumnName("email");
            entity.Property(e => e.HogentId)
                .HasMaxLength(100)
                .HasColumnName("hogent_id");
            entity.Property(e => e.IdentityserverId)
                .HasMaxLength(255)
                .HasColumnName("identityserver_id");
            entity.Property(e => e.Naam)
                .HasMaxLength(150)
                .HasColumnName("naam");
            entity.Property(e => e.Rol)
                .HasMaxLength(30)
                .HasColumnName("rol");
        });

        modelBuilder.Entity<Locatie>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("locatie_pkey");

            entity.ToTable("locatie");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasColumnName("code");
            entity.Property(e => e.GpsLat).HasColumnName("gps_lat");
            entity.Property(e => e.GpsLon).HasColumnName("gps_lon");
            entity.Property(e => e.WaterloopNaam)
                .HasMaxLength(150)
                .HasColumnName("waterloop_naam");
            entity.Property(e => e.Watertype)
                .HasMaxLength(50)
                .HasColumnName("watertype");
        });

        modelBuilder.Entity<Meting>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("meting_pkey");

            entity.ToTable("meting");

            entity.HasIndex(e => e.ParameterId, "meting_parameter_id_idx");

            entity.HasIndex(e => new { e.StaalnameId, e.ParameterId }, "meting_staalname_parameter_uk").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.EenheidInBestand)
                .HasMaxLength(50)
                .HasColumnName("eenheid_in_bestand");
            entity.Property(e => e.IsAchterafGecorrigeerd).HasColumnName("is_achteraf_gecorrigeerd");
            entity.Property(e => e.ParameterId).HasColumnName("parameter_id");
            entity.Property(e => e.RuweTekstWaarde).HasColumnName("ruwe_tekst_waarde");
            entity.Property(e => e.StaalnameId).HasColumnName("staalname_id");
            entity.Property(e => e.Waarde).HasColumnName("waarde");

            entity.HasOne(d => d.Parameter).WithMany(p => p.Metings)
                .HasForeignKey(d => d.ParameterId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("meting_parameter_id_fkey");

            entity.HasOne(d => d.Staalname).WithMany(p => p.Metings)
                .HasForeignKey(d => d.StaalnameId)
                .HasConstraintName("meting_staalname_id_fkey");
        });

        modelBuilder.Entity<Parameter>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("parameter_pkey");

            entity.ToTable("parameter");

            entity.HasIndex(e => e.Code, "parameter_code_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Categorie)
                .HasMaxLength(50)
                .HasColumnName("categorie");
            entity.Property(e => e.Code)
                .HasMaxLength(100)
                .HasColumnName("code");
            entity.Property(e => e.IsActief)
                .HasDefaultValue(true)
                .HasColumnName("is_actief");
            entity.Property(e => e.Naam)
                .HasMaxLength(150)
                .HasColumnName("naam");
            entity.Property(e => e.StandaardEenheid)
                .HasMaxLength(50)
                .HasColumnName("standaard_eenheid");
        });

        modelBuilder.Entity<Project>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("project_pkey");

            entity.ToTable("project");

            entity.HasIndex(e => e.ProjectCode, "project_project_code_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AangemaaktDoorId).HasColumnName("aangemaakt_door_id");
            entity.Property(e => e.BeschrijvingMetadata).HasColumnName("beschrijving_metadata");
            entity.Property(e => e.CkanPackageId)
                .HasMaxLength(255)
                .HasColumnName("ckan_package_id");
            entity.Property(e => e.IsHistorisch).HasColumnName("is_historisch");
            entity.Property(e => e.ProjectCode)
                .HasMaxLength(50)
                .HasColumnName("project_code");
            entity.Property(e => e.SharepointUrl).HasColumnName("sharepoint_url");
            entity.Property(e => e.Titel)
                .HasMaxLength(200)
                .HasColumnName("titel");
            entity.Property(e => e.TypeAnalyse)
                .HasMaxLength(100)
                .HasColumnName("type_analyse");

            entity.HasOne(d => d.AangemaaktDoor).WithMany(p => p.Projects)
                .HasForeignKey(d => d.AangemaaktDoorId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("project_aangemaakt_door_id_fkey");
        });

        modelBuilder.Entity<Staalname>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("staalname_pkey");

            entity.ToTable("staalname");

            entity.HasIndex(e => e.DatasetVersieId, "staalname_dataset_versie_id_idx");

            entity.HasIndex(e => e.LocatieId, "staalname_locatie_id_idx");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DatasetVersieId).HasColumnName("dataset_versie_id");
            entity.Property(e => e.DatumTijdstip).HasColumnName("datum_tijdstip");
            entity.Property(e => e.FilterStatus)
                .HasMaxLength(20)
                .HasColumnName("filter_status");
            entity.Property(e => e.FinaleMmifScore).HasColumnName("finale_mmif_score");
            entity.Property(e => e.LocatieId).HasColumnName("locatie_id");
            entity.Property(e => e.MeetInstantie)
                .HasMaxLength(30)
                .HasColumnName("meet_instantie");
            entity.Property(e => e.Opmerkingen).HasColumnName("opmerkingen");

            entity.HasOne(d => d.DatasetVersie).WithMany(p => p.Staalnames)
                .HasForeignKey(d => d.DatasetVersieId)
                .HasConstraintName("staalname_dataset_versie_id_fkey");

            entity.HasOne(d => d.Locatie).WithMany(p => p.Staalnames)
                .HasForeignKey(d => d.LocatieId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("staalname_locatie_id_fkey");
        });

        modelBuilder.Entity<WijzigingLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("wijziging_log_pkey");

            entity.ToTable("wijziging_log");

            entity.HasIndex(e => e.GewijzigdDoorId, "wijziging_log_gewijzigd_door_id_idx");

            entity.HasIndex(e => e.MetingId, "wijziging_log_meting_id_idx");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.GewijzigdDoorId).HasColumnName("gewijzigd_door_id");
            entity.Property(e => e.GewijzigdOp)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("gewijzigd_op");
            entity.Property(e => e.MetingId).HasColumnName("meting_id");
            entity.Property(e => e.NieuweWaarde).HasColumnName("nieuwe_waarde");
            entity.Property(e => e.OudeWaarde).HasColumnName("oude_waarde");
            entity.Property(e => e.Reden).HasColumnName("reden");

            entity.HasOne(d => d.GewijzigdDoor).WithMany(p => p.WijzigingLogs)
                .HasForeignKey(d => d.GewijzigdDoorId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("wijziging_log_gewijzigd_door_id_fkey");

            entity.HasOne(d => d.Meting).WithMany(p => p.WijzigingLogs)
                .HasForeignKey(d => d.MetingId)
                .HasConstraintName("wijziging_log_meting_id_fkey");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
