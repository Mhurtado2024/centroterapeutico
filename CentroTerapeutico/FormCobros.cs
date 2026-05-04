using CentroTerapeutico.Data;
using CentroTerapeutico.Models;
using Microsoft.EntityFrameworkCore;

namespace CentroTerapeutico
{
    public class FormCobros : Form
    {
        // ── Filtros ────────────────────────────────────────
        private ComboBox   cmbProfesional = null!;
        private ComboBox   cmbEstado      = null!;
        private DateTimePicker dtpDesde   = null!;
        private DateTimePicker dtpHasta   = null!;
        private Button     btnFiltrar     = null!;
        private Button     btnLimpiar     = null!;

        // ── Grilla ────────────────────────────────────────
        private DataGridView dgv = null!;

        // ── Acciones ──────────────────────────────────────
        private Button btnPagar        = null!;
        private Button btnPagarTodos   = null!;

        // ── Resumen ───────────────────────────────────────
        private Label lblResumenPendiente = null!;
        private Label lblResumenPagado    = null!;

        private readonly List<Profesional> _profesionales;
        private List<CobroProfesional>     _cobros = new();

        private static readonly Color C_DARK    = Color.FromArgb(27,  58,  75);
        private static readonly Color C_MED     = Color.FromArgb(45,  90,  110);
        private static readonly Color C_CYAN    = Color.FromArgb(58,  150, 170);
        private static readonly Color C_PURPLE  = Color.FromArgb(114, 96,  168);
        private static readonly Color C_LIGHT   = Color.FromArgb(220, 242, 247);

        public FormCobros()
        {
            using var ctx = new CentroContext();
            _profesionales = ctx.Profesionales
                .Where(p => p.Activo)
                .OrderBy(p => p.NombreCompleto)
                .ToList();

            BuildUI();
            Cargar();
        }

