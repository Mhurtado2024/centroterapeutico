using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CentroTerapeutico.Models
{
    [Table("packs_box")]
    public class PackBox
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("profesional_id")]
        public int ProfesionalId { get; set; }

        [Column("fecha_compra")]
        public DateOnly FechaCompra { get; set; } = DateOnly.FromDateTime(DateTime.Today);

        [Column("monto", TypeName = "decimal(10,2)")]
        public decimal Monto { get; set; } = 45000m;

        [Column("sesiones_total", TypeName = "decimal(5,1)")]
        public decimal SesionesTotal { get; set; } = 10m;

        [Column("sesiones_usadas", TypeName = "decimal(5,1)")]
        public decimal SesionesUsadas { get; set; } = 0m;

        [Column("estado")]
        public string Estado { get; set; } = "pendiente"; // pendiente | en uso | completado | cancelado

        [Column("fecha_pago")]
        public DateOnly? FechaPago { get; set; }

        [Column("forma_pago")]
        public string? FormaPago { get; set; }

        [Column("notas")]
        public string? Notas { get; set; }

        [Column("created_at")]
        public DateTime CreadoEn { get; set; } = DateTime.Now;

        // ── Navegación ──────────────────────────────────────
        public Profesional? Profesional { get; set; }
        public ICollection<CobroProfesional> Cobros { get; set; } = new List<CobroProfesional>();

        // ── Helpers ─────────────────────────────────────────
        public decimal SesionesRestantes => SesionesTotal - SesionesUsadas;
        public bool   TieneDisponible   => Estado == "en uso" && SesionesRestantes > 0m;

        // Recalcula el estado según sesiones usadas vs total
        public void RecalcularEstado()
        {
            if (Estado == "pendiente" || Estado == "cancelado") return;
            Estado = SesionesUsadas >= SesionesTotal ? "completado" : "en uso";
        }
    }
}
