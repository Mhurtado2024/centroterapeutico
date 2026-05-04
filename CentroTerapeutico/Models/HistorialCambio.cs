using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CentroTerapeutico.Models
{
    [Table("historial_cambios")]
    public class HistorialCambio
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("tabla")]
        public string Tabla { get; set; } = "";

        [Column("registro_id")]
        public int RegistroId { get; set; }

        [Column("accion")]
        public string Accion { get; set; } = ""; // INSERT | UPDATE | DELETE

        [Column("campo")]
        public string? Campo { get; set; }

        [Column("valor_anterior", TypeName = "text")]
        public string? ValorAnterior { get; set; }

        [Column("valor_nuevo", TypeName = "text")]
        public string? ValorNuevo { get; set; }

        [Column("fecha")]
        public DateTime Fecha { get; set; } = DateTime.Now;

        [Column("descripcion")]
        public string? Descripcion { get; set; }
    }
}
