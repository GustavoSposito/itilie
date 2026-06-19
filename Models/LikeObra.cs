using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Museu_ITILIE.Models
{
    [Table("Like_Obra")]
    public class LikeObra
    {
        [Column("Id_Usuario")]
        public int IdUsuario { get; set; }
        
        [ForeignKey("IdUsuario")]
        public Usuario Usuario { get; set; } = null!;

        [Column("Id_Obra")]
        public int IdObra { get; set; }
        
        [ForeignKey("IdObra")]
        public Obra Obra { get; set; } = null!;

        [Column("DataLike")]
        public DateTime DataLike { get; set; } = DateTime.Now;
    }
}