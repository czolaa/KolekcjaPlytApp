using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace KolekcjaPlytApp.Models;

public partial class KolekcjaPlytContext : DbContext
{
    public KolekcjaPlytContext()
    {
    }

    public KolekcjaPlytContext(DbContextOptions<KolekcjaPlytContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Album> Album { get; set; }

    public virtual DbSet<Artysta> Artysta { get; set; }

    public virtual DbSet<Egzemplarz> Egzemplarz { get; set; }

    public virtual DbSet<Formaty> Formaty { get; set; }

    public virtual DbSet<Gatunek> Gatunek { get; set; }

    public virtual DbSet<Pozyczajacy> Pozyczajacy { get; set; }

    public virtual DbSet<Utwor> Utwor { get; set; }

    public virtual DbSet<Wypozyczenie> Wypozyczenie { get; set; }

    public virtual DbSet<Wytwornia> Wytwornia { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=DESKTOP-40JEHHB\\SQLEXPRESS;Database=KolekcjaPlyt;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Album>(entity =>
        {
            entity.HasKey(e => e.IdAlbumu).HasName("PK__ALBUM__4902640EF8ACEF14");

            entity.ToTable("ALBUM");

            entity.Property(e => e.IdAlbumu).HasColumnName("ID_Albumu");
            entity.Property(e => e.IdArtysty).HasColumnName("ID_Artysty");
            entity.Property(e => e.IdWytworni).HasColumnName("ID_Wytworni");
            entity.Property(e => e.OkladkaUrl)
                .HasMaxLength(500)
                .HasColumnName("okladka_URL");
            entity.Property(e => e.RokPublikacji).HasColumnName("rok_publikacji");
            entity.Property(e => e.Tytul)
                .HasMaxLength(255)
                .HasColumnName("tytul");

            entity.HasOne(d => d.IdArtystyNavigation).WithMany(p => p.Album)
                .HasForeignKey(d => d.IdArtysty)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ALBUM__ID_Artyst__5629CD9C");

            entity.HasOne(d => d.IdWytworniNavigation).WithMany(p => p.Album)
                .HasForeignKey(d => d.IdWytworni)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK__ALBUM__ID_Wytwor__571DF1D5");

            entity.HasMany(d => d.IdGatunku).WithMany(p => p.IdAlbumu)
                .UsingEntity<Dictionary<string, object>>(
                    "AlbumGatunek",
                    r => r.HasOne<Gatunek>().WithMany()
                        .HasForeignKey("IdGatunku")
                        .HasConstraintName("FK__ALBUM_GAT__ID_Ga__5AEE82B9"),
                    l => l.HasOne<Album>().WithMany()
                        .HasForeignKey("IdAlbumu")
                        .HasConstraintName("FK__ALBUM_GAT__ID_Al__59FA5E80"),
                    j =>
                    {
                        j.HasKey("IdAlbumu", "IdGatunku").HasName("PK__ALBUM_GA__0816F5C32078E1FD");
                        j.ToTable("ALBUM_GATUNEK");
                        j.IndexerProperty<int>("IdAlbumu").HasColumnName("ID_Albumu");
                        j.IndexerProperty<int>("IdGatunku").HasColumnName("ID_Gatunku");
                    });
        });

        modelBuilder.Entity<Artysta>(entity =>
        {
            entity.HasKey(e => e.IdArtysty).HasName("PK__ARTYSTA__13E86F951D174EEF");

            entity.ToTable("ARTYSTA");

            entity.Property(e => e.IdArtysty).HasColumnName("ID_Artysty");
            entity.Property(e => e.Kraj)
                .HasMaxLength(100)
                .HasColumnName("kraj");
            entity.Property(e => e.Nazwa)
                .HasMaxLength(255)
                .HasColumnName("nazwa");
            entity.Property(e => e.RokZalozenia).HasColumnName("rok_zalozenia");
        });

        modelBuilder.Entity<Egzemplarz>(entity =>
        {
            entity.HasKey(e => e.IdEgzemplarza).HasName("PK__EGZEMPLA__278A858038E2C749");

            entity
                .ToTable("EGZEMPLARZ", tb => tb.HasTrigger("trg_weryfikuj_chronologie_wydania"))
                .ToTable(tb => tb.IsTemporal(ttb =>
                    {
                        ttb.UseHistoryTable("EGZEMPLARZ_Historia", "dbo");
                        ttb
                            .HasPeriodStart("WazneOd")
                            .HasColumnName("WazneOd");
                        ttb
                            .HasPeriodEnd("WazneDo")
                            .HasColumnName("WazneDo");
                    }));

            entity.Property(e => e.IdEgzemplarza).HasColumnName("ID_Egzemplarza");
            entity.Property(e => e.CenaNabycia)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("cena_nabycia");
            entity.Property(e => e.DataZakupu).HasColumnName("data_zakupu");
            entity.Property(e => e.DiscogsId)
                .HasMaxLength(50)
                .HasColumnName("discogs_ID");
            entity.Property(e => e.IdAlbumu).HasColumnName("ID_Albumu");
            entity.Property(e => e.IdFormatu).HasColumnName("ID_Formatu");
            entity.Property(e => e.MiejsceZakupu)
                .HasMaxLength(255)
                .HasColumnName("miejsce_zakupu");
            entity.Property(e => e.NrKatalogowy)
                .HasMaxLength(100)
                .HasColumnName("nr_katalogowy");
            entity.Property(e => e.OcenaMuzyczna).HasColumnName("ocena_muzyczna");
            entity.Property(e => e.RokWydania).HasColumnName("rok_wydania");
            entity.Property(e => e.StanNosnika)
                .HasMaxLength(50)
                .HasColumnName("stan_nosnika");
            entity.Property(e => e.StanOpakowania)
                .HasMaxLength(50)
                .HasColumnName("stan_opakowania");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasDefaultValue("Dostępny")
                .HasColumnName("status");

            entity.HasOne(d => d.IdAlbumuNavigation).WithMany(p => p.Egzemplarz)
                .HasForeignKey(d => d.IdAlbumu)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__EGZEMPLAR__ID_Al__66603565");

            entity.HasOne(d => d.IdFormatuNavigation).WithMany(p => p.Egzemplarz)
                .HasForeignKey(d => d.IdFormatu)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__EGZEMPLAR__ID_Fo__6754599E");
        });

        modelBuilder.Entity<Formaty>(entity =>
        {
            entity.HasKey(e => e.IdFormatu).HasName("PK__FORMATY__7360C8914EB2A249");

            entity.ToTable("FORMATY");

            entity.Property(e => e.IdFormatu).HasColumnName("ID_Formatu");
            entity.Property(e => e.Edycja)
                .HasMaxLength(100)
                .HasColumnName("edycja");
            entity.Property(e => e.TypNosnika)
                .HasMaxLength(50)
                .HasColumnName("typ_nosnika");
        });

        modelBuilder.Entity<Gatunek>(entity =>
        {
            entity.HasKey(e => e.IdGatunku).HasName("PK__GATUNEK__11491CD502281DDA");

            entity.ToTable("GATUNEK");

            entity.Property(e => e.IdGatunku).HasColumnName("ID_Gatunku");
            entity.Property(e => e.Nazwa)
                .HasMaxLength(100)
                .HasColumnName("nazwa");
        });

        modelBuilder.Entity<Pozyczajacy>(entity =>
        {
            entity.HasKey(e => e.IdPozyczajacego).HasName("PK__POZYCZAJ__2164BEBD1DB22133");

            entity.ToTable("POZYCZAJACY", tb => tb.HasTrigger("trg_ochrona_historii_pozyczajacych"));

            entity.Property(e => e.IdPozyczajacego).HasColumnName("ID_Pozyczajacego");
            entity.Property(e => e.Imie)
                .HasMaxLength(100)
                .HasColumnName("imie");
            entity.Property(e => e.Nazwisko)
                .HasMaxLength(100)
                .HasColumnName("nazwisko");
            entity.Property(e => e.Telefon)
                .HasMaxLength(20)
                .HasColumnName("telefon");
        });

        modelBuilder.Entity<Utwor>(entity =>
        {
            entity.HasKey(e => e.IdUtworu).HasName("PK__UTWOR__EAC972F3A2113DF1");

            entity.ToTable("UTWOR", tb => tb.HasTrigger("trg_unikalny_nr_sciezki"));

            entity.Property(e => e.IdUtworu).HasColumnName("ID_Utworu");
            entity.Property(e => e.CzasTrwania).HasColumnName("czas_trwania");
            entity.Property(e => e.IdAlbumu).HasColumnName("ID_Albumu");
            entity.Property(e => e.NrSciezki).HasColumnName("nr_sciezki");
            entity.Property(e => e.Tytul)
                .HasMaxLength(255)
                .HasColumnName("tytul");

            entity.HasOne(d => d.IdAlbumuNavigation).WithMany(p => p.Utwor)
                .HasForeignKey(d => d.IdAlbumu)
                .HasConstraintName("FK__UTWOR__ID_Albumu__5EBF139D");
        });

        modelBuilder.Entity<Wypozyczenie>(entity =>
        {
            entity.HasKey(e => e.IdWypozyczenia).HasName("PK__WYPOZYCZ__C62920D53A9FED13");

            entity.ToTable("WYPOZYCZENIE", tb =>
                {
                    tb.HasTrigger("trg_auto_status_wydanie");
                    tb.HasTrigger("trg_auto_status_zwrot");
                    tb.HasTrigger("trg_blokada_podwojnego_wypozyczenia");
                    tb.HasTrigger("trg_limit_wypozyczen");
                });

            entity.Property(e => e.IdWypozyczenia).HasColumnName("ID_Wypozyczenia");
            entity.Property(e => e.DataWydania).HasColumnName("data_wydania");
            entity.Property(e => e.IdEgzemplarza).HasColumnName("ID_Egzemplarza");
            entity.Property(e => e.IdPozyczajacego).HasColumnName("ID_Pozyczajacego");
            entity.Property(e => e.PlanowanaDataZwrotu).HasColumnName("planowana_data_zwrotu");
            entity.Property(e => e.RzeczywistaDataZwrotu).HasColumnName("rzeczywista_data_zwrotu");

            entity.HasOne(d => d.IdEgzemplarzaNavigation).WithMany(p => p.Wypozyczenie)
                .HasForeignKey(d => d.IdEgzemplarza)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__WYPOZYCZE__ID_Eg__6C190EBB");

            entity.HasOne(d => d.IdPozyczajacegoNavigation).WithMany(p => p.Wypozyczenie)
                .HasForeignKey(d => d.IdPozyczajacego)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__WYPOZYCZE__ID_Po__6D0D32F4");
        });

        modelBuilder.Entity<Wytwornia>(entity =>
        {
            entity.HasKey(e => e.IdWytworni).HasName("PK__WYTWORNI__CC4C9BB98A1807B7");

            entity.ToTable("WYTWORNIA");

            entity.Property(e => e.IdWytworni).HasColumnName("ID_Wytworni");
            entity.Property(e => e.Nazwa)
                .HasMaxLength(255)
                .HasColumnName("nazwa");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