        // ── UI ────────────────────────────────────────────
        private void BuildUI()
        {
            Text            = "Cobros de Arriendo de Box";
            FormBorderStyle = FormBorderStyle.Sizable;
            StartPosition   = FormStartPosition.CenterParent;
            MinimumSize     = new Size(900, 580);
            Size            = new Size(1050, 650);
            BackColor       = Color.White;
            Font            = new Font("Segoe UI", 9f);

            // ── Header ─────────────────────────────────────
            var header = new Panel { Dock = DockStyle.Top, Height = 48, BackColor = C_DARK };
            header.Controls.Add(new Label
            {
                Text      = "Cobros de Arriendo de Box",
                Dock      = DockStyle.Fill,
                ForeColor = Color.White,
                Font      = new Font("Segoe UI", 12f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            });
            // ── Barra de filtros ───────────────────────────
            var panelFiltros = new Panel
            {
                Dock = DockStyle.Top, Height = 56,
                BackColor = C_LIGHT,
                Padding = new Padding(8, 0, 8, 0)
            };

            int fx = 8, fy = 14;

            panelFiltros.Controls.Add(new Label { Text = "Profesional:", Left = fx, Top = fy + 2, AutoSize = true });
            fx += 74;
            cmbProfesional = new ComboBox { Left = fx, Top = fy, Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            var todos = new List<object> { new { Id = (int?)null, NombreCompleto = "(Todos)" } };
            todos.AddRange(_profesionales.Select(p => new { Id = (int?)p.Id, p.NombreCompleto }).ToList<object>());
            cmbProfesional.DataSource    = todos;
            cmbProfesional.DisplayMember = "NombreCompleto";
            cmbProfesional.ValueMember   = "Id";
            panelFiltros.Controls.Add(cmbProfesional);
            fx += 210;

            panelFiltros.Controls.Add(new Label { Text = "Estado:", Left = fx, Top = fy + 2, AutoSize = true });
            fx += 52;
            cmbEstado = new ComboBox { Left = fx, Top = fy, Width = 120, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbEstado.Items.Add("(Todos)");
            foreach (var est in AppConfig.EstadosCobro)
                cmbEstado.Items.Add(est.Codigo);
            var idxPendiente = cmbEstado.Items.IndexOf("pendiente");
            cmbEstado.SelectedIndex = idxPendiente >= 0 ? idxPendiente : 0;
            panelFiltros.Controls.Add(cmbEstado);
            fx += 130;

            panelFiltros.Controls.Add(new Label { Text = "Desde:", Left = fx, Top = fy + 2, AutoSize = true });
            fx += 50;
            dtpDesde = new DateTimePicker { Left = fx, Top = fy, Width = 115, Format = DateTimePickerFormat.Short };
            dtpDesde.Value = DateTime.Today;
            panelFiltros.Controls.Add(dtpDesde);
            fx += 125;

            panelFiltros.Controls.Add(new Label { Text = "Hasta:", Left = fx, Top = fy + 2, AutoSize = true });
            fx += 48;
            dtpHasta = new DateTimePicker { Left = fx, Top = fy, Width = 115, Format = DateTimePickerFormat.Short };
            dtpHasta.Value = DateTime.Today;
            panelFiltros.Controls.Add(dtpHasta);
            fx += 125;

            btnFiltrar = new Button
            {
                Text = "🔍 Filtrar", Left = fx, Top = fy - 1, Width = 90, Height = 28,
                BackColor = C_CYAN, ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 8.5f)
            };
            btnFiltrar.FlatAppearance.BorderSize = 0;
            btnFiltrar.Click += (_, _) => Cargar();
            panelFiltros.Controls.Add(btnFiltrar);
            fx += 98;

            btnLimpiar = new Button
            {
                Text = "Limpiar", Left = fx, Top = fy - 1, Width = 75, Height = 28,
                BackColor = Color.FromArgb(200, 200, 200),
                FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 8.5f)
            };
            btnLimpiar.FlatAppearance.BorderSize = 0;
            btnLimpiar.Click += BtnLimpiar_Click;
            panelFiltros.Controls.Add(btnLimpiar);

            // ── Panel inferior ──────────────────────────────
            var panelInferior = new Panel { Dock = DockStyle.Bottom, Height = 56, BackColor = C_LIGHT };

            lblResumenPendiente = new Label
            {
                Left = 12, Top = 10, Width = 280, Height = 34,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = C_DARK
            };
            panelInferior.Controls.Add(lblResumenPendiente);

            lblResumenPagado = new Label
            {
                Left = 300, Top = 10, Width = 260, Height = 34,
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = Color.FromArgb(45, 130, 70)
            };
            panelInferior.Controls.Add(lblResumenPagado);

            btnPagarTodos = new Button
            {
                Text      = "💰 Pagar Todo Pendiente",
                Left      = 572, Top = 10, Height = 34, Width = 190,
                Anchor    = AnchorStyles.Right | AnchorStyles.Top,
                BackColor = C_PURPLE, ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9f, FontStyle.Bold)
            };
            btnPagarTodos.FlatAppearance.BorderSize = 0;
            btnPagarTodos.Click += BtnPagarTodos_Click;
            panelInferior.Controls.Add(btnPagarTodos);

            btnPagar = new Button
            {
                Text      = "✔ Marcar Seleccionados como Pagados",
                Left      = 772, Top = 10, Height = 34, Width = 270,
                Anchor    = AnchorStyles.Right | AnchorStyles.Top,
                BackColor = C_CYAN, ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9f, FontStyle.Bold)
            };
            btnPagar.FlatAppearance.BorderSize = 0;
            btnPagar.Click += BtnPagar_Click;
            panelInferior.Controls.Add(btnPagar);

            // ── DataGridView ───────────────────────────────
            dgv = new DataGridView
            {
                Dock                  = DockStyle.Fill,
                AllowUserToAddRows    = false,
                AllowUserToDeleteRows = false,
                ReadOnly              = false,
                SelectionMode         = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect           = true,
                AutoSizeColumnsMode   = DataGridViewAutoSizeColumnsMode.Fill,
                BorderStyle           = BorderStyle.None,
                BackgroundColor       = Color.White,
                GridColor             = Color.FromArgb(220, 220, 220),
                RowHeadersVisible     = false,
                Font                  = new Font("Segoe UI", 9f),
                ColumnHeadersHeight   = 36
            };
            dgv.ColumnHeadersDefaultCellStyle.BackColor  = C_MED;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor  = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font       = new Font("Segoe UI", 9f, FontStyle.Bold);
            dgv.EnableHeadersVisualStyles                 = false;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 252, 254);
            dgv.DefaultCellStyle.SelectionBackColor      = C_CYAN;
            dgv.DefaultCellStyle.SelectionForeColor      = Color.White;
            dgv.CellFormatting  += Dgv_CellFormatting;
            dgv.DataError       += (_, e) => e.ThrowException = false;
            dgv.CellValueChanged += Dgv_CellValueChanged;
            dgv.CurrentCellDirtyStateChanged += (_, _) =>
            {
                if (dgv.CurrentCell is DataGridViewComboBoxCell)
                    dgv.CommitEdit(DataGridViewDataErrorContexts.Commit);
            };

