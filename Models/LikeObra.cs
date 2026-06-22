using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Museu_ITILIE.Models
{
    [Table("Like_Obra")]
    public class LikeObra
    {
        [Key]
        [Column("Id_Like")]
        public int IdLike { get; set; }

        [Column("Id_Obra")]
        public int IdObra { get; set; }

        [ForeignKey("IdObra")]
        public Obra? Obra { get; set; }

        [Column("Id_Usuario")]
        public int? IdUsuario { get; set; }

        [ForeignKey("IdUsuario")]
        public Usuario? Usuario { get; set; }

        [Column("Id_Artista")]
        public int? IdArtista { get; set; }

        [ForeignKey("IdArtista")]
        public Artista? Artista { get; set; }

        [Column("DataLike")]
        public DateTime DataLike { get; set; } = DateTime.Now;
        [Key] // Define que é a chave primária
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)] // Diz ao EF para deixar o banco gerar o ID
        public int Id { get; set; } 

       
    }
}