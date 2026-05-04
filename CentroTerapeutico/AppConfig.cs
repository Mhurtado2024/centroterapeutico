using CentroTerapeutico.Data;
using CentroTerapeutico.Models;

namespace CentroTerapeutico
{
    /// <summary>
    /// Caché de configuración y listas maestras cargadas al inicio desde la BD.
    /// Todas las formas acceden aquí en vez de hardcodear valores.
    /// </summary>
    public static class AppConfig
    {
        // ── Configuración de negocio ────────────────────────
        public static decimal TarifaArriendoHora  { get; private set; } = 5000m;
        public static decimal TarifaMediaHora     { get; private set; } = 2500m;
        public static decimal TarifaPack         { get; private set; } = 45000m;
        public static int     SesionesPack       { get; private set; } = 10;

        // ── Configuración de horario ────────────────────────
        public static TimeOnly HorarioInicio        { get; private set; } = new TimeOnly(9, 0);
        public static int      IntervaloMinutos      { get; private set; } = 30;
        public static int      SlotsCantidad         { get; private set; } = 23;

        // ── Listas maestras ────────────────────────────────
        public static List<EstadoReserva>   EstadosReserva { get; private set; } = new();
        public static List<EstadoBono>      EstadosBono    { get; private set; } = new();
        public static List<EstadoPagoBox>      EstadosPagoBox      { get; private set; } = new();
        public static List<EstadoConfirmacion> EstadosConfirmacion { get; private set; } = new();
        public static List<EstadoCobro>     EstadosCobro   { get; private set; } = new();
        public static List<MetodoPago>      MetodosPago    { get; private set; } = new();
        public static List<DuracionAtencion> Duraciones    { get; private set; } = new();

        // ── Helpers ────────────────────────────────────────
        public static List<TimeOnly> GenerarSlots() =>
            Enumerable.Range(0, SlotsCantidad)
                .Select(i => HorarioInicio.AddMinutes(i * IntervaloMinutos))
                .ToList();

        public static string FormatDuracion(int minutos)
        {
            var dur = Duraciones.FirstOrDefault(d => d.Minutos == minutos);
            return dur?.Nombre ?? $"{minutos} min";
        }

        public static decimal CalcularArriendoBox(int duracionMinutos) =>
            Math.Floor(duracionMinutos / 30m) * TarifaMediaHora;

        // ── Carga desde BD ─────────────────────────────────
        public static void Cargar(CentroContext ctx)
        {
            // Configuración clave/valor
            var cfg = ctx.Configuracion.ToDictionary(c => c.Clave, c => c.Valor);

            if (cfg.TryGetValue("tarifa_arriendo_hora", out var tarifa) &&
                decimal.TryParse(tarifa, out var t)) TarifaArriendoHora = t;

            if (cfg.TryGetValue("tarifa_media_hora", out var tmh) &&
                decimal.TryParse(tmh, out var tm)) TarifaMediaHora = tm;

            if (cfg.TryGetValue("horario_inicio", out var inicio) &&
                TimeOnly.TryParse(inicio, out var h)) HorarioInicio = h;

            if (cfg.TryGetValue("horario_intervalo_minutos", out var intervalo) &&
                int.TryParse(intervalo, out var iv)) IntervaloMinutos = iv;

            if (cfg.TryGetValue("horario_slots_cantidad", out var slots) &&
                int.TryParse(slots, out var sc)) SlotsCantidad = sc;

            if (cfg.TryGetValue("pack_monto", out var pm) &&
                decimal.TryParse(pm, out var pmt)) TarifaPack = pmt;

            if (cfg.TryGetValue("pack_sesiones", out var ps) &&
                int.TryParse(ps, out var psi)) SesionesPack = psi;

            // Listas maestras
            EstadosReserva = ctx.EstadosReserva
                .Where(e => e.Activo).OrderBy(e => e.Orden).ToList();

            EstadosBono = ctx.EstadosBono
                .Where(e => e.Activo).OrderBy(e => e.Orden).ToList();

            EstadosPagoBox = ctx.EstadosPagoBox
                .Where(e => e.Activo).OrderBy(e => e.Orden).ToList();

            EstadosConfirmacion = ctx.EstadosConfirmacion
                .Where(e => e.Activo).OrderBy(e => e.Orden).ToList();

            EstadosCobro = ctx.EstadosCobro
                .Where(e => e.Activo).OrderBy(e => e.Orden).ToList();

            MetodosPago = ctx.MetodosPago
                .Where(m => m.Activo).OrderBy(m => m.Orden).ToList();

            Duraciones = ctx.DuracionesAtencion
                .Where(d => d.Activo).OrderBy(d => d.Orden).ToList();
        }
    }
}
