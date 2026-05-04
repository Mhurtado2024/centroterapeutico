using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CentroTerapeutico.Models
{
    [Table("configuracion")]
    public class Configuracion
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("clave")]
        public string Clave { get; set; } = string.Empty;

        [Column("valor")]
        public string Valor { get; set; } = string.Empty;

        [Column("descripcion")]
        public string? Descripcion { get; set; }
    }
}
