using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using aula11b.Models;

namespace aula11.Dados
{
    public class AdocaoDBContext (DbContextOptions<AdocaoDBContext> options) : DbContext (options)
    {
        public DbSet<Abrigo> Abrigo => Set<Abrigo>();
        public DbSet<Animal> Animal => Set<Animal>();
        public DbSet<Usuario> Usuario => Set<Usuario>();
        public DbSet<Preferencias_Usuario> Preferencias_Usuario => Set<Preferencias_Usuario>();
        public DbSet<Chat> Chat => Set<Chat>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Abrigo>().ToTable("Abrigo").HasKey(a => a.id_abrigo);
            modelBuilder.Entity<Animal>().ToTable("Animal").HasKey(a => a.id_animal);
            modelBuilder.Entity<Usuario>().ToTable("Usuario").HasKey(u => u.id_usuario);
            modelBuilder.Entity<Preferencias_Usuario>()
                .ToTable("Preferencias_usuario")
                .HasKey(p => p.id_preferencia);
            modelBuilder.Entity<Chat>().ToTable("Chat").HasKey(c => c.id_chat);

            modelBuilder.Entity<Usuario>()
                .Property(u => u.senha)
                .HasColumnType("varchar(255)");

            modelBuilder.Entity<Preferencias_Usuario>()
                .HasOne(p => p.Usuario)
                .WithMany(u => u.Preferencias)
                .HasForeignKey(p => p.id_usuario);

            base.OnModelCreating(modelBuilder);
        }
    }
}