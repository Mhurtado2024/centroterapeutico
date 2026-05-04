using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CentroTerapeutico.Models
{
    [Table("estados_bono")]
    public class EstadoBono
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("codigo")]
        public string Codigo { get; set; } = "";

        [Column("nombre")]
        public string Nombre { get; set; } = "";

        [Column("orden")]
        public int Orden { get; set; } = 0;

        [Column("activo")]
        public bool Activo { get; set; } = true;

        public override string ToString() => Nombre;
    }
}
