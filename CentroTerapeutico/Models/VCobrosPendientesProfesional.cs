using System.ComponentModel.DataAnnotations.Schema;

namespace CentroTerapeutico.Models
{
    public class VCobrosPendientesProfesional
    {
        [Column("profesional_id")]
        public int ProfesionalId { get; set; }

        [Column("nombre_completo")]
        public string NombreCompleto { get; set; } = "";

        [Column("cantidad_pendientes")]
        public int CantidadPendientes { get; set; }

        [Column("total_pendiente")]
        public decimal TotalPendiente { get; set; }

        [Column("ultima_fecha")]
        public DateOnly? UltimaFecha { get; set; }
    }
}
