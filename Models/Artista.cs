using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Museu_ITILIE.Models
{
    [Table("Artista")]
    public class Artista
    {
        [Key]
        [Column("Id_Artista")]
        public int IdArtista { get; set; }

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

        // Inicializamos a coleção para evitar erros de referência nula
        public ICollection<Obra> Obras { get; set; } = new List<Obra>();
    }
}