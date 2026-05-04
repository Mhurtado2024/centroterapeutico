using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CentroTerapeutico.Models
{
    [Table("panoramas_semanales")]
    public class PanoramaSemanal
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("numero_semana")]
        public int NumeroSemana { get; set; }

        [Column("mes")]
        public string Mes { get; set; } = string.Empty;

        [Column("anio")]
        public int Anio { get; set; }

        [Column("fecha_inicio")]
        public DateOnly? FechaInicio { get; set; }

        [Column("fecha_fin")]
        public DateOnly? FechaFin { get; set; }

        public ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();
    }
}
