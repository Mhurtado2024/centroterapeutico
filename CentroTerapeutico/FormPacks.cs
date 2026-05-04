using CentroTerapeutico.Data;
using CentroTerapeutico.Models;
using Microsoft.EntityFrameworkCore;

namespace CentroTerapeutico
{
    public class FormPacks : Form
    {
        private ComboBox          cmbProfesional = null!;
        private DataGridView      dgv            = null!;
        private Label             lblResumen     = null!;
        private Button            btnNuevo       = null!;
        private Button            btnEditar      = null!;
        private Button            btnVerSesiones = null!;
        private Button            btnEliminar    = null!;
        private Button            btnAnular      = null!;

        private List<Profesional> _profesionales = new();

        // ── Colores ────────────────────────────────────────
        private static readonly Color CDark   = Color.FromArgb(27,  58,  75);
        private static readonly Color CMed    = Color.FromArgb(45,  90,  110);
        private static readonly Color CLight  = Color.FromArgb(220, 242, 247);
        private static readonly Color CPurple = Color.FromArgb(114, 96,  168);

        public FormPacks()
        {
            using var ctx  = new CentroContext();
            _profesionales = ctx.Profesionales.Where(p => p.Activo).OrderBy(p => p.NombreCompleto).ToList();
            BuildUI();
            CargarGrid();
        }

        private void BuildUI()
        {
            Text            = "Packs de Box";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition   = FormStartPosition.CenterParent;
            MaximizeBox     = false;
            MinimizeBox     = false;
            BackColor       = Color.FromArgb(245, 248, 250);
            Font            = new Font("Segoe UI", 9f);
            ClientSize      = new Size(1090, 520);

            // ── Header ──────────────────────────────────────
            var header = new Panel { Dock = DockStyle.Top, Height = 48, BackColor = CDark };
            header.Controls.Add(new Label
            {
                Text = "📦  Packs de Box", Dock = DockStyle.Fill,
                ForeColor = Color.White, Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            });

            // ── Filtro top ───────────────────────────────────
            var panelFiltro = new Panel { Dock = DockStyle.Top, Height = 44, BackColor = CMed, Padding = new Padding(10, 0, 10, 0) };

            panelFiltro.Controls.Add(new Label
            {
                Text = "Profesional:", Left = 10, Top = 13, Width = 90,
                ForeColor = Color.White, Font = new Font("Segoe UI", 9f)
            });

            cmbProfesional = new ComboBox
            {
                Left = 108, Top = 10, Width = 280, DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9f)
            };
            var todos = new List<object> { new { Id = (int?)null, NombreCompleto = "(Todos)" } };
            todos.AddRange(_profesionales.Select(p => new { Id = (int?)p.Id, p.NombreCompleto }).ToList<object>());
            cmbProfesional.DataSource    = todos;
            cmbProfesional.DisplayMember = "NombreCompleto";
            cmbProfesional.ValueMember   = "Id";
            cmbProfesional.SelectedIndexChanged += (_, _) => CargarGrid();
            panelFiltro.Controls.Add(cmbProfesional);

            // ── DataGridView ─────────────────────────────────
            dgv = new DataGridView
            {
                Dock                  = DockStyle.Fill,
                ReadOnly              = true,
                AllowUserToAddRows    = false,
                AllowUserToDeleteRows = false,
                SelectionMode         = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect           = false,
                AutoSizeColumnsMode   = DataGridViewAutoSizeColumnsMode.None,
                ScrollBars            = ScrollBars.Both,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight   = 32,
                RowTemplate           = { Height = 28 },
                BackgroundColor       = Color.White,
                GridColor             = Color.FromArgb(210, 225, 232),
                BorderStyle           = BorderStyle.None,
                Font                  = new Font("Segoe UI", 9f),
                RowHeadersVisible     = false,
                CellBorderStyle       = DataGridViewCellBorderStyle.SingleHorizontal
            };
            dgv.ColumnHeadersDefaultCellStyle.BackColor  = CLight;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor  = CDark;
            dgv.ColumnHeadersDefaultCellStyle.Font       = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            dgv.DefaultCellStyle.SelectionBackColor      = Color.FromArgb(147, 210, 220);
            dgv.DefaultCellStyle.SelectionForeColor      = CDark;
            dgv.SelectionChanged += (_, _) => ActualizarBotones();

            AgregarColumnas();

            // ── Panel inferior ───────────────────────────────
            var panelInf = new Panel { Dock = DockStyle.Bottom, Height = 64, BackColor = CLight };

            lblResumen = new Label
            {
                Left = 10, Top = 8, Width = 420, Height = 48,
                Font = new Font("Segoe UI", 8.5f), ForeColor = CDark,
                TextAlign = ContentAlignment.MiddleLeft
            };
            panelInf.Controls.Add(lblResumen);

