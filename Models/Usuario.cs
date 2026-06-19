using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Museu_ITILIE.Models
{
    [Table("Usuario")]
    public class Usuario
    {
        [Key]
        [Column("Id_Usuario")]
        public int IdUsuario { get; set; }

        [Required]
        [StringLength(150)]
        public string Nome { get; set; } = string.Empty;

        [Required]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        public string Senha { get; set; } = string.Empty;

        [Column("DataCadastro")]
        public DateTime DataCadastro { get; set; } = DateTime.Now;

        public ICollection<LikeObra> Likes { get; set; } = new List<LikeObra>();
    }
}