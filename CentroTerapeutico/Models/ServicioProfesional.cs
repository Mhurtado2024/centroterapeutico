using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CentroTerapeutico.Models
{
    [Table("servicios_profesional")]
    public class ServicioProfesional
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("profesional_id")]
        public int ProfesionalId { get; set; }

        [Column("descripcion")]
        [Display(Name = "Descripción")]
        public string Descripcion { get; set; } = "";

        [Column("precio")]
        [Display(Name = "Precio ($)")]
        public int? Precio { get; set; }

        [Column("precio_primera")]
        [Display(Name = "Precio primera ($)")]
        public int? PrecioPrimera { get; set; }

        [Column("precio_posterior")]
        [Display(Name = "Precio posterior ($)")]
        public int? PrecioPosterior { get; set; }

        [Column("notas")]
        [Display(Name = "Notas")]
        public string? Notas { get; set; }

        [Column("activo")]
        public bool Activo { get; set; } = true;

        public Profesional? Profesional { get; set; }
    }
}
