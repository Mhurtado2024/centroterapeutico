using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using CentroTerapeutico.Models;

namespace CentroTerapeutico.Data
{
    public class CentroContext : DbContext
    {
        public DbSet<CategoriaProfesional> CategoriasProfesionales { get; set; }
        public DbSet<Profesional> Profesionales { get; set; }
        public DbSet<Especialidad> Especialidades { get; set; }
        public DbSet<Box> Boxes { get; set; }
        public DbSet<PanoramaSemanal> PanoramasSemanales { get; set; }
        public DbSet<Reserva> Reservas { get; set; }
        public DbSet<Paciente>          Pacientes           { get; set; }
        public DbSet<CobroProfesional>  CobrosProfesional   { get; set; }
        public DbSet<EstadoCobro>       EstadosCobro        { get; set; }
        public DbSet<EstadoReserva>     EstadosReserva      { get; set; }
        public DbSet<MetodoPago>        MetodosPago         { get; set; }
        public DbSet<Configuracion>     Configuracion       { get; set; }
        public DbSet<DuracionAtencion>  DuracionesAtencion  { get; set; }
        public DbSet<PackBox>              PacksBox              { get; set; }
        public DbSet<ServicioProfesional>  ServiciosProfesional  { get; set; }
        public DbSet<EstadoBono>           EstadosBono           { get; set; }
        public DbSet<EstadoPagoBox>        EstadosPagoBox        { get; set; }
        public DbSet<EstadoConfirmacion>   EstadosConfirmacion   { get; set; }
        public DbSet<HistorialCambio>              Historial                   { get; set; }
        public DbSet<Feriado>                      Feriados                    { get; set; }

        // ── Vistas (keyless) ───────────────────────────────
        public DbSet<VPackDisponible>              PacksDisponibles            { get; set; }
        public DbSet<VProfesionalHoras>            ProfesionalHoras            { get; set; }
        public DbSet<VCobrosPendientesProfesional> CobrosPendientesProfesional { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var builder = new ConfigurationBuilder();

            // 1. Recurso embebido (compilado dentro del exe)
            var asm     = System.Reflection.Assembly.GetExecutingAssembly();
            var resName = asm.GetManifestResourceNames()
                            .FirstOrDefault(n => n.EndsWith("appsettings.json", StringComparison.OrdinalIgnoreCase));
            if (resName != null)
                builder.AddJsonStream(asm.GetManifestResourceStream(resName)!);

            // 2. Archivo junto al exe (override opcional, útil en dev)
            var exeDir = Path.GetDirectoryName(
                System.Diagnostics.Process.GetCurrentProcess().MainModule?.FileName)
                ?? AppContext.BaseDirectory;
            builder.SetBasePath(exeDir).AddJsonFile("appsettings.json", optional: true);

            var connStr = builder.Build().GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("No se encontró la cadena de conexión.");
            optionsBuilder.UseMySql(connStr, new MySqlServerVersion(new Version(8, 0, 0)));
        }

        private static readonly HashSet<string> _tablasAuditar = new(StringComparer.OrdinalIgnoreCase)
        {
            "reservas", "cobros_profesional", "packs_box"
        };

        private static readonly Dictionary<string, HashSet<string>> _camposAuditar = new(StringComparer.OrdinalIgnoreCase)
        {
            ["reservas"]            = new(StringComparer.OrdinalIgnoreCase) { "fecha_atencion", "hora", "profesional_id", "estado_bono", "estado_pago_profesional" },
            ["cobros_profesional"]  = new(StringComparer.OrdinalIgnoreCase) { "estado", "monto", "pack_id", "fecha_pago" },
            ["packs_box"]           = new(StringComparer.OrdinalIgnoreCase) { "estado", "sesiones_usadas" },
        };

