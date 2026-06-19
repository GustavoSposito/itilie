using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Museu_ITILIE.Models
{
    [Table("Comentario_Obra")]
    public class ComentarioObra
    {
        [Key]
        [Column("Id_Comentario")]
        public int IdComentario { get; set; }

        [Column("Id_Usuario")]
        public int IdUsuario { get; set; }

        [ForeignKey("IdUsuario")]
        public Usuario Usuario { get; set; } = null!;

        [Column("Id_Obra")]
        public int IdObra { get; set; }

        [ForeignKey("IdObra")]
        public Obra Obra { get; set; } = null!;

        [Required]
        public string Texto { get; set; } = string.Empty;

        [Column("DataComentario")]
        public DateTime DataComentario { get; set; } = DateTime.Now;

        // ==========================================================
        // PROPRIEDADES DA TELA (Apelidos para o Details.cshtml funcionar)
        // ==========================================================

        [NotMapped]
        public string Text => Texto;

        [NotMapped]
        public DateTime Date => DataComentario;

        [NotMapped]
        public string Author { get; set; } = "Membro da Comunidade";

        [NotMapped]
        public string Role { get; set; } = "Mackenzista";
    }
}