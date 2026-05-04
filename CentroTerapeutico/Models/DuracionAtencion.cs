using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CentroTerapeutico.Models
{
    [Table("duraciones_atencion")]
    public class DuracionAtencion
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("minutos")]
        public int Minutos { get; set; }

        [Column("nombre")]
        public string Nombre { get; set; } = string.Empty;

        [Column("orden")]
        public int Orden { get; set; } = 0;

        [Column("activo")]
        public bool Activo { get; set; } = true;

        public override string ToString() => Nombre;
    }
}
