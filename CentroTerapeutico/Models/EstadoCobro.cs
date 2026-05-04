using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CentroTerapeutico.Models
{
    [Table("estados_cobro")]
    public class EstadoCobro
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        /// <summary>Código interno — es el valor que se guarda en cobros_profesional.estado</summary>
        [Column("codigo")]
        public string Codigo { get; set; } = string.Empty;

        /// <summary>Nombre legible que se muestra en la UI</summary>
        [Column("nombre")]
        public string Nombre { get; set; } = string.Empty;

        [Column("orden")]
        public int Orden { get; set; } = 0;

        [Column("activo")]
        public bool Activo { get; set; } = true;

        public override string ToString() => Nombre;
    }
}
