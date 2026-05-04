using CentroTerapeutico.Data;
using CentroTerapeutico.Models;
using Microsoft.EntityFrameworkCore;

namespace CentroTerapeutico
{
    public class FormServiciosProfesional : Form
    {
        private static readonly Color CDark   = Color.FromArgb(27,  58,  75);
        private static readonly Color CCyan   = Color.FromArgb(58,  150, 170);
        private static readonly Color CLight  = Color.FromArgb(220, 242, 247);
        private static readonly Color CPurple = Color.FromArgb(114, 96,  168);

        private ComboBox              cmbProfesional = null!;
        private DataGridView          dgv            = null!;
        private List<Profesional>     _profesionales = new();
        private List<ServicioProfesional> _servicios = new();

        public FormServiciosProfesional()
        {
            Text            = "Servicios Profesional";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition   = FormStartPosition.CenterParent;
            MaximizeBox     = false;
            MinimizeBox     = false;
            BackColor       = Color.FromArgb(245, 248, 250);
            Font            = new Font("Segoe UI", 9f);
            ClientSize      = new Size(900, 620);

            BuildUI();
            CargarProfesionales();
        }

        private void BuildUI()
        {
            // ── Header ──────────────────────────────────────
            var header = new Panel { Dock = DockStyle.Top, Height = 48, BackColor = CDark };
            header.Controls.Add(new Label
            {
                Text = "📋  Servicios Profesional", Dock = DockStyle.Fill,
                ForeColor = Color.White, Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            });
            Controls.Add(header);

            // ── Barra superior ───────────────────────────────
            var pTop = new Panel { Dock = DockStyle.Top, Height = 48, BackColor = CLight, Padding = new Padding(8, 8, 8, 0) };

            pTop.Controls.Add(new Label { Text = "Profesional:", Left = 8, Top = 14, AutoSize = true, Font = new Font("Segoe UI", 9f), ForeColor = CDark });

            cmbProfesional = new ComboBox { Left = 92, Top = 11, Width = 260, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9f) };
            cmbProfesional.SelectedIndexChanged += (_, _) => CargarServicios();
            pTop.Controls.Add(cmbProfesional);

            var btnNuevo = new Button
            {
                Text = "➕  Nuevo Servicio", Left = 370, Top = 9, Width = 150, Height = 30,
                BackColor = CCyan, ForeColor = Color.White, FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold)
            };
            btnNuevo.FlatAppearance.BorderSize = 0;
            btnNuevo.Click += BtnNuevo_Click;
            pTop.Controls.Add(btnNuevo);

            Controls.Add(pTop);

