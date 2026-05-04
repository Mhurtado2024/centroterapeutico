using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CentroTerapeutico.Models
{
    [Table("profesionales")]
    public class Profesional
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("categoria_id")]
        public int? CategoriaId { get; set; }

        [Column("nombre_completo")]
        public string NombreCompleto { get; set; } = string.Empty;

        [Column("rut")]
        public string? Rut { get; set; }

        [Column("telefono")]
        public string? Telefono { get; set; }

        [Column("correo")]
        public string? Correo { get; set; }

        [Column("profesion")]
        public string? Profesion { get; set; }

        [Column("activo")]
        public bool Activo { get; set; } = true;

        public CategoriaProfesional? Categoria { get; set; }
        public ICollection<Reserva>          Reservas      { get; set; } = new List<Reserva>();
        public ICollection<Especialidad>      Especialidades { get; set; } = new List<Especialidad>();
        public ICollection<CobroProfesional>  Cobros         { get; set; } = new List<CobroProfesional>();

        public override string ToString() => NombreCompleto;
    }
}
