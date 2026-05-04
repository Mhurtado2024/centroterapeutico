using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CentroTerapeutico.Models
{
    [Table("especialidades")]
    public class Especialidad
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("nombre")]
        public string Nombre { get; set; } = string.Empty;

        [Column("descripcion")]
        public string? Descripcion { get; set; }

        [Column("categoria_id")]
        public int? CategoriaId { get; set; }

        [Column("activo")]
        public bool Activo { get; set; } = true;

        public CategoriaProfesional? Categoria { get; set; }
        public ICollection<Profesional> Profesionales { get; set; } = new List<Profesional>();

        public override string ToString() => Nombre;
    }
}