            // ── Grid ─────────────────────────────────────────
            dgv = new DataGridView
            {
                Dock                  = DockStyle.Fill,
                AutoGenerateColumns   = false,
                AllowUserToAddRows    = false,
                AllowUserToDeleteRows = false,
                ReadOnly              = true,
                SelectionMode         = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect           = false,
                RowHeadersVisible     = false,
                BackgroundColor       = Color.White,
                BorderStyle           = BorderStyle.None,
                ColumnHeadersHeight   = 32,
                Font                  = new Font("Segoe UI", 9f),
                AutoSizeColumnsMode   = DataGridViewAutoSizeColumnsMode.None,
                RowTemplate           = { Height = 28 }
            };
            dgv.ColumnHeadersDefaultCellStyle.BackColor  = CDark;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor  = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font       = new Font("Segoe UI", 9f, FontStyle.Bold);
            dgv.EnableHeadersVisualStyles                 = false;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 250, 252);

            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "ColId",          HeaderText = "ID",           Width = 50,  DataPropertyName = "Id" });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "ColDesc",         HeaderText = "Descripción",  Width = 380, DataPropertyName = "Descripcion" });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "ColPrecio",       HeaderText = "Precio ($)",   Width = 110, DataPropertyName = "Precio",    DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "N0" } });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "ColNotas",        HeaderText = "Notas",        Width = 180, DataPropertyName = "Notas" });
            dgv.Columns.Add(new DataGridViewCheckBoxColumn { Name = "ColActivo",      HeaderText = "Activo",       Width = 60,  DataPropertyName = "Activo", DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter } });

            dgv.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) EditarServicio(_servicios[e.RowIndex]); };
            Controls.Add(dgv);

            // ── Barra inferior ────────────────────────────────
            var pBottom = new Panel { Dock = DockStyle.Bottom, Height = 44, BackColor = CLight };

            var btnEditar = new Button
            {
                Text = "✏  Editar", Left = 8, Top = 7, Width = 120, Height = 30,
                BackColor = CCyan, ForeColor = Color.White, FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold)
            };
            btnEditar.FlatAppearance.BorderSize = 0;
            btnEditar.Click += (_, _) => { if (dgv.CurrentRow != null) EditarServicio(_servicios[dgv.CurrentRow.Index]); };
            pBottom.Controls.Add(btnEditar);

            var btnEliminar = new Button
            {
                Text = "🗑  Eliminar", Left = 136, Top = 7, Width = 120, Height = 30,
                BackColor = Color.FromArgb(183, 28, 28), ForeColor = Color.White, FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold)
            };
            btnEliminar.FlatAppearance.BorderSize = 0;
            btnEliminar.Click += BtnEliminar_Click;
            pBottom.Controls.Add(btnEliminar);

            var btnCerrar = new Button
            {
                Text = "Cerrar", Left = 272, Top = 7, Width = 100, Height = 30,
                BackColor = Color.FromArgb(180, 180, 180), ForeColor = Color.FromArgb(40, 40, 40),
                FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9f)
            };
            btnCerrar.FlatAppearance.BorderSize = 0;
            btnCerrar.Click += (_, _) => Close();
            pBottom.Controls.Add(btnCerrar);

            Controls.Add(pBottom);
        }

        private void CargarProfesionales()
        {
            using var ctx = new CentroContext();
            _profesionales = ctx.Profesionales.Where(p => p.Activo).OrderBy(p => p.NombreCompleto).ToList();
            cmbProfesional.DataSource    = _profesionales;
            cmbProfesional.DisplayMember = "NombreCompleto";
            cmbProfesional.ValueMember   = "Id";
        }

        private void CargarServicios()
        {
            if (cmbProfesional.SelectedValue is not int profId) return;
            using var ctx = new CentroContext();
            _servicios = ctx.ServiciosProfesional
                .Where(s => s.ProfesionalId == profId)
                .OrderBy(s => s.Id)
                .ToList();
            dgv.DataSource = null;
            dgv.DataSource = _servicios;
        }

        private void BtnNuevo_Click(object? sender, EventArgs e)
        {
            if (cmbProfesional.SelectedValue is not int profId) return;
            var nuevo = new ServicioProfesional { ProfesionalId = profId, Activo = true };
            using var form = new FormEditarServicio(nuevo, _profesionales);
            if (form.ShowDialog(this) == DialogResult.OK) CargarServicios();
        }

        private void EditarServicio(ServicioProfesional s)
        {
            using var form = new FormEditarServicio(s, _profesionales);
            if (form.ShowDialog(this) == DialogResult.OK) CargarServicios();
        }

        private void BtnEliminar_Click(object? sender, EventArgs e)
        {
            if (dgv.CurrentRow == null) return;
            var s = _servicios[dgv.CurrentRow.Index];
            var res = MessageBox.Show(
                $"¿Eliminar el servicio:\n\"{s.Descripcion.Substring(0, Math.Min(60, s.Descripcion.Length))}...\"?",
                "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (res != DialogResult.Yes) return;
            using var ctx = new CentroContext();
            ctx.ServiciosProfesional.Remove(ctx.ServiciosProfesional.Find(s.Id)!);
            ctx.SaveChanges();
            CargarServicios();
        }
    }

    // ════════════════════════════════════════════════════════
    //  Formulario de edición / creación
    // ════════════════════════════════════════════════════════
    public class FormEditarServicio : Form
    {
        private static readonly Color CDark  = Color.FromArgb(27,  58,  75);
        private static readonly Color CCyan  = Color.FromArgb(58,  150, 170);
        private static readonly Color CLight = Color.FromArgb(220, 242, 247);

        private readonly ServicioProfesional _s;
        private readonly List<Profesional>   _profesionales;

        private ComboBox      cmbProfesional  = null!;
        private RichTextBox   txtDescripcion  = null!;
        private NumericUpDown nudPrecio       = null!;
        private TextBox       txtNotas        = null!;
        private CheckBox      chkActivo       = null!;

        public FormEditarServicio(ServicioProfesional s, List<Profesional> profesionales)
        {
            _s = s;
            using var ctx = new CentroContext();
            _profesionales = ctx.Profesionales
                .Where(p => p.Activo || p.Id == s.ProfesionalId)
                .OrderBy(p => p.NombreCompleto)
                .ToList();

            Text            = s.Id == 0 ? "Nuevo Servicio" : "Editar Servicio";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition   = FormStartPosition.CenterParent;
            MaximizeBox     = false;
            MinimizeBox     = false;
            BackColor       = Color.FromArgb(245, 248, 250);
            Font            = new Font("Segoe UI", 9f);
            ClientSize      = new Size(620, 430);

            BuildUI();
            CargarDatos();
        }

        private void BuildUI()
        {
            var header = new Panel { Dock = DockStyle.Top, Height = 44, BackColor = CDark };
            header.Controls.Add(new Label
            {
                Text = Text, Dock = DockStyle.Fill, ForeColor = Color.White,
                Font = new Font("Segoe UI", 11f, FontStyle.Bold), TextAlign = ContentAlignment.MiddleCenter
            });

            var pForm = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20, 12, 20, 0), BackColor = Color.White };

            const int LW = 130; const int FX = 144; const int FW = 440;
            int y = 10;

            void AddLabel(string t, int top) => pForm.Controls.Add(new Label
            {
                Text = t, Left = 0, Top = top + 3, Width = LW, Height = 22,
                TextAlign = ContentAlignment.MiddleRight, Font = new Font("Segoe UI", 9f), ForeColor = CDark
            });

            // Profesional
            AddLabel("Profesional:", y);
            cmbProfesional = new ComboBox { Left = FX, Top = y, Width = FW, DropDownStyle = ComboBoxStyle.DropDownList };
            foreach (var p in _profesionales) cmbProfesional.Items.Add(p.NombreCompleto);
            pForm.Controls.Add(cmbProfesional); y += 34;

            // Descripción
            AddLabel("Descripción:", y);
            txtDescripcion = new RichTextBox { Left = FX, Top = y, Width = FW, Height = 90, ScrollBars = RichTextBoxScrollBars.Vertical, Font = new Font("Segoe UI", 9f), BorderStyle = BorderStyle.FixedSingle };
            pForm.Controls.Add(txtDescripcion); y += 100;

            // Precio
            AddLabel("Precio ($):", y);
            nudPrecio = new NumericUpDown { Left = FX, Top = y, Width = 140, Maximum = 9999999, ThousandsSeparator = true };
            pForm.Controls.Add(nudPrecio); y += 34;

            // Notas
            AddLabel("Notas:", y);
            txtNotas = new TextBox { Left = FX, Top = y, Width = FW };
            pForm.Controls.Add(txtNotas); y += 34;

            // Activo
            chkActivo = new CheckBox { Text = "Activo", Left = FX, Top = y, Width = 100, Checked = true };
            pForm.Controls.Add(chkActivo); y += 30;

            // Botones
            var pBottom = new Panel { Dock = DockStyle.Bottom, Height = 52, BackColor = CLight };

            var btnGuardar = new Button
            {
                Text = "💾  Guardar", Left = 10, Top = 10, Width = 140, Height = 32,
                BackColor = CCyan, ForeColor = Color.White, FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.Click += BtnGuardar_Click;
            pBottom.Controls.Add(btnGuardar);

            var btnCancelar = new Button
            {
                Text = "Cancelar", Left = 158, Top = 10, Width = 110, Height = 32,
                BackColor = Color.FromArgb(180, 180, 180), ForeColor = Color.FromArgb(40, 40, 40),
                FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5f)
            };
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
            pBottom.Controls.Add(btnCancelar);

            // Fill primero, luego Bottom y Top
            Controls.Add(pForm);
            Controls.Add(pBottom);
            Controls.Add(header);
        }

        private void CargarDatos()
        {
            var idxPro = _profesionales.FindIndex(p => p.Id == _s.ProfesionalId);
            if (idxPro >= 0) cmbProfesional.SelectedIndex = idxPro;

            txtDescripcion.Text = _s.Descripcion;
            nudPrecio.Value     = _s.Precio ?? 0;
            txtNotas.Text       = _s.Notas ?? "";
            chkActivo.Checked   = _s.Activo;
        }

        private void BtnGuardar_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDescripcion.Text))
            {
                MessageBox.Show("La descripción es obligatoria.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDescripcion.Focus();
                return;
            }
            if (cmbProfesional.SelectedIndex < 0 || cmbProfesional.SelectedIndex >= _profesionales.Count)
            {
                MessageBox.Show("Debe seleccionar un profesional.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbProfesional.Focus();
                return;
            }

            var profId = _profesionales[cmbProfesional.SelectedIndex].Id;
            var precio = nudPrecio.Value > 0 ? (int?)((int)nudPrecio.Value) : null;

            using var ctx = new CentroContext();
            if (_s.Id == 0)
            {
                var nuevo = new ServicioProfesional
                {
                    ProfesionalId   = profId,
                    Descripcion     = txtDescripcion.Text.Trim(),
                    Precio          = precio,
                    PrecioPrimera   = precio,
                    Notas           = txtNotas.Text.Trim().NullIfEmpty(),
                    Activo          = chkActivo.Checked
                };
                ctx.ServiciosProfesional.Add(nuevo);
            }
            else
            {
                var s = ctx.ServiciosProfesional.Find(_s.Id)!;
                s.ProfesionalId = profId;
                s.Descripcion   = txtDescripcion.Text.Trim();
                s.Precio        = precio;
                s.PrecioPrimera = precio;
                s.Notas         = txtNotas.Text.Trim().NullIfEmpty();
                s.Activo        = chkActivo.Checked;
            }

            ctx.SaveChanges();
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
