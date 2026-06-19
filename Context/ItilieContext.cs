using Microsoft.EntityFrameworkCore;
using Museu_ITILIE.Models;

namespace Museu_ITILIE.Context
{
    public class ItilieContext : DbContext
    {
        public ItilieContext(DbContextOptions<ItilieContext> options) : base(options) { }

        public DbSet<Artista> Artista { get; set; }
        public DbSet<Usuario> Usuario { get; set; }
        public DbSet<Obra> Obra { get; set; }
        public DbSet<LikeObra> Like_Obra { get; set; }

        public DbSet<ComentarioObra> Comentario_Obra { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configura a Chave Primária Composta da tabela Like_Obra
            modelBuilder.Entity<LikeObra>()
                .HasKey(l => new { l.IdUsuario, l.IdObra });

            // Mapeia o relacionamento Usuário -> LikeObra
            modelBuilder.Entity<LikeObra>()
                .HasOne(l => l.Usuario)
                .WithMany(u => u.Likes) // Certifique-se que em Usuario.cs exista: public List<LikeObra> Likes { get; set; }
                .HasForeignKey(l => l.IdUsuario);

            // Mapeia o relacionamento Obra -> LikeObra
            // AQUI ESTAVA O ERRO: Mudamos de .Likes para .LikeObras
            modelBuilder.Entity<LikeObra>()
                .HasOne(l => l.Obra)
                .WithMany(o => o.LikeObras) 
                .HasForeignKey(l => l.IdObra);
        }
    }
}