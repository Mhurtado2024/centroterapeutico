using CentroTerapeutico.Data;
using CentroTerapeutico.Models;
using Microsoft.EntityFrameworkCore;

namespace CentroTerapeutico
{
    public class FormHistorialPaciente : Form
    {
        private static readonly Color C_DARK  = Color.FromArgb(27,  58,  75);
        private static readonly Color C_MED   = Color.FromArgb(45,  90,  110);
        private static readonly Color C_CYAN  = Color.FromArgb(58,  150, 170);
        private static readonly Color C_LIGHT = Color.FromArgb(220, 242, 247);

        private readonly int _pacienteId;

        public FormHistorialPaciente(int pacienteId)
        {
            _pacienteId = pacienteId;
            BuildUI();
        }

        private void BuildUI()
        {
            Text            = "Historial del Paciente";
            FormBorderStyle = FormBorderStyle.Sizable;
            StartPosition   = FormStartPosition.CenterParent;
            MinimumSize     = new Size(820, 520);
            Size            = new Size(960, 640);
            BackColor       = Color.White;
            Font            = new Font("Segoe UI", 9f);

            using var ctx = new CentroContext();

            var pac = ctx.Pacientes.Find(_pacienteId);
            if (pac == null) { Close(); return; }

            var reservas = ctx.Reservas
                .Include(r => r.Profesional)
                .Include(r => r.Especialidad)
                .Include(r => r.Box)
                .Where(r => r.PacienteId == _pacienteId)
                .OrderByDescending(r => r.FechaAtencion)
                .ThenByDescending(r => r.Hora)
                .ToList();

            // ── Header ─────────────────────────────────────
            var header = new Panel { Dock = DockStyle.Top, Height = 54, BackColor = C_DARK };
            var lblTitulo = new Label
            {
                Text      = $"Historial  —  {pac.NombreCompleto}",
                Dock      = DockStyle.Fill,
                ForeColor = Color.White,
                Font      = new Font("Segoe UI", 12f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };
            header.Controls.Add(lblTitulo);
            Controls.Add(header);

            // ── Info + stats ────────────────────────────────
            var panelInfo = new Panel { Dock = DockStyle.Top, Height = 66, BackColor = C_LIGHT, Padding = new Padding(12, 8, 12, 8) };

            var lblRut    = InfoLabel($"RUT: {pac.Rut ?? "—"}",         10,  16);
            var lblTel    = InfoLabel($"Teléfono: {pac.Telefono ?? "—"}", 160, 16);
            var lblPrev   = InfoLabel($"Previsión: {pac.Prevision ?? "—"}", 340, 16);

            string ultimaVisita = reservas.Count > 0
                ? reservas.Max(r => r.FechaAtencion).ToString("dd/MM/yyyy")
                : "—";
            string proFrecuente = reservas
                .Where(r => r.Profesional != null)
                .GroupBy(r => r.Profesional!.NombreCompleto)
                .OrderByDescending(g => g.Count())
                .FirstOrDefault()?.Key ?? "—";
            int total = reservas.Count;

            var lblTotal   = InfoLabel($"Total reservas: {total}",            560, 16);
            var lblUltima  = InfoLabel($"Última visita: {ultimaVisita}",       10,  40);
            var lblFrecuente = InfoLabel($"Prof. frecuente: {proFrecuente}",  160, 40);

            panelInfo.Controls.AddRange([lblRut, lblTel, lblPrev, lblTotal, lblUltima, lblFrecuente]);
            Controls.Add(panelInfo);

            // ── Botón editar ficha ──────────────────────────
            var panelBottom = new Panel { Dock = DockStyle.Bottom, Height = 48, BackColor = C_LIGHT };
            var btnEditar = new Button
            {
                Text      = "👤  Editar Ficha",
                Left      = 12, Top = 8, Width = 140, Height = 32,
                BackColor = C_MED, ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9f, FontStyle.Bold)
            };
            btnEditar.FlatAppearance.BorderSize = 0;
            btnEditar.Click += (_, _) =>
            {
                using var ctx2 = new CentroContext();
                var p = ctx2.Pacientes.Find(_pacienteId);
                if (p == null) return;
                using var frm = new FormPaciente(p);
                frm.ShowDialog(this);
            };
            panelBottom.Controls.Add(btnEditar);

            var btnCerrar = new Button
            {
                Text      = "Cerrar",
                Left      = 162, Top = 8, Width = 90, Height = 32,
                BackColor = Color.FromArgb(200, 200, 200),
                FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9f)
            };
            btnCerrar.FlatAppearance.BorderSize = 0;
            btnCerrar.Click += (_, _) => Close();
            panelBottom.Controls.Add(btnCerrar);
            Controls.Add(panelBottom);

