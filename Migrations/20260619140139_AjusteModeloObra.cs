using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Museu_ITILIE.Migrations
{
    /// <inheritdoc />
    public partial class AjusteModeloObra : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Curso_Academico",
                table: "Obra",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Curso_Academico",
                table: "Obra");
        }
    }
}
