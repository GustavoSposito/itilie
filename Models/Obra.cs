using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Museu_ITILIE.Models
{
    [Table("Obra")]
    public class Obra
    {
        [Key]
        [Column("Id_Obra")]
        public int Id { get; set; }

        [Column("Titulo")]
        public string Title { get; set; } = string.Empty;

        [Column("Autor")]
        public string Author { get; set; } = string.Empty;

        [Column("Imagem")]
        public string Image { get; set; } = string.Empty;

        [Column("Categoria")]
        public string Category { get; set; } = string.Empty;

        [Column("Status")]
        public string Status { get; set; } = string.Empty;

        [Column("Unidade")] // Isso continua apontando para a coluna "Unidade" que já existe no seu banco
        public string SedeRegional { get; set; } = string.Empty; // O nome no código agora fica claro

        [Column("Descricao")]
        public string Description { get; set; } = string.Empty;

        [Column("Ano")]
        public string Year { get; set; } = string.Empty;

        [Column("Artista")]
        public string Artist { get; set; } = string.Empty;
        
        public int Likes { get; set; }

        // Mantemos a relação do banco de dados inicializada
        public List<LikeObra> LikeObras { get; set; } = new List<LikeObra>();

        [NotMapped]
        public bool LikedByUser { get; set; }

        // Inicializada para garantir que o .Any() no HTML não quebre
        [NotMapped] 
        public List<ComentarioObra> Comments { get; set; } = new List<ComentarioObra>();

        // Propriedades Adicionais (Mantidas como NotMapped)
        [NotMapped]
        public string Methodology { get; set; } = string.Empty;

        [NotMapped]
        public IEnumerable<string> Technologies { get; set; } = new List<string>();

        [NotMapped]
        public string Advisor { get; set; } = string.Empty;

       [Column("Curso_Academico")] // Nome da coluna no seu DB
        public string AcademicCourse { get; set; } = string.Empty;
    } 
}