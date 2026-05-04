using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CentroTerapeutico.Models
{
    [Table("boxes")]
    public class Box
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("nombre")]
        public string Nombre { get; set; } = string.Empty;

        [Column("descripcion")]
        public string? Descripcion { get; set; }

        [Column("tipo")]
        public string Tipo { get; set; } = "presencial";

        [Column("activo")]
        public bool Activo { get; set; } = true;

        public ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();

        public override string ToString() => Descripcion ?? Nombre;
    }
}