            var itemAsignar = new ToolStripMenuItem("📦  Asignar a Pack");
            itemAsignar.Click += (_, _) => MenuAsignarPack_Click();
            var ctxMenu = new ContextMenuStrip();
            ctxMenu.Items.Add(itemAsignar);
            ctxMenu.Opening += (_, _) =>
            {
                var c = CobroSeleccionado();
                itemAsignar.Enabled = c != null && c.Tipo == "sesion" && c.PackId == null && c.Estado == "pendiente";
            };
            dgv.ContextMenuStrip = ctxMenu;

            // ── Orden correcto de docking en WinForms ─────────
            // Fill se agrega primero (se procesa último → rellena espacio sobrante)
            // Bottom/Top se agregan después (se procesan primero → toman sus bordes)
            Controls.Add(dgv);
            Controls.Add(panelInferior);
            Controls.Add(panelFiltros);
            Controls.Add(header);

            DefinirColumnas();
        }

        private void DefinirColumnas()
        {
            dgv.Columns.Clear();

            dgv.Columns.Add(new DataGridViewTextBoxColumn
                { Name = "Id", HeaderText = "ID", ReadOnly = true, Visible = false });

            dgv.Columns.Add(new DataGridViewTextBoxColumn
                { Name = "Profesional", HeaderText = "Profesional", ReadOnly = true, FillWeight = 20 });

            dgv.Columns.Add(new DataGridViewTextBoxColumn
                { Name = "Fecha", HeaderText = "Fecha Atención", ReadOnly = true, FillWeight = 12 });

            dgv.Columns.Add(new DataGridViewTextBoxColumn
                { Name = "Duracion", HeaderText = "Duración", ReadOnly = true, FillWeight = 10 });

            dgv.Columns.Add(new DataGridViewTextBoxColumn
                { Name = "Monto", HeaderText = "Monto ($)", ReadOnly = true, FillWeight = 10,
                  DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight } });

            dgv.Columns.Add(new DataGridViewComboBoxColumn
            {
                Name         = "Estado",
                HeaderText   = "Estado",
                FillWeight   = 11,
                DataSource   = AppConfig.EstadosCobro.Select(e => e.Codigo).ToArray(),
                DisplayStyle = DataGridViewComboBoxDisplayStyle.DropDownButton,
                FlatStyle    = FlatStyle.Flat
            });

            dgv.Columns.Add(new DataGridViewComboBoxColumn
            {
                Name         = "FormaPago",
                HeaderText   = "Forma Pago",
                FillWeight   = 12,
                DataSource   = new[] { "" }.Concat(AppConfig.MetodosPago.Select(m => m.Codigo)).ToArray(),
                DisplayStyle = DataGridViewComboBoxDisplayStyle.DropDownButton,
                FlatStyle    = FlatStyle.Flat
            });

            dgv.Columns.Add(new DataGridViewTextBoxColumn
                { Name = "FechaPago", HeaderText = "Fecha Pago", ReadOnly = true, FillWeight = 12 });

            dgv.Columns.Add(new DataGridViewTextBoxColumn
                { Name = "Paciente", HeaderText = "Paciente", ReadOnly = true, FillWeight = 18 });

            dgv.Columns.Add(new DataGridViewTextBoxColumn
                { Name = "Modalidad", HeaderText = "Modalidad", ReadOnly = true, FillWeight = 12 });

            dgv.Columns.Add(new DataGridViewTextBoxColumn
                { Name = "Notas", HeaderText = "Notas", ReadOnly = false, FillWeight = 15 });
        }

        // ── Carga de datos ─────────────────────────────────
        private void Cargar()
        {
            using var ctx = new CentroContext();

            var q = ctx.CobrosProfesional
                .Include(c => c.Profesional)
                .Include(c => c.Reserva)
                .AsQueryable();

            if (cmbProfesional.SelectedValue is int profId)
                q = q.Where(c => c.ProfesionalId == profId);

            if (cmbEstado.SelectedItem?.ToString() is string est && est != "(Todos)")
                q = q.Where(c => c.Estado == est);

            var desde = DateOnly.FromDateTime(dtpDesde.Value);
            var hasta = DateOnly.FromDateTime(dtpHasta.Value);
            q = q.Where(c => c.Fecha >= desde && c.Fecha <= hasta);

            _cobros = q.OrderByDescending(c => c.Fecha).ThenBy(c => c.Profesional!.NombreCompleto).ToList();

            dgv.Rows.Clear();
            foreach (var c in _cobros)
            {
                bool esPack = c.Tipo == "pack_compra" || c.Tipo == "pack_devolucion";
                var dur = esPack ? "—" : AppConfig.FormatDuracion(c.DuracionMinutos);
                var row = dgv.Rows[dgv.Rows.Add()];
                row.Tag = c.Id;
                row.Cells["Id"].Value          = c.Id;
                row.Cells["Profesional"].Value = c.Profesional?.NombreCompleto ?? "";
                var horaStr = c.Reserva?.Hora.HasValue == true ? $" {c.Reserva.Hora!.Value:HH:mm}" : "";
                row.Cells["Fecha"].Value       = c.Fecha.ToString("dd/MM/yyyy") + horaStr;
                row.Cells["Duracion"].Value    = dur;
                row.Cells["Monto"].Value       = $"$ {c.Monto:N0}";
                row.Cells["Estado"].Value      = c.Estado;
                row.Cells["FormaPago"].Value   = c.FormaPago ?? "";
                row.Cells["FechaPago"].Value   = c.FechaPago?.ToString("dd/MM/yyyy") ?? "";
                row.Cells["Paciente"].Value    = c.Reserva?.PacienteNombre ?? "";
                row.Cells["Modalidad"].Value   = CalcModalidad(c);
                row.Cells["Notas"].Value       = c.Notas ?? "";

                // Cobros de pack y sesiones cubiertas por pack: no editables
                if (esPack)
                {
                    row.Cells["Estado"].ReadOnly    = true;
                    row.Cells["FormaPago"].ReadOnly = true;
                    row.DefaultCellStyle.BackColor  = c.Tipo == "pack_devolucion"
                        ? Color.FromArgb(255, 243, 224)   // naranja suave → devolución
                        : Color.FromArgb(235, 245, 255);  // azul suave → compra
                }
                else if (c.Tipo == "sesion" && c.PackId != null)
                {
                    // Sesión cubierta por pack: bloquear estado y forma de pago
                    row.Cells["Estado"].ReadOnly    = true;
                    row.Cells["FormaPago"].ReadOnly = true;
                    row.DefaultCellStyle.BackColor  = Color.FromArgb(232, 245, 233);  // verde suave → pack
                }
            }

            ActualizarResumen();
        }

        private static string CalcModalidad(CobroProfesional c) =>
            c.Tipo == "pack_compra"     ? "Compra pack" :
            c.Tipo == "pack_devolucion" ? "Devolución pack" :
            c.PackId.HasValue           ? $"Pack #{c.PackId}" :
            c.Estado == "pendiente"     ? "Sin asignar" :
                                          "Individual";

        private void ActualizarResumen()
        {
            var pendiente = _cobros.Where(c => c.Estado == "pendiente" && !(c.Tipo == "sesion" && c.PackId != null)).Sum(c => c.Monto);
            var pagado    = _cobros.Where(c => c.Estado == "pagado"    && !(c.Tipo == "sesion" && c.PackId != null)).Sum(c => c.Monto);

            lblResumenPendiente.Text = $"Pendiente: $ {pendiente:N0}";
            lblResumenPagado.Text    = $"Pagado (período): $ {pagado:N0}";
        }

        // ── Cambio de estado/forma pago directo en grilla ──
        private void Dgv_CellValueChanged(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var colName = dgv.Columns[e.ColumnIndex].Name;
            if (colName != "Estado" && colName != "FormaPago") return;

            if (dgv.Rows[e.RowIndex].Tag is not int cobroId) return;

            var nuevoEstado  = dgv.Rows[e.RowIndex].Cells["Estado"].Value?.ToString() ?? "";
            var nuevaForma   = dgv.Rows[e.RowIndex].Cells["FormaPago"].Value?.ToString() ?? "";

            try
            {
                using var ctx = new CentroContext();
                var cobro = ctx.CobrosProfesional.Find(cobroId);
                if (cobro == null) return;

                // Cobros de pack no son editables
                if (cobro.Tipo == "pack_compra" || cobro.Tipo == "pack_devolucion") return;

                var estadoAnterior = cobro.Estado;
                cobro.Estado    = nuevoEstado;
                cobro.FormaPago = string.IsNullOrEmpty(nuevaForma) ? null : nuevaForma;

                if (nuevoEstado == "pagado" && estadoAnterior != "pagado")
                    cobro.FechaPago = DateOnly.FromDateTime(DateTime.Today);
                else if (nuevoEstado != "pagado")
                    cobro.FechaPago = null;

                ctx.SaveChanges();
                ctx.Entry(cobro).Reload();

                // Actualizar celdas visualmente
                dgv.Rows[e.RowIndex].Cells["FechaPago"].Value  = cobro.FechaPago?.ToString("dd/MM/yyyy") ?? "";
                dgv.Rows[e.RowIndex].Cells["Modalidad"].Value  = CalcModalidad(cobro);

                // Actualizar lista en memoria para resumen y colores
                var c = _cobros.FirstOrDefault(x => x.Id == cobroId);
                if (c != null) { c.Estado = nuevoEstado; c.FormaPago = cobro.FormaPago; c.FechaPago = cobro.FechaPago; }

                ActualizarResumen();
                dgv.InvalidateRow(e.RowIndex);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar cambio:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                Cargar(); // recargar si falla
            }
        }

        // ── Formato visual por estado ──────────────────────
        private void Dgv_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var estado = dgv.Rows[e.RowIndex].Cells["Estado"].Value?.ToString() ?? "";
            e.CellStyle.ForeColor = estado switch
            {
                "pagado"           => Color.FromArgb(39, 120, 60),
                "cancelado"        => Color.FromArgb(150, 150, 150),
                "reserva eliminada"=> Color.FromArgb(180, 80, 80),
                _                  => dgv.DefaultCellStyle.ForeColor
            };
            e.CellStyle.BackColor = estado switch
            {
                "pagado"           => Color.FromArgb(240, 255, 244),
                "reserva eliminada"=> Color.FromArgb(255, 243, 243),
                _                  => dgv.DefaultCellStyle.BackColor
            };
        }

        // ── Acciones ──────────────────────────────────────
        private void BtnPagar_Click(object? sender, EventArgs e)
        {
            var seleccionados = SeleccionadosPendientes();
            if (seleccionados.Count == 0)
            {
                MessageBox.Show("Selecciona al menos un cobro pendiente.",
                    "Sin selección", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var forma = PedirFormaPago();
            if (forma == null) return;

            PagarCobros(seleccionados, forma);
        }

        private void BtnPagarTodos_Click(object? sender, EventArgs e)
        {
            var pendientes = _cobros.Where(c => c.Estado == "pendiente").Select(c => c.Id).ToList();
            if (pendientes.Count == 0)
            {
                MessageBox.Show("No hay cobros pendientes en el período filtrado.",
                    "Sin pendientes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var profNombre = cmbProfesional.SelectedValue is int
                ? _profesionales.FirstOrDefault(p => p.Id == (int)cmbProfesional.SelectedValue)?.NombreCompleto ?? "todos"
                : "todos los profesionales";

            var total = pendientes.Count;
            var monto = _cobros.Where(c => c.Estado == "pendiente").Sum(c => c.Monto);

            var confirm = MessageBox.Show(
                $"Marcar {total} cobro(s) pendientes de {profNombre}\npor un total de $ {monto:N0} como pagados?",
                "Confirmar pago masivo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            var forma = PedirFormaPago();
            if (forma == null) return;

            PagarCobros(pendientes, forma);
        }

        private List<int> SeleccionadosPendientes()
        {
            var ids = new List<int>();
            foreach (DataGridViewRow row in dgv.SelectedRows)
            {
                if (row.Tag is int id)
                {
                    var c = _cobros.FirstOrDefault(x => x.Id == id);
                    if (c?.Estado == "pendiente") ids.Add(id);
                }
            }
            return ids;
        }

        private string? PedirFormaPago()
        {
            using var dlg = new FormSeleccionPago();
            return dlg.ShowDialog(this) == DialogResult.OK ? dlg.FormaPago : null;
        }

        private void PagarCobros(List<int> ids, string formaPago)
        {
            try
            {
                using var ctx = new CentroContext();
                var hoy = DateOnly.FromDateTime(DateTime.Today);

                foreach (var id in ids)
                {
                    var cobro = ctx.CobrosProfesional.Find(id);
                    if (cobro == null || cobro.Estado != "pendiente") continue;
                    cobro.Estado    = "pagado";
                    cobro.FechaPago = hoy;
                    cobro.FormaPago = formaPago;

                    // Guardar notas si se editaron en la grilla
                    var row = dgv.Rows.Cast<DataGridViewRow>()
                        .FirstOrDefault(r => r.Tag is int rid && rid == id);
                    if (row != null)
                        cobro.Notas = row.Cells["Notas"].Value?.ToString();
                }

                ctx.SaveChanges();
                Cargar();
                MessageBox.Show($"Se marcaron {ids.Count} cobro(s) como pagados.",
                    "Listo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar pago:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnLimpiar_Click(object? sender, EventArgs e)
        {
            cmbProfesional.SelectedIndex = 0;
            cmbEstado.SelectedIndex      = 0;
            dtpDesde.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpHasta.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month,
                DateTime.DaysInMonth(DateTime.Today.Year, DateTime.Today.Month));
            Cargar();
        }

        private CobroProfesional? CobroSeleccionado()
        {
            if (dgv.CurrentRow?.Tag is not int id) return null;
            return _cobros.FirstOrDefault(c => c.Id == id);
        }

        private void MenuAsignarPack_Click()
        {
            var cobro = CobroSeleccionado();
            if (cobro == null) return;

            using var dlg = new FormAsignarPack(cobro);
            if (dlg.ShowDialog(this) == DialogResult.OK)
                Cargar();
        }
    }

    // ── Diálogo asignación manual de pack ────────────────
    internal class FormAsignarPack : Form
    {
        private readonly CobroProfesional _cobro;
        private DataGridView dgv = null!;

        private static readonly Color CDark  = Color.FromArgb(27,  58,  75);
        private static readonly Color CMed   = Color.FromArgb(45,  90, 110);
        private static readonly Color CLight = Color.FromArgb(220, 242, 247);

        public FormAsignarPack(CobroProfesional cobro)
        {
            _cobro = cobro;
            BuildUI();
            CargarPacks();
        }

        private void BuildUI()
        {
            Text            = "Asignar sesión a Pack";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition   = FormStartPosition.CenterParent;
            MaximizeBox     = false; MinimizeBox = false;
            BackColor       = Color.White;
            Font            = new Font("Segoe UI", 9f);
            ClientSize      = new Size(580, 340);

            var header = new Panel { Dock = DockStyle.Top, Height = 48, BackColor = CDark };
            header.Controls.Add(new Label
            {
                Text = "Asignar sesión a Pack", Dock = DockStyle.Fill,
                ForeColor = Color.White, Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            });
            Controls.Add(header);

            var sesNec = _cobro.DuracionMinutos / 60m;
            var lblInfo = new Label
            {
                Text = $"Sesión de {AppConfig.FormatDuracion(_cobro.DuracionMinutos)}  ·  Necesita {sesNec:0.##} h de pack",
                Left = 12, Top = 60, Width = 556, Height = 24,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold), ForeColor = CDark
            };
            Controls.Add(lblInfo);

            dgv = new DataGridView
            {
                Left = 12, Top = 90, Width = 556, Height = 180,
                ReadOnly = true, AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false, RowHeadersVisible = false,
                BackgroundColor = Color.White, BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 9f), ColumnHeadersHeight = 30,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgv.ColumnHeadersDefaultCellStyle.BackColor = CMed;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font      = new Font("Segoe UI", 9f, FontStyle.Bold);
            dgv.EnableHeadersVisualStyles = false;
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colId",       HeaderText = "#",              FillWeight = 8  });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colFecha",    HeaderText = "F. Compra",      FillWeight = 18 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colTotal",    HeaderText = "Ses. Total",     FillWeight = 18 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colUsadas",   HeaderText = "Ses. Usadas",    FillWeight = 18 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colDisp",     HeaderText = "Ses. Disponibles", FillWeight = 22 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colNotas",    HeaderText = "Notas",          FillWeight = 36 });
            Controls.Add(dgv);

            var btnOk = new Button
            {
                Text = "✔  Asignar", Left = 340, Top = 286, Width = 110, Height = 34,
                BackColor = Color.FromArgb(58, 150, 170), ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };
            btnOk.FlatAppearance.BorderSize = 0;
            btnOk.Click += BtnOk_Click;
            Controls.Add(btnOk);

            var btnCancelar = new Button
            {
                Text = "Cancelar", Left = 460, Top = 286, Width = 108, Height = 34,
                BackColor = Color.FromArgb(200, 200, 200),
                FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5f)
            };
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
            Controls.Add(btnCancelar);
        }

        private void CargarPacks()
        {
            var sesNec = _cobro.DuracionMinutos / 60m;
            using var ctx = new CentroContext();
            var packs = ctx.PacksBox
                .Where(p => p.ProfesionalId == _cobro.ProfesionalId
                         && p.Estado == "en uso"
                         && (p.SesionesTotal - p.SesionesUsadas) >= sesNec)
                .OrderByDescending(p => p.FechaCompra)
                .ToList();

            dgv.Rows.Clear();
            foreach (var p in packs)
            {
                var row = dgv.Rows[dgv.Rows.Add(
                    p.Id,
                    p.FechaCompra.ToString("dd/MM/yyyy"),
                    $"{p.SesionesTotal:0.##} h",
                    $"{p.SesionesUsadas:0.##} h",
                    $"{p.SesionesRestantes:0.##} h",
                    p.Notas ?? ""
                )];
                row.Tag = p.Id;
                row.DefaultCellStyle.BackColor = Color.FromArgb(232, 255, 240);
            }

            if (packs.Count == 0)
            {
                var lbl = new Label
                {
                    Text = "No hay packs disponibles con sesiones suficientes para este profesional.",
                    Left = 12, Top = 92, Width = 556, Height = 40,
                    ForeColor = Color.FromArgb(183, 28, 28),
                    Font = new Font("Segoe UI", 9f, FontStyle.Italic)
                };
                Controls.Add(lbl);
            }
        }

        private void BtnOk_Click(object? sender, EventArgs e)
        {
            if (dgv.SelectedRows.Count == 0 || dgv.SelectedRows[0].Tag is not int packId)
            {
                MessageBox.Show("Selecciona un pack.", "Sin selección",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using var ctx = new CentroContext();
                ctx.Database.ExecuteSqlRaw(
                    "CALL sp_asignar_sesion_pack({0}, {1})", _cobro.Id, packId);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al asignar:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    // ── Diálogo selección forma de pago ───────────────────
    internal class FormSeleccionPago : Form
    {
        public string FormaPago { get; private set; } = "efectivo";

        public FormSeleccionPago()
        {
            Text            = "Forma de Pago";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition   = FormStartPosition.CenterParent;
            MaximizeBox     = false; MinimizeBox = false;
            Size            = new Size(280, 155);
            BackColor       = Color.White;

            Controls.Add(new Label
            {
                Text = "Selecciona la forma de pago:", Left = 16, Top = 16,
                AutoSize = true, Font = new Font("Segoe UI", 9.5f)
            });

            var cmb = new ComboBox
            {
                Left = 16, Top = 42, Width = 230,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10f)
            };
            foreach (var m in AppConfig.MetodosPago)
                cmb.Items.Add(m.Codigo);
            if (cmb.Items.Count > 0) cmb.SelectedIndex = 0;
            Controls.Add(cmb);

            var btnOk = new Button
            {
                Text = "Aceptar", Left = 68, Top = 82, Width = 85, Height = 30,
                BackColor = Color.FromArgb(58, 150, 170), ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, DialogResult = DialogResult.OK
            };
            btnOk.FlatAppearance.BorderSize = 0;
            btnOk.Click += (_, _) => { FormaPago = cmb.SelectedItem!.ToString()!; };
            Controls.Add(btnOk);

            var btnCance = new Button
            {
                Text = "Cancelar", Left = 162, Top = 82, Width = 85, Height = 30,
                BackColor = Color.FromArgb(200, 200, 200),
                FlatStyle = FlatStyle.Flat, DialogResult = DialogResult.Cancel
            };
            btnCance.FlatAppearance.BorderSize = 0;
            Controls.Add(btnCance);

            AcceptButton = btnOk;
            CancelButton = btnCance;
        }
    }
}