            btnNuevo = new Button
            {
                Text = "➕  Nuevo Pack", Left = 440, Top = 14, Width = 140, Height = 34,
                BackColor = CPurple, ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9f, FontStyle.Bold)
            };
            btnNuevo.FlatAppearance.BorderSize = 0;
            btnNuevo.Click += BtnNuevo_Click;
            panelInf.Controls.Add(btnNuevo);

            btnEditar = new Button
            {
                Text = "✏  Editar", Left = 590, Top = 14, Width = 110, Height = 34,
                BackColor = CMed, ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9f), Enabled = false
            };
            btnEditar.FlatAppearance.BorderSize = 0;
            btnEditar.Click += BtnEditar_Click;
            panelInf.Controls.Add(btnEditar);

            btnEliminar = new Button
            {
                Text = "🗑  Eliminar", Left = 710, Top = 14, Width = 110, Height = 34,
                BackColor = Color.FromArgb(183, 28, 28), ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9f), Enabled = false
            };
            btnEliminar.FlatAppearance.BorderSize = 0;
            btnEliminar.Click += BtnEliminar_Click;
            panelInf.Controls.Add(btnEliminar);

            btnAnular = new Button
            {
                Text = "↩  Anular Pack", Left = 830, Top = 14, Width = 120, Height = 34,
                BackColor = Color.FromArgb(230, 100, 20), ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9f), Enabled = false
            };
            btnAnular.FlatAppearance.BorderSize = 0;
            btnAnular.Click += BtnAnular_Click;
            panelInf.Controls.Add(btnAnular);

            btnVerSesiones = new Button
            {
                Text = "📋  Ver sesiones", Left = 960, Top = 14, Width = 130, Height = 34,
                BackColor = Color.FromArgb(27, 58, 75), ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9f), Enabled = false
            };
            btnVerSesiones.FlatAppearance.BorderSize = 0;
            btnVerSesiones.Click += (_, _) => {
                var pack = PackSeleccionado();
                if (pack == null) return;
                using var dlg = new FormSesionesPack(pack);
                dlg.ShowDialog(this);
            };
            panelInf.Controls.Add(btnVerSesiones);


            // Orden de controles (Fill primero)
            Controls.Add(dgv);
            Controls.Add(panelInf);
            Controls.Add(panelFiltro);
            Controls.Add(header);
        }

        private void AgregarColumnas()
        {
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colId",       HeaderText = "#",              Width = 36  });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colProf",     HeaderText = "Profesional",    Width = 165 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colCompra",   HeaderText = "F. Ingreso",      Width = 90  });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colMonto",    HeaderText = "Monto",          Width = 82  });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colSesiones", HeaderText = "Ses. usadas",    Width = 90  });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colRestantes",HeaderText = "Ses. restantes", Width = 100 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colEstado",   HeaderText = "Estado Pack",    Width = 95  });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colPago",     HeaderText = "F. Pago",        Width = 90  });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colFormaPago",HeaderText = "Forma Pago",     Width = 92  });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colNotas",    HeaderText = "Notas",          Width = 200, AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });

            foreach (DataGridViewColumn c in dgv.Columns)
                c.DefaultCellStyle.Padding = new Padding(4, 0, 4, 0);
        }

        private void CargarGrid()
        {
            using var ctx = new CentroContext();

            var profId = cmbProfesional.SelectedValue as int?;

            var packs = ctx.PacksBox
                .Include(p => p.Profesional)
                .Where(p => profId == null || p.ProfesionalId == profId)
                .OrderByDescending(p => p.FechaCompra)
                .ThenByDescending(p => p.Id)
                .ToList();


            dgv.Rows.Clear();

            foreach (var p in packs)
            {
                int row = dgv.Rows.Add(
                    p.Id,
                    p.Profesional?.NombreCompleto ?? "",
                    p.FechaCompra.ToString("dd/MM/yyyy"),
                    $"${p.Monto:N0}",
                    $"{p.SesionesUsadas:0.##} / {p.SesionesTotal:0.##}",
                    $"{p.SesionesRestantes:0.##}",
                    p.Estado,
                    p.FechaPago?.ToString("dd/MM/yyyy") ?? "",
                    p.FormaPago ?? "",
                    p.Notas ?? ""
                );
                dgv.Rows[row].Tag = p;
                ColorearFila(dgv.Rows[row], p);
            }

            ActualizarResumen(packs);
            ActualizarBotones();
        }

        private static void ColorearFila(DataGridViewRow fila, PackBox p)
        {
            var (back, fore) = p.Estado switch
            {
                "en uso"    => (Color.FromArgb(232, 255, 240), Color.FromArgb(27, 94, 32)),
                "completado"=> (Color.FromArgb(232, 240, 255), Color.FromArgb(26, 35, 126)),
                "cancelado" => (Color.FromArgb(255, 235, 235), Color.FromArgb(183, 28, 28)),
                _           => (Color.FromArgb(255, 253, 231), Color.FromArgb(230, 81, 0))  // pendiente
            };
            fila.DefaultCellStyle.BackColor = back;
            fila.DefaultCellStyle.ForeColor = fore;
        }

        private void ActualizarResumen(List<PackBox> packs)
        {
            var activos = packs.Where(p => p.Estado == "en uso").ToList();
            if (activos.Count == 0)
            {
                lblResumen.Text      = "Sin packs en uso para el profesional seleccionado.";
                lblResumen.ForeColor = Color.FromArgb(130, 130, 130);
                return;
            }

            var total    = activos.Sum(p => p.SesionesRestantes);
            var detalles = string.Join("  |  ", activos.Select(p =>
                $"Pack #{p.Id}: {p.SesionesRestantes:0.##} ses. restantes"));
            lblResumen.Text      = $"Packs en uso: {activos.Count}  ·  Sesiones disponibles: {total:0.##}\n{detalles}";
            lblResumen.ForeColor = Color.FromArgb(27, 94, 32);
        }

        private void ActualizarBotones()
        {
            var pack = PackSeleccionado();
            btnEditar.Enabled      = pack != null;
            btnEliminar.Enabled    = pack != null;
            btnAnular.Enabled      = pack != null;
            btnVerSesiones.Enabled = pack != null;
        }

        private PackBox? PackSeleccionado()
        {
            if (dgv.SelectedRows.Count == 0) return null;
            return dgv.SelectedRows[0].Tag as PackBox;
        }

        // ── Nuevo Pack ──────────────────────────────────────
        private void BtnNuevo_Click(object? sender, EventArgs e)
        {
            using var dlg = new FormNuevoPack(_profesionales, cmbProfesional.SelectedValue as int?);
            if (dlg.ShowDialog(this) == DialogResult.OK)
                CargarGrid();
        }

        // ── Editar Pack ─────────────────────────────────────
        private void BtnEditar_Click(object? sender, EventArgs e)
        {
            var pack = PackSeleccionado();
            if (pack == null) return;

            // Incluir el profesional del pack aunque esté inactivo
            var profs = _profesionales.ToList();
            if (pack.Profesional != null && !profs.Any(p => p.Id == pack.ProfesionalId))
                profs.Add(pack.Profesional);

            using var dlg = new FormEditarPack(pack, profs);
            if (dlg.ShowDialog(this) == DialogResult.OK)
                CargarGrid();
        }

        // ── Eliminar Pack ───────────────────────────────────
        private void BtnEliminar_Click(object? sender, EventArgs e)
        {
            var pack = PackSeleccionado();
            if (pack == null) return;

            // Calcular devolución: pack.Monto - precio normal de sesiones usadas
            var cobrosDelPack = new Data.CentroContext()
                .CobrosProfesional
                .Where(c => c.PackId == pack.Id)
                .ToList();

            decimal costoSesionesUsadas = cobrosDelPack
                .Sum(c => CobroProfesional.CalcularMonto(c.DuracionMinutos));
            decimal montoDevol = Math.Max(Math.Round(pack.Monto - costoSesionesUsadas, 0), 0m);

            string detalle = cobrosDelPack.Count > 0
                ? $"Sesiones usadas: {cobrosDelPack.Count} (precio regular: ${costoSesionesUsadas:N0})\n" +
                  $"Monto pagado por el pack: ${pack.Monto:N0}\n" +
                  $"Monto a devolver: ${montoDevol:N0}"
                : $"El pack no tiene sesiones usadas.\nMonto a devolver: ${pack.Monto:N0}";

            if (MessageBox.Show(
                    $"¿Cancelar y eliminar el Pack #{pack.Id}?\n\n{detalle}\n\nEsta acción no se puede deshacer.",
                    "Confirmar cancelación de pack", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
                != DialogResult.Yes) return;

            try
            {
                using var ctx = new CentroContext();

                // 1. Desvincular cobros de sesión → quedan pagados al precio regular
                var cobrosSesion = ctx.CobrosProfesional
                    .Where(c => c.PackId == pack.Id && c.Tipo == "sesion")
                    .ToList();
                foreach (var cobro in cobrosSesion)
                {
                    cobro.PackId = null;
                    cobro.Monto  = CobroProfesional.CalcularMonto(cobro.DuracionMinutos);
                }

                // 2. Desvincular cobro de compra del pack (para poder eliminar el pack sin violar FK)
                var cobroCompra = ctx.CobrosProfesional
                    .FirstOrDefault(c => c.PackId == pack.Id && c.Tipo == "pack_compra");
                if (cobroCompra != null) cobroCompra.PackId = null;

                // 3. Cobro contable de devolución (monto negativo)
                decimal devolucion = cobrosDelPack.Count > 0 ? montoDevol : pack.Monto;
                if (devolucion > 0)
                {
                    ctx.CobrosProfesional.Add(new CobroProfesional
                    {
                        ProfesionalId   = pack.ProfesionalId,
                        PackId          = null,
                        Fecha           = DateOnly.FromDateTime(DateTime.Today),
                        DuracionMinutos = 0,
                        Monto           = -devolucion,
                        Estado          = "pagado",
                        FechaPago       = DateOnly.FromDateTime(DateTime.Today),
                        Tipo            = "pack_devolucion",
                        Notas           = $"Devolución Pack #{pack.Id} — {cobrosDelPack.Count} ses. usadas de {pack.SesionesTotal:0.##}"
                    });
                }

                // 4. Eliminar el pack
                var p = ctx.PacksBox.Find(pack.Id);
                if (p != null) ctx.PacksBox.Remove(p);

                ctx.SaveChanges();
                CargarGrid();

                MessageBox.Show(
                    $"Pack cancelado.\nMonto a devolver al profesional: ${devolucion:N0}",
                    "Pack cancelado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Anular Pack (corrección de error) ──────────────
        private void BtnAnular_Click(object? sender, EventArgs e)
        {
            var pack = PackSeleccionado();
            if (pack == null) return;

            using var ctx = new CentroContext();

            var sesionesCubiertas = ctx.CobrosProfesional
                .Where(c => c.PackId == pack.Id && c.Tipo == "sesion")
                .ToList();

            var profNombre = pack.Profesional?.NombreCompleto ?? "—";
            var detalle = sesionesCubiertas.Count > 0
                ? $"Se revertirán {sesionesCubiertas.Count} sesión(es) a estado PENDIENTE con monto recalculado."
                : "No hay sesiones cubiertas — solo se eliminará el pack y su cobro.";

            if (MessageBox.Show(
                    $"⚠  Anular Pack #{pack.Id} por error de asignación\n\n" +
                    $"Profesional: {profNombre}\n" +
                    $"{detalle}\n\n" +
                    "Se eliminará el pack y su cobro de compra.\n" +
                    "Esta acción no genera devolución — es corrección de error.\n\n" +
                    "¿Confirmar anulación?",
                    "Anular Pack", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
                != DialogResult.Yes) return;

            try
            {
                // 1. Restaurar sesiones cubiertas: pendiente + monto original + sin pack
                foreach (var cobro in sesionesCubiertas)
                {
                    cobro.PackId    = null;
                    cobro.Estado    = "pendiente";
                    cobro.Monto     = CobroProfesional.CalcularMonto(cobro.DuracionMinutos);
                    cobro.FechaPago = null;
                    cobro.FormaPago = null;
                }

                // 2. Eliminar cobro de compra del pack
                var cobroCompra = ctx.CobrosProfesional
                    .FirstOrDefault(c => c.PackId == pack.Id && c.Tipo == "pack_compra");
                if (cobroCompra != null)
                {
                    cobroCompra.PackId = null;
                    ctx.CobrosProfesional.Remove(cobroCompra);
                }

                // 3. Eliminar el pack
                var p = ctx.PacksBox.Find(pack.Id);
                if (p != null) ctx.PacksBox.Remove(p);

                ctx.SaveChanges();
                CargarGrid();

                MessageBox.Show(
                    $"Pack #{pack.Id} anulado.\n" +
                    $"{sesionesCubiertas.Count} sesión(es) restauradas a pendiente.",
                    "Pack anulado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al anular:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }

    // ── Diálogo Editar Pack ─────────────────────────────────
    internal class FormEditarPack : Form
    {
        private readonly PackBox           _pack;
        private readonly List<Profesional> _profesionales;
        private ComboBox       cmbProf      = null!;
        private NumericUpDown  nudMonto     = null!;
        private NumericUpDown  nudTotal     = null!;
        private NumericUpDown  nudUsadas    = null!;
        private ComboBox       cmbEstado    = null!;
        private DateTimePicker dtpFechaPago = null!;
        private CheckBox       chkFechaPago = null!;
        private ComboBox       cmbForma     = null!;
        private TextBox        txtNotas     = null!;

        private static readonly Color CDark   = Color.FromArgb(27,  58,  75);
        private static readonly Color CCyan   = Color.FromArgb(58,  150, 170);

        public FormEditarPack(PackBox pack, List<Profesional> profesionales)
        {
            _pack          = pack;
            _profesionales = profesionales;
            BuildUI();
            CargarValores();
            // El DataSource resetea el combo tras la carga inicial; diferir la selección al Load
            Load += (_, _) => cmbProf.SelectedItem = _profesionales.FirstOrDefault(p => p.Id == _pack.ProfesionalId);
        }

        private void BuildUI()
        {
            Text            = $"Editar Pack #{_pack.Id}";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition   = FormStartPosition.CenterParent;
            MaximizeBox     = false; MinimizeBox = false;
            BackColor       = Color.FromArgb(245, 248, 250);
            Font            = new Font("Segoe UI", 9f);
            ClientSize      = new Size(440, 420);

            var header = new Panel { Dock = DockStyle.Top, Height = 48, BackColor = CDark };
            header.Controls.Add(new Label
            {
                Text = $"Editar Pack #{_pack.Id}", Dock = DockStyle.Fill,
                ForeColor = Color.White, Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            });
            Controls.Add(header);

            const int lx = 20, lw = 130, fx = 158, fw = 260;
            int y = 68;

            void AddLabel(string t, int top) => Controls.Add(new Label
                { Text = t, Left = lx, Top = top + 3, Width = lw, Height = 22,
                  TextAlign = ContentAlignment.MiddleRight, ForeColor = CDark });

            // Profesional
            AddLabel("Profesional:", y);
            cmbProf = new ComboBox { Left = fx, Top = y, Width = fw, DropDownStyle = ComboBoxStyle.DropDownList, Enabled = false };
            cmbProf.DisplayMember = "NombreCompleto"; cmbProf.ValueMember = "Id"; cmbProf.DataSource = _profesionales;
            Controls.Add(cmbProf); y += 34;

            // Monto
            AddLabel("Monto ($):", y);
            nudMonto = new NumericUpDown { Left = fx, Top = y, Width = 130, Maximum = 9999999, ThousandsSeparator = true };
            Controls.Add(nudMonto); y += 34;

            // Sesiones total
            AddLabel("Sesiones total:", y);
            nudTotal = new NumericUpDown { Left = fx, Top = y, Width = 100, Maximum = 9999, DecimalPlaces = 1, Increment = 0.5m };
            Controls.Add(nudTotal); y += 34;

            // Sesiones usadas
            AddLabel("Sesiones usadas:", y);
            nudUsadas = new NumericUpDown { Left = fx, Top = y, Width = 100, Maximum = 9999, DecimalPlaces = 1, Increment = 0.5m };
            Controls.Add(nudUsadas); y += 34;

            // Estado
            AddLabel("Estado:", y);
            cmbEstado = new ComboBox { Left = fx, Top = y, Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbEstado.Items.AddRange(["pendiente", "en uso", "completado", "cancelado"]);
            Controls.Add(cmbEstado); y += 34;

            // Fecha pago
            AddLabel("Fecha de pago:", y);
            chkFechaPago = new CheckBox { Left = fx, Top = y + 3, Width = 18, Height = 18 };
            dtpFechaPago = new DateTimePicker { Left = fx + 22, Top = y, Width = 150, Format = DateTimePickerFormat.Short };
            Controls.Add(chkFechaPago); Controls.Add(dtpFechaPago);
            chkFechaPago.CheckedChanged += (_, _) => dtpFechaPago.Enabled = chkFechaPago.Checked;
            y += 34;

            // Forma pago
            AddLabel("Forma de pago:", y);
            cmbForma = new ComboBox { Left = fx, Top = y, Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbForma.Items.Add(""); cmbForma.Items.AddRange(AppConfig.MetodosPago.Select(m => (object)m.Nombre).ToArray());
            Controls.Add(cmbForma); y += 34;

            // Notas
            AddLabel("Notas:", y);
            txtNotas = new TextBox { Left = fx, Top = y, Width = fw, Height = 48, Multiline = true, ScrollBars = ScrollBars.Vertical };
            Controls.Add(txtNotas); y += 58;

            // Botones
            var btnOk = new Button
            {
                Text = "💾  Guardar", Left = lx, Top = y, Width = 140, Height = 36,
                BackColor = CCyan, ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };
            btnOk.FlatAppearance.BorderSize = 0;
            btnOk.Click += BtnOk_Click;
            Controls.Add(btnOk);

            var btnCancelar = new Button
            {
                Text = "Cancelar", Left = lx + 148, Top = y, Width = 100, Height = 36,
                BackColor = Color.FromArgb(190, 190, 190), ForeColor = Color.FromArgb(60, 60, 60),
                FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5f)
            };
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
            Controls.Add(btnCancelar);

            ClientSize = new Size(440, y + 52);
        }

        private void CargarValores()
        {
            cmbProf.SelectedItem = _profesionales.FirstOrDefault(p => p.Id == _pack.ProfesionalId);
            nudMonto.Value  = _pack.Monto;
            nudTotal.Value  = _pack.SesionesTotal;
            nudUsadas.Value = _pack.SesionesUsadas;
            cmbEstado.SelectedItem = _pack.Estado;
            if (_pack.FechaPago.HasValue)
            {
                chkFechaPago.Checked = true;
                dtpFechaPago.Value   = _pack.FechaPago.Value.ToDateTime(TimeOnly.MinValue);
            }
            else
            {
                chkFechaPago.Checked   = false;
                dtpFechaPago.Enabled   = false;
                dtpFechaPago.Value     = DateTime.Today;
            }
            if (_pack.FormaPago != null)
            {
                var metodo = AppConfig.MetodosPago.FirstOrDefault(m => m.Codigo == _pack.FormaPago);
                if (metodo != null) cmbForma.SelectedItem = metodo.Nombre;
                else cmbForma.SelectedIndex = 0;
            }
            else cmbForma.SelectedIndex = 0;
            txtNotas.Text = _pack.Notas ?? "";
        }

        private void BtnOk_Click(object? sender, EventArgs e)
        {
            try
            {
                using var ctx = new CentroContext();
                var p = ctx.PacksBox.Find(_pack.Id);
                if (p == null) { Close(); return; }

                p.ProfesionalId  = (int)cmbProf.SelectedValue!;
                p.Monto          = nudMonto.Value;
                p.SesionesTotal  = nudTotal.Value;
                p.SesionesUsadas = nudUsadas.Value;
                p.Estado         = cmbEstado.SelectedItem?.ToString() ?? _pack.Estado;
                p.FechaPago      = chkFechaPago.Checked
                    ? DateOnly.FromDateTime(dtpFechaPago.Value)
                    : null;
                var idx = cmbForma.SelectedIndex;
                p.FormaPago = idx > 0 ? AppConfig.MetodosPago[idx - 1].Codigo : null;
                p.Notas     = string.IsNullOrWhiteSpace(txtNotas.Text) ? null : txtNotas.Text.Trim();

                ctx.SaveChanges();
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    // ── Diálogo Nuevo Pack ──────────────────────────────────
    internal class FormNuevoPack : Form
    {
        private readonly List<Profesional> _profesionales;
        private ComboBox        cmbProf    = null!;
        private ComboBox        cmbForma   = null!;
        private DateTimePicker  dtpFechaPago = null!;
        private Label           lblInfo    = null!;

        private static readonly Color CDark   = Color.FromArgb(27,  58,  75);
        private static readonly Color CCyan   = Color.FromArgb(58,  150, 170);
        private static readonly Color CPurple = Color.FromArgb(114, 96,  168);

        public FormNuevoPack(List<Profesional> profesionales, int? preseleccionado)
        {
            _profesionales = profesionales;
            BuildUI(preseleccionado);
        }

        private void BuildUI(int? preseleccionado)
        {
            Text            = "Nuevo Pack de Box";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition   = FormStartPosition.CenterParent;
            MaximizeBox     = false;
            MinimizeBox     = false;
            BackColor       = Color.FromArgb(245, 248, 250);
            Font            = new Font("Segoe UI", 9f);
            ClientSize      = new Size(420, 308);

            var header = new Panel { Dock = DockStyle.Top, Height = 48, BackColor = CDark };
            header.Controls.Add(new Label
            {
                Text = "Nuevo Pack de Box", Dock = DockStyle.Fill,
                ForeColor = Color.White, Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            });
            Controls.Add(header);

            // Info box
            lblInfo = new Label
            {
                Left = 20, Top = 68, Width = 380, Height = 50,
                Text = $"Pack de {AppConfig.SesionesPack}h - ${AppConfig.TarifaPack:N0} - min. 1h por reserva\nLas horas no vencen - se acumulan hasta agotar el pack.",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = CDark, TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.FromArgb(220, 242, 247),
                BorderStyle = BorderStyle.FixedSingle
            };
            Controls.Add(lblInfo);

            // Profesional
            Controls.Add(new Label { Text = "Profesional:", Left = 20, Top = 132, Width = 110, Height = 24, TextAlign = ContentAlignment.MiddleRight, ForeColor = CDark });
            cmbProf = new ComboBox { Left = 138, Top = 130, Width = 262, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbProf.DataSource    = _profesionales;
            cmbProf.DisplayMember = "NombreCompleto";
            cmbProf.ValueMember   = "Id";
            if (preseleccionado.HasValue)
                cmbProf.SelectedValue = preseleccionado.Value;
            Controls.Add(cmbProf);

            // Forma de pago
            Controls.Add(new Label { Text = "Forma de pago:", Left = 20, Top = 168, Width = 110, Height = 24, TextAlign = ContentAlignment.MiddleRight, ForeColor = CDark });
            cmbForma = new ComboBox { Left = 138, Top = 166, Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbForma.Items.AddRange(AppConfig.MetodosPago.Select(m => (object)m.Nombre).ToArray());
            if (cmbForma.Items.Count > 0) cmbForma.SelectedIndex = 0;
            Controls.Add(cmbForma);

            // Fecha pago (seleccionable, default hoy)
            Controls.Add(new Label { Text = "Fecha de pago:", Left = 20, Top = 208, Width = 110, Height = 24, TextAlign = ContentAlignment.MiddleRight, ForeColor = CDark });
            dtpFechaPago = new DateTimePicker { Left = 138, Top = 206, Width = 160, Format = DateTimePickerFormat.Short, Value = DateTime.Today };
            Controls.Add(dtpFechaPago);

            // Botones
            var btnOk = new Button
            {
                Text = "✔  Confirmar y Activar", Left = 20, Top = 248, Width = 190, Height = 36,
                BackColor = CPurple, ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };
            btnOk.FlatAppearance.BorderSize = 0;
            btnOk.Click += BtnOk_Click;
            Controls.Add(btnOk);

            var btnCancelar = new Button
            {
                Text = "Cancelar", Left = 220, Top = 248, Width = 100, Height = 36,
                BackColor = Color.FromArgb(190, 190, 190), ForeColor = Color.FromArgb(60, 60, 60),
                FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5f)
            };
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
            Controls.Add(btnCancelar);
        }

        private void BtnOk_Click(object? sender, EventArgs e)
        {
            if (cmbProf.SelectedItem == null)
            {
                MessageBox.Show("Selecciona un profesional.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cmbForma.SelectedIndex < 0)
            {
                MessageBox.Show("Selecciona la forma de pago.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var profId    = (int)cmbProf.SelectedValue!;
                var formaCod  = AppConfig.MetodosPago[cmbForma.SelectedIndex].Codigo;

                // Preview retroactivo: calcular sin guardar
                using (var ctxPrev = new CentroContext())
                {
                    var cobrosPendientes = ctxPrev.CobrosProfesional
                        .Where(c => c.ProfesionalId == profId
                                 && c.Estado == "pendiente"
                                 && c.PackId == null
                                 && c.Tipo == "sesion")
                        .OrderBy(c => c.Fecha).ThenBy(c => c.Id)
                        .ToList();

                    decimal sesTotal    = (decimal)AppConfig.SesionesPack;
                    decimal sesDisp     = sesTotal;
                    int     cubiertos   = 0;
                    foreach (var c in cobrosPendientes)
                    {
                        decimal sesNec = c.DuracionMinutos / 60m;
                        if (sesDisp < sesNec) break;
                        sesDisp -= sesNec;
                        cubiertos++;
                    }

                    var profNombre = _profesionales.FirstOrDefault(p => p.Id == profId)?.NombreCompleto ?? "—";
                    string preview = cubiertos > 0
                        ? $"Se cubrirán retroactivamente {cubiertos} sesión(es) pendiente(s).\nSesiones restantes después: {sesDisp:0.##} de {sesTotal:0.##}"
                        : $"No hay sesiones pendientes para cubrir.\nQuedarán {sesTotal:0.##} sesiones disponibles.";

                    if (MessageBox.Show(
                            $"Profesional: {profNombre}\n\n{preview}\n\n¿Confirmar la compra del pack?",
                            "Confirmar activación del Pack", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                        != DialogResult.Yes) return;
                }

                using var ctx = new CentroContext();
                var pack = new PackBox
                {
                    ProfesionalId  = profId,
                    FechaCompra    = DateOnly.FromDateTime(DateTime.Today),
                    Monto          = AppConfig.TarifaPack,
                    SesionesTotal  = (decimal)AppConfig.SesionesPack,
                    SesionesUsadas = 0,
                    Estado         = "en uso",
                    FechaPago      = DateOnly.FromDateTime(dtpFechaPago.Value),
                    FormaPago      = formaCod
                };
                ctx.PacksBox.Add(pack);
                ctx.SaveChanges();

                // Cobro contable por la compra del pack
                ctx.CobrosProfesional.Add(new CobroProfesional
                {
                    ProfesionalId = pack.ProfesionalId,
                    PackId        = pack.Id,
                    Fecha         = pack.FechaPago ?? pack.FechaCompra,
                    DuracionMinutos = 0,
                    Monto         = pack.Monto,
                    Estado        = "pagado",
                    FechaPago     = pack.FechaPago ?? pack.FechaCompra,
                    FormaPago     = pack.FormaPago,
                    Tipo          = "pack_compra",
                    Notas         = $"Compra Pack #{pack.Id} — {pack.SesionesTotal:0.##} sesiones"
                });

                ctx.SaveChanges(); // guardar cobro de compra

                // Aplicar retroactivamente via stored procedure (triggers sincronizan reservas automáticamente)
                ctx.Database.ExecuteSqlRaw("CALL sp_aplicar_pack_retroactivo({0})", pack.Id);
                ctx.Entry(pack).Reload();
                int aplicados = ctx.CobrosProfesional.Count(c => c.PackId == pack.Id && c.Tipo == "sesion");

                string msg = aplicados > 0
                    ? $"Pack activado correctamente.\nSe aplicó retroactivamente a {aplicados} cobro(s) pendiente(s).\nSesiones restantes: {pack.SesionesRestantes:0.##}"
                    : "Pack activado correctamente.";
                MessageBox.Show(msg, "Pack activado", MessageBoxButtons.OK, MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar el pack:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    // ── Sesiones de un Pack ───────────────────────────────
    internal class FormSesionesPack : Form
    {
        private readonly PackBox _pack;

        private static readonly Color CDark  = Color.FromArgb(27,  58,  75);
        private static readonly Color CMed   = Color.FromArgb(45,  90,  110);
        private static readonly Color CLight = Color.FromArgb(220, 242, 247);

        public FormSesionesPack(PackBox pack)
        {
            _pack = pack;
            BuildUI();
            Cargar();
        }

        private DataGridView dgvAsignadas = null!;
        private Label        lblResumen  = null!;

        private void BuildUI()
        {
            Text            = $"Sesiones del Pack #{_pack.Id}";
            FormBorderStyle = FormBorderStyle.Sizable;
            StartPosition   = FormStartPosition.CenterParent;
            MinimumSize     = new Size(820, 580);
            Size            = new Size(980, 720);
            BackColor       = Color.White;
            Font            = new Font("Segoe UI", 9f);

            // Header
            var header = new Panel { Dock = DockStyle.Top, Height = 48, BackColor = CDark };
            header.Controls.Add(new Label
            {
                Text = $"Sesiones del Pack #{_pack.Id}  —  {_pack.Profesional?.NombreCompleto ?? ""}",
                Dock = DockStyle.Fill, ForeColor = Color.White,
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            });

            // Panel resumen inferior
            var panelInf = new Panel { Dock = DockStyle.Bottom, Height = 44, BackColor = CLight };
            lblResumen = new Label
            {
                Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), ForeColor = CDark
            };
            panelInf.Controls.Add(lblResumen);

            // ── Sesiones asignadas al pack ──────────────────
            var lbl1 = new Label
            {
                Text = $"✅  Sesiones asignadas al Pack #{_pack.Id}",
                Dock = DockStyle.Top, Height = 28,
                BackColor = CMed, ForeColor = Color.White,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(8, 0, 0, 0)
            };

            var panelGrilla = new Panel { Dock = DockStyle.Fill };
            dgvAsignadas = CrearGrid();
            panelGrilla.Controls.Add(dgvAsignadas);
            panelGrilla.Controls.Add(lbl1);

            Controls.Add(panelGrilla);
            Controls.Add(panelInf);
            Controls.Add(header);
        }

        private DataGridView CrearGrid()
        {
            var dgv = new DataGridView
            {
                Dock = DockStyle.Fill, ReadOnly = true,
                AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                RowHeadersVisible = false, MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White, GridColor = Color.FromArgb(210, 210, 210),
                BorderStyle = BorderStyle.None, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ColumnHeadersHeight = 30, Font = new Font("Segoe UI", 9f)
            };
            dgv.ColumnHeadersDefaultCellStyle.BackColor = CMed;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font      = new Font("Segoe UI", 9f, FontStyle.Bold);
            dgv.EnableHeadersVisualStyles                = false;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 252, 254);

            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "Fecha",    HeaderText = "Fecha",    FillWeight = 14 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "Hora",     HeaderText = "Hora",     FillWeight = 9  });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "Paciente", HeaderText = "Paciente", FillWeight = 30 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "Duracion", HeaderText = "Duración", FillWeight = 13 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "Sesiones", HeaderText = "Ses. consumidas", FillWeight = 16,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter } });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "Estado",   HeaderText = "Estado",   FillWeight = 10,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter } });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "Notas",    HeaderText = "Notas",    FillWeight = 30 });
            return dgv;
        }

        private void AgregarFila(DataGridView dgv, CentroTerapeutico.Models.CobroProfesional c)
        {
            decimal sesiones = c.DuracionMinutos / 60m;
            var row = dgv.Rows[dgv.Rows.Add()];
            row.Cells["Fecha"].Value    = c.Fecha.ToString("dd/MM/yyyy");
            row.Cells["Hora"].Value     = c.Reserva?.Hora.HasValue == true ? c.Reserva.Hora!.Value.ToString("HH:mm") : "";
            row.Cells["Paciente"].Value = c.Reserva?.PacienteNombre ?? "";
            row.Cells["Duracion"].Value = AppConfig.FormatDuracion(c.DuracionMinutos);
            row.Cells["Sesiones"].Value = $"{sesiones:0.##}h";
            row.Cells["Estado"].Value   = c.Estado;
            row.Cells["Notas"].Value    = c.Notas ?? "";
        }

        private void Cargar()
        {
            using var ctx = new CentroTerapeutico.Data.CentroContext();

            // Sesiones asignadas al pack
            var asignadas = ctx.CobrosProfesional
                .Where(c => c.PackId == _pack.Id)
                .Include(c => c.Reserva)
                .OrderBy(c => c.Fecha).ThenBy(c => c.Id)
                .ToList();

            dgvAsignadas.Rows.Clear();
            decimal totalAsignadas = 0;
            foreach (var c in asignadas)
            {
                AgregarFila(dgvAsignadas, c);
                totalAsignadas += c.DuracionMinutos / 60m;
            }

            lblResumen.Text = $"Pack #{_pack.Id}: {totalAsignadas:0.##}h asignadas / {_pack.SesionesTotal:0.##}h total  |  " +
                              $"Restantes: {_pack.SesionesTotal - totalAsignadas:0.##}h";
        }
    }
}
