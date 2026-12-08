using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using MusicHubMVC.Models;

namespace MusicHubMVC.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Administrador> Administrador { get; set; }

    public virtual DbSet<ArtistaMusica> ArtistaMusica { get; set; }

    public virtual DbSet<Artistas> Artistas { get; set; }

    public virtual DbSet<Genero> Genero { get; set; }

    public virtual DbSet<Musica> Musica { get; set; }

    public virtual DbSet<Playlist> Playlist { get; set; }

    public virtual DbSet<Usuario> Usuario { get; set; }

    public virtual DbSet<UsuarioOuvinte> UsuarioOuvinte { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Administrador>(entity =>
        {
            entity.HasKey(e => e.IdAdministrador).HasName("PK__Administ__2B3E34A849E4D4D4");

            entity.Property(e => e.IdAdministrador).ValueGeneratedNever();
            entity.Property(e => e.Tipo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("A")
                .IsFixedLength();

            entity.HasOne(d => d.Usuario).WithMany(p => p.Administrador)
                .HasPrincipalKey(p => new { p.IdUsuario, p.Tipo })
                .HasForeignKey(d => new { d.IdAdministrador, d.Tipo })
                .HasConstraintName("FK_Administrador_Usuario");
        });

        modelBuilder.Entity<ArtistaMusica>(entity =>
        {
            entity.HasKey(e => new { e.IdArtista, e.IdMusica });

            entity.HasIndex(e => e.IdMusica, "IX_ArtistaMusica_IdMusica");

            entity.HasIndex(e => e.IdMusica, "UX_ArtistaMusica_Principal")
                .IsUnique()
                .HasFilter("([Principal]=(1))");

            entity.HasOne(d => d.IdArtistaNavigation).WithMany(p => p.ArtistaMusica)
                .HasForeignKey(d => d.IdArtista)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ArtistaMusica_Artistas");

            entity.HasOne(d => d.IdMusicaNavigation).WithOne(p => p.ArtistaMusica)
                .HasForeignKey<ArtistaMusica>(d => d.IdMusica)
                .HasConstraintName("FK_ArtistaMusica_Musica");
        });

        modelBuilder.Entity<Artistas>(entity =>
        {
            entity.HasKey(e => e.IdArtista).HasName("PK__Artistas__0A2C19251E555AD1");

            entity.Property(e => e.Biografia)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.DataCriacaoArtista)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.MotivoInativacao)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.NomeArtista)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Genero>(entity =>
        {
            entity.HasKey(e => e.IdGenero).HasName("PK__Genero__0F83498838430B27");

            entity.HasIndex(e => e.NomeGenero, "UQ_Genero_NomeGenero").IsUnique();

            entity.Property(e => e.NomeGenero)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Musica>(entity =>
        {
            entity.HasKey(e => e.IdMusica).HasName("PK__Musica__F026ACA7C4B221E2");

            entity.HasIndex(e => e.CaminhoArquivo, "UQ_Musica_CaminhoArquivo").IsUnique();

            entity.Property(e => e.CaminhoArquivo)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.MotivoInativacao)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Titulo)
                .HasMaxLength(200)
                .IsUnicode(false);

            entity.HasMany(d => d.IdGenero).WithMany(p => p.IdMusica)
                .UsingEntity<Dictionary<string, object>>(
                    "GeneroMusica",
                    r => r.HasOne<Genero>().WithMany()
                        .HasForeignKey("IdGenero")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_GeneroMusica_Genero"),
                    l => l.HasOne<Musica>().WithMany()
                        .HasForeignKey("IdMusica")
                        .HasConstraintName("FK_GeneroMusica_Musica"),
                    j =>
                    {
                        j.HasKey("IdMusica", "IdGenero");
                        j.HasIndex(new[] { "IdGenero" }, "IX_GeneroMusica_IdGenero");
                    });
        });

        modelBuilder.Entity<Playlist>(entity =>
        {
            entity.HasKey(e => e.IdPlaylist).HasName("PK__Playlist__72ACF23B6E2408F4");

            entity.HasIndex(e => new { e.IdUsuario, e.NomePlaylist }, "UQ_Playlist_IdUsuario_NomePlaylist").IsUnique();

            entity.Property(e => e.DataCriacaoPlaylist)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.NomePlaylist)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.Playlist)
                .HasForeignKey(d => d.IdUsuario)
                .HasConstraintName("FK_Playlist_Usuario");

            entity.HasMany(d => d.IdMusica).WithMany(p => p.IdPlaylist)
                .UsingEntity<Dictionary<string, object>>(
                    "PlaylistMusica",
                    r => r.HasOne<Musica>().WithMany()
                        .HasForeignKey("IdMusica")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_PlaylistMusica_Musica"),
                    l => l.HasOne<Playlist>().WithMany()
                        .HasForeignKey("IdPlaylist")
                        .HasConstraintName("FK_PlaylistMusica_Playlist"),
                    j =>
                    {
                        j.HasKey("IdPlaylist", "IdMusica");
                        j.HasIndex(new[] { "IdMusica" }, "IX_PlaylistMusica_IdMusica");
                    });
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario).HasName("PK__Usuario__5B65BF97E67FAE01");

            entity.HasIndex(e => e.Email, "UQ_Usuario_Email").IsUnique();

            entity.HasIndex(e => new { e.IdUsuario, e.Tipo }, "UQ_Usuario_IdUsuario_Tipo").IsUnique();

            entity.Property(e => e.CaminhoFoto)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.DataCadastro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.MotivoInativacao)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Nome)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Senha)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Tipo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();

            entity.HasMany(d => d.IdMusica).WithMany(p => p.IdUsuario)
                .UsingEntity<Dictionary<string, object>>(
                    "FavoritarMusica",
                    r => r.HasOne<Musica>().WithMany()
                        .HasForeignKey("IdMusica")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_FavoritarMusica_Musica"),
                    l => l.HasOne<Usuario>().WithMany()
                        .HasForeignKey("IdUsuario")
                        .HasConstraintName("FK_FavoritarMusica_Usuario"),
                    j =>
                    {
                        j.HasKey("IdUsuario", "IdMusica");
                        j.HasIndex(new[] { "IdMusica" }, "IX_FavoritarMusica_IdMusica");
                    });
        });

        modelBuilder.Entity<UsuarioOuvinte>(entity =>
        {
            entity.HasKey(e => e.IdUsuarioOuvinte).HasName("PK__UsuarioO__4766EDE408FCF81F");

            entity.Property(e => e.IdUsuarioOuvinte).ValueGeneratedNever();
            entity.Property(e => e.Tipo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("O")
                .IsFixedLength();

            entity.HasOne(d => d.Usuario).WithMany(p => p.UsuarioOuvinte)
                .HasPrincipalKey(p => new { p.IdUsuario, p.Tipo })
                .HasForeignKey(d => new { d.IdUsuarioOuvinte, d.Tipo })
                .HasConstraintName("FK_UsuarioOuvinte_Usuario");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