            // ── Grilla ─────────────────────────────────────
            var dgv = new DataGridView
            {
                Dock                  = DockStyle.Fill,
                ReadOnly              = true,
                AllowUserToAddRows    = false,
                AllowUserToDeleteRows = false,
                SelectionMode         = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect           = false,
                BorderStyle           = BorderStyle.None,
                BackgroundColor       = Color.White,
                GridColor             = Color.FromArgb(220, 235, 240),
                RowHeadersVisible     = false,
                AutoSizeRowsMode      = DataGridViewAutoSizeRowsMode.None,
                RowTemplate           = { Height = 26 },
                Font                  = new Font("Segoe UI", 9f),
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight   = 32
            };
            dgv.ColumnHeadersDefaultCellStyle.Font      = new Font("Segoe UI", 9f, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.BackColor = C_DARK;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgv.EnableHeadersVisualStyles = false;

            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "Fecha",        HeaderText = "Fecha",        Width = 90  });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "Hora",         HeaderText = "Hora",         Width = 60  });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "Profesional",  HeaderText = "Profesional",  Width = 170, AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "Especialidad", HeaderText = "Especialidad", Width = 140 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "Box",          HeaderText = "Box",          Width = 60  });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "Duracion",     HeaderText = "Duración",     Width = 80  });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "Bono",         HeaderText = "Bono",         Width = 80  });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "Abono",        HeaderText = "Abono $",      Width = 80  });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "PagoPaciente", HeaderText = "Pago pac. $",  Width = 90  });

            foreach (var r in reservas)
            {
                var dur = r.Duracion >= 60
                    ? $"{r.Duracion / 60}h{(r.Duracion % 60 > 0 ? $" {r.Duracion % 60}m" : "")}"
                    : $"{r.Duracion}m";

                var row = dgv.Rows[dgv.Rows.Add()];
                row.Cells["Fecha"].Value        = r.FechaAtencion.ToString("dd/MM/yyyy");
                row.Cells["Hora"].Value         = r.Hora?.ToString("HH:mm") ?? "—";
                row.Cells["Profesional"].Value  = r.Profesional?.NombreCompleto ?? "—";
                row.Cells["Especialidad"].Value = r.Especialidad?.Nombre ?? "—";
                row.Cells["Box"].Value          = r.Box?.Nombre ?? "—";
                row.Cells["Duracion"].Value     = dur;
                row.Cells["Bono"].Value         = r.EstadoBono;
                row.Cells["Abono"].Value        = r.Abono.HasValue ? $"${r.Abono:N0}" : "—";
                row.Cells["PagoPaciente"].Value = r.PagoPaciente.HasValue ? $"${r.PagoPaciente:N0}" : "—";
            }

            dgv.CellFormatting += (_, e) =>
            {
                if (e.RowIndex < 0) return;
                var bono = dgv.Rows[e.RowIndex].Cells["Bono"].Value?.ToString() ?? "";
                dgv.Rows[e.RowIndex].DefaultCellStyle.BackColor = e.RowIndex % 2 == 0
                    ? Color.White : Color.FromArgb(245, 250, 252);
                if (dgv.Columns[e.ColumnIndex].Name == "Bono")
                {
                    e.CellStyle.ForeColor = bono switch
                    {
                        "pagado"    => Color.FromArgb(39, 120, 60),
                        "cancelado" => Color.FromArgb(150, 150, 150),
                        _           => Color.FromArgb(180, 100, 0)
                    };
                    e.CellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
                }
            };

            if (reservas.Count == 0)
            {
                var ei = dgv.Rows.Add();
                dgv.Rows[ei].Cells["Fecha"].Value = "Sin reservas registradas";
                dgv.Rows[ei].DefaultCellStyle.ForeColor = Color.FromArgb(160, 160, 160);
                dgv.Rows[ei].DefaultCellStyle.Font      = new Font("Segoe UI", 9f, FontStyle.Italic);
            }

            Controls.Add(dgv);
        }

        private static Label InfoLabel(string text, int left, int top) => new Label
        {
            Text      = text,
            Left      = left, Top = top,
            AutoSize  = true,
            Font      = new Font("Segoe UI", 9f),
            ForeColor = Color.FromArgb(40, 70, 85)
        };
    }
}
