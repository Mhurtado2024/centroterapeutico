using System.ComponentModel.DataAnnotations.Schema;

namespace CentroTerapeutico.Models
{
    public class VPackDisponible
    {
        [Column("pack_id")]
        public int PackId { get; set; }

        [Column("profesional_id")]
        public int ProfesionalId { get; set; }

        [Column("nombre_completo")]
        public string NombreCompleto { get; set; } = "";

        [Column("sesiones_total")]
        public decimal SesionesTotal { get; set; }

        [Column("sesiones_usadas")]
        public decimal SesionesUsadas { get; set; }

        [Column("sesiones_disponibles")]
        public decimal SesionesDisponibles { get; set; }

        [Column("fecha_compra")]
        public DateOnly FechaCompra { get; set; }
    }
}
