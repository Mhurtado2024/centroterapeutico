using System.ComponentModel.DataAnnotations.Schema;

namespace CentroTerapeutico.Models
{
    public class VProfesionalHoras
    {
        [Column("profesional_id")]
        public int ProfesionalId { get; set; }

        [Column("nombre_completo")]
        public string NombreCompleto { get; set; } = "";

        [Column("total_reservas")]
        public int TotalReservas { get; set; }

        [Column("total_horas")]
        public decimal TotalHoras { get; set; }

        [Column("total_pagado")]
        public decimal TotalPagado { get; set; }

        [Column("total_pendiente")]
        public decimal TotalPendiente { get; set; }
    }
}
