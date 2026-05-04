using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CentroTerapeutico.Models
{
    [Table("reservas")]
    public class Reserva
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("panorama_id")]
        public int? PanoramaId { get; set; }

        [Column("box_id")]
        public int? BoxId { get; set; }

        [Column("fecha_atencion")]
        public DateOnly FechaAtencion { get; set; }

        [Column("hora")]
        [Display(Name = "Hora")]
        public TimeOnly? Hora { get; set; }

        [Column("fecha_reserva")]
        public DateOnly? FechaReserva { get; set; }

        [Column("paciente_nombre")]
        [Display(Name = "Paciente")]
        public string? PacienteNombre { get; set; }

        [Column("paciente_telefono")]
        [Display(Name = "Teléfono")]
        public string? PacienteTelefono { get; set; }

        [Column("tipo_atencion")]
        [Display(Name = "Tipo atención")]
        public string? TipoAtencion { get; set; }

        [Column("confirmacion_paciente")]
        [Display(Name = "Confirmación")]
        public string? ConfirmacionPaciente { get; set; }

        [Column("abono")]
        [Display(Name = "Abono $")]
        public decimal? Abono { get; set; }

        [Column("pago_paciente")]
        [Display(Name = "Pago pac.")]
        public decimal? PagoPaciente { get; set; }

        [Column("paciente_id")]
        public int? PacienteId { get; set; }

        [Column("especialidad_id")]
        public int? EspecialidadId { get; set; }

        [Column("profesional_id")]
        public int? ProfesionalId { get; set; }

        [Column("acomodos")]
        public string? Acomodos { get; set; }

        [Column("confirmacion_profesional")]
        [Display(Name = "Conf. prof.")]
        public string? ConfirmacionProfesional { get; set; }

        [Column("pago_profesional")]
        [Display(Name = "Pago prof.")]
        public decimal? PagoProfesional { get; set; }

        [Column("duracion")]
        [Display(Name = "Duración")]
        public int Duracion { get; set; } = 60;

        [Column("estado_bono")]
        [Display(Name = "Bono")]
        public string EstadoBono { get; set; } = "pendiente";

        [Column("estado_pago_profesional")]
        [Display(Name = "Pago profesional")]
        public string EstadoPagoProfesional { get; set; } = "pendiente";

        public CobroProfesional? Cobro    { get; set; }
        public PanoramaSemanal?  Panorama { get; set; }
        [Display(Name = "Box")]
        public Box? Box { get; set; }
        [Display(Name = "Profesional")]
        public Profesional? Profesional { get; set; }
        public Paciente? Paciente { get; set; }
        public Especialidad? Especialidad { get; set; }
    }
}