        public override int SaveChanges()
        {
            var entradas = ChangeTracker.Entries()
                .Where(e => e.State == EntityState.Added
                         || e.State == EntityState.Modified
                         || e.State == EntityState.Deleted)
                .ToList();

            var registros = new List<HistorialCambio>();
            var ahora = DateTime.Now;

            foreach (var entry in entradas)
            {
                var tabla = entry.Metadata.GetTableName() ?? "";
                if (!_tablasAuditar.Contains(tabla)) continue;

                var idProp = entry.Properties.FirstOrDefault(p => p.Metadata.IsPrimaryKey());
                int regId  = idProp != null && idProp.CurrentValue is int id ? id : 0;

                if (entry.State == EntityState.Added)
                {
                    registros.Add(new HistorialCambio
                    {
                        Tabla = tabla, RegistroId = regId, Accion = "INSERT",
                        Fecha = ahora,
                        Descripcion = $"Nuevo registro en {tabla}"
                    });
                }
                else if (entry.State == EntityState.Deleted)
                {
                    registros.Add(new HistorialCambio
                    {
                        Tabla = tabla, RegistroId = regId, Accion = "DELETE",
                        Fecha = ahora,
                        Descripcion = $"Eliminado registro {regId} de {tabla}"
                    });
                }
                else // Modified
                {
                    var camposFiltro = _camposAuditar.TryGetValue(tabla, out var cf) ? cf : null;
                    foreach (var prop in entry.Properties.Where(p => p.IsModified))
                    {
                        var col = prop.Metadata.GetColumnName();
                        if (camposFiltro != null && !camposFiltro.Contains(col)) continue;

                        registros.Add(new HistorialCambio
                        {
                            Tabla         = tabla,
                            RegistroId    = regId,
                            Accion        = "UPDATE",
                            Campo         = col,
                            ValorAnterior = prop.OriginalValue?.ToString(),
                            ValorNuevo    = prop.CurrentValue?.ToString(),
                            Fecha         = ahora
                        });
                    }
                }
            }

            var result = base.SaveChanges();

            // Fijar IDs reales de registros recién insertados y guardar historial
            if (registros.Count > 0)
            {
                foreach (var h in registros.Where(r => r.Accion == "INSERT" && r.RegistroId == 0))
                {
                    var entry = entradas.FirstOrDefault(e =>
                        (e.Metadata.GetTableName() ?? "") == h.Tabla &&
                        e.State == EntityState.Unchanged); // ya guardado
                    if (entry != null)
                    {
                        var idProp = entry.Properties.FirstOrDefault(p => p.Metadata.IsPrimaryKey());
                        if (idProp?.CurrentValue is int newId) h.RegistroId = newId;
                    }
                }

                Historial.AddRange(registros);
                base.SaveChanges();
            }

            return result;
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Reserva>()
                .Property(r => r.EstadoBono)
                .HasDefaultValue("pendiente");

            modelBuilder.Entity<VPackDisponible>()
                .HasNoKey().ToView("v_packs_disponibles");
            modelBuilder.Entity<VProfesionalHoras>()
                .HasNoKey().ToView("v_profesional_horas_periodo");
            modelBuilder.Entity<VCobrosPendientesProfesional>()
                .HasNoKey().ToView("v_cobros_pendientes_por_profesional");

            modelBuilder.Entity<Profesional>()
                .HasOne(p => p.Categoria)
                .WithMany(c => c.Profesionales)
                .HasForeignKey(p => p.CategoriaId);

            modelBuilder.Entity<Reserva>()
                .HasOne(r => r.Box)
                .WithMany(b => b.Reservas)
                .HasForeignKey(r => r.BoxId);

            modelBuilder.Entity<Reserva>()
                .HasOne(r => r.Profesional)
                .WithMany(p => p.Reservas)
                .HasForeignKey(r => r.ProfesionalId);

            modelBuilder.Entity<Reserva>()
                .HasOne(r => r.Paciente)
                .WithMany(p => p.Reservas)
                .HasForeignKey(r => r.PacienteId);

            modelBuilder.Entity<Reserva>()
                .HasOne(r => r.Panorama)
                .WithMany(p => p.Reservas)
                .HasForeignKey(r => r.PanoramaId);

            modelBuilder.Entity<Reserva>()
                .HasOne(r => r.Especialidad)
                .WithMany()
                .HasForeignKey(r => r.EspecialidadId);

            modelBuilder.Entity<CobroProfesional>()
                .HasOne(c => c.Profesional)
                .WithMany(p => p.Cobros)
                .HasForeignKey(c => c.ProfesionalId);

            modelBuilder.Entity<CobroProfesional>()
                .HasOne(c => c.Reserva)
                .WithOne(r => r.Cobro)
                .HasForeignKey<CobroProfesional>(c => c.ReservaId);

            modelBuilder.Entity<PackBox>()
                .HasOne(p => p.Profesional)
                .WithMany()
                .HasForeignKey(p => p.ProfesionalId);

            modelBuilder.Entity<ServicioProfesional>()
                .HasOne(s => s.Profesional)
                .WithMany()
                .HasForeignKey(s => s.ProfesionalId);

            modelBuilder.Entity<CobroProfesional>()
                .HasOne(c => c.Pack)
                .WithMany(p => p.Cobros)
                .HasForeignKey(c => c.PackId);

            modelBuilder.Entity<Profesional>()
                .HasMany(p => p.Especialidades)
                .WithMany(e => e.Profesionales)
                .UsingEntity<Dictionary<string, object>>(
                    "ProfesionalEspecialidad",
                    j => j.HasOne<Especialidad>().WithMany().HasForeignKey("especialidad_id"),
                    j => j.HasOne<Profesional>().WithMany().HasForeignKey("profesional_id"),
                    j => j.ToTable("profesional_especialidades")
                );
        }
    }
}
