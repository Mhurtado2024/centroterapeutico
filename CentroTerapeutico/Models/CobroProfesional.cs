using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CentroTerapeutico.Models
{
    [Table("cobros_profesional")]
    public class CobroProfesional
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("profesional_id")]
        public int ProfesionalId { get; set; }

        [Column("reserva_id")]
        public int? ReservaId { get; set; }

        [Column("pack_id")]
        public int? PackId { get; set; }

        [Column("fecha")]
        [Display(Name = "Fecha")]
        public DateOnly Fecha { get; set; }

        [Column("duracion_minutos")]
        [Display(Name = "Duración (min)")]
        public int DuracionMinutos { get; set; }

        [Column("monto", TypeName = "decimal(10,2)")]
        [Display(Name = "Monto ($)")]
        public decimal Monto { get; set; }

        [Column("estado")]
        [Display(Name = "Estado")]
        public string Estado { get; set; } = "pendiente";   // pendiente | pagado | cancelado

        [Column("fecha_pago")]
        [Display(Name = "Fecha Pago")]
        public DateOnly? FechaPago { get; set; }

        [Column("forma_pago")]
        [Display(Name = "Forma Pago")]
        public string? FormaPago { get; set; }   // efectivo | transferencia

        [Column("notas")]
        [Display(Name = "Notas")]
        public string? Notas { get; set; }

        [Column("tipo")]
        public string Tipo { get; set; } = "sesion"; // sesion | pack_compra | pack_devolucion

        [Column("created_at")]
        public DateTime CreadoEn { get; set; } = DateTime.Now;

        // ── Navegación ─────────────────────────────────────
        public Profesional? Profesional { get; set; }
        public Reserva?     Reserva     { get; set; }
        public PackBox?     Pack        { get; set; }

        // ── Helpers ────────────────────────────────────────
        /// <summary>Calcula monto según duración y tarifa configurada en BD.</summary>
        public static decimal CalcularMonto(int duracionMinutos) =>
            AppConfig.CalcularArriendoBox(duracionMinutos);
    }
}
