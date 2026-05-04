using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CentroTerapeutico.Models
{
    [Table("pacientes")]
    public class Paciente
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("nombre_completo")]
        public string NombreCompleto { get; set; } = string.Empty;

        [Column("fecha_nacimiento")]
        public DateOnly? FechaNacimiento { get; set; }

        [Column("edad")]
        public string? Edad { get; set; }

        [Column("rut")]
        public string? Rut { get; set; }

        [Column("direccion")]
        public string? Direccion { get; set; }

        [Column("prevision")]
        public string? Prevision { get; set; }

        [Column("telefono")]
        public string? Telefono { get; set; }

        [Column("correo")]
        public string? Correo { get; set; }

        [Column("tutor")]
        public string? Tutor { get; set; }

        [Column("motivo_consulta")]
        public string? MotivoConsulta { get; set; }

        [Column("activo")]
        public bool Activo { get; set; } = true;

        public ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();

        public override string ToString() => NombreCompleto;
    }
}
