using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CentroTerapeutico.Models
{
    [Table("estados_reserva")]
    public class EstadoReserva
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("codigo")]
        public string Codigo { get; set; } = string.Empty;

        [Column("nombre")]
        public string Nombre { get; set; } = string.Empty;

        [Column("orden")]
        public int Orden { get; set; } = 0;

        [Column("activo")]
        public bool Activo { get; set; } = true;

        /// <summary>Si false, no genera cobro al profesional (ej: cancelada).</summary>
        [Column("genera_cobro")]
        public bool GeneraCobro { get; set; } = true;

        public override string ToString() => Nombre;
    }
}
