using CentroTerapeutico.Data;
using CentroTerapeutico.Models;

namespace CentroTerapeutico
{
    public class FormPaciente : Form
    {
        // ── Controles ──────────────────────────────────────
        private TextBox        txtRut          = null!;
        private TextBox        txtNombre       = null!;
        private DateTimePicker dtpNacimiento   = null!;
        private CheckBox       chkSinFecha     = null!;
        private TextBox        txtEdad         = null!;
        private TextBox        txtDireccion    = null!;
        private TextBox        txtPrevision    = null!;
        private TextBox        txtTelefono     = null!;
        private TextBox        txtCorreo       = null!;
        private TextBox        txtTutor        = null!;
        private TextBox        txtMotivo       = null!;
        private Button         btnGuardar      = null!;
        private Button         btnCancelar     = null!;

        public Paciente PacienteGuardado { get; private set; } = null!;

        public FormPaciente(string _ = "")
        {
            BuildUI();
        }

        // Constructor para editar un paciente existente
        public FormPaciente(Paciente paciente) : this()
        {
            Text = "Editar Paciente";
            CargarPaciente(paciente);
            PacienteGuardado = paciente;
        }

        private void BuildUI()
        {
            Text            = "Registro de Paciente";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition   = FormStartPosition.CenterParent;
            MaximizeBox     = false;
            MinimizeBox     = false;
            Size            = new Size(460, 560);
            BackColor       = Color.White;

            // ── Encabezado ──────────────────────────────────
            var header = new Panel
            {
                Dock      = DockStyle.Top,
                Height    = 48,
                BackColor = Color.FromArgb(33, 33, 33)
            };
            var lblTitulo = new Label
            {
                Text      = "Ficha de Paciente",
                Dock      = DockStyle.Fill,
                ForeColor = Color.White,
                Font      = new Font("Segoe UI", 12f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };
            header.Controls.Add(lblTitulo);
            Controls.Add(header);

            // ── Campos ──────────────────────────────────────
            var panel = new Panel { Left = 0, Top = 48, Width = 460, Height = 460 };
            Controls.Add(panel);

            int y = 16;
            const int labelW = 120, inputX = 140, inputW = 290, gap = 36;

            TextBox AddField(string label, ref int top, bool multiline = false)
            {
                panel.Controls.Add(new Label
                {
                    Text      = label,
                    Left      = 12, Top = top + 2,
                    Width     = labelW,
                    TextAlign = ContentAlignment.MiddleRight,
                    Font      = new Font("Segoe UI", 9f)
                });
                var tb = new TextBox
                {
                    Left      = inputX, Top = top,
                    Width     = inputW,
                    Height    = multiline ? 56 : 24,
                    Multiline = multiline
                };
                if (multiline) tb.ScrollBars = ScrollBars.Vertical;
                panel.Controls.Add(tb);
                top += multiline ? 64 : gap;
                return tb;
            }

            // RUT  (opcional)
            txtRut = AddField("RUT", ref y);
            txtRut.Leave += TxtRut_Leave;
            txtRut.CharacterCasing = CharacterCasing.Upper;

            // Nombre
            txtNombre = AddField("Nombre completo *", ref y);

            // Fecha nacimiento
            panel.Controls.Add(new Label
            {
                Text      = "F. Nacimiento:",
                Left      = 12, Top = y + 2, Width = labelW,
                TextAlign = ContentAlignment.MiddleRight,
                Font      = new Font("Segoe UI", 9f)
            });
            dtpNacimiento = new DateTimePicker
            {
                Left   = inputX, Top = y, Width = 150,
                Format = DateTimePickerFormat.Short,
                Value  = DateTime.Today.AddYears(-20)
            };
            dtpNacimiento.ValueChanged += (_, _) => ActualizarEdad();
            panel.Controls.Add(dtpNacimiento);

            chkSinFecha = new CheckBox
            {
                Text  = "No especificada",
                Left  = inputX + 158, Top = y + 2,
                Width = 130,
                Font  = new Font("Segoe UI", 8.5f)
            };
            chkSinFecha.CheckedChanged += (_, _) =>
            {
                dtpNacimiento.Enabled = !chkSinFecha.Checked;
                if (chkSinFecha.Checked) txtEdad.Text = "";
            };
            panel.Controls.Add(chkSinFecha);
            y += gap;

            // Edad
            panel.Controls.Add(new Label
            {
                Text      = "Edad:",
                Left      = 12, Top = y + 2, Width = labelW,
                TextAlign = ContentAlignment.MiddleRight,
                Font      = new Font("Segoe UI", 9f)
            });
            txtEdad = new TextBox { Left = inputX, Top = y, Width = 70 };
            panel.Controls.Add(txtEdad);
            y += gap;

            // Resto de campos
            txtDireccion = AddField("Dirección:", ref y);
            txtPrevision = AddField("Previsión:", ref y);
            txtTelefono  = AddField("Teléfono:", ref y);
            txtCorreo    = AddField("Correo:", ref y);
            txtTutor     = AddField("Tutor / Apoderado:", ref y);
            txtMotivo    = AddField("Motivo consulta:", ref y, multiline: true);

            // ── Botones ─────────────────────────────────────
            btnGuardar = new Button
            {
                Text      = "💾  Guardar",
                Left      = inputX, Top = y, Width = 120, Height = 34,
                BackColor = Color.FromArgb(46, 125, 50),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font      = new Font("Segoe UI", 9.5f)
            };
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.Click += BtnGuardar_Click;
            panel.Controls.Add(btnGuardar);

            btnCancelar = new Button
            {
                Text      = "Cancelar",
                Left      = inputX + 130, Top = y, Width = 100, Height = 34,
                BackColor = Color.FromArgb(200, 200, 200),
                FlatStyle = FlatStyle.Flat,
                Font      = new Font("Segoe UI", 9.5f)
            };
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
            panel.Controls.Add(btnCancelar);

            // Ajustar altura del formulario al contenido
            ClientSize = new Size(460, 48 + y + 50);
        }

        // ── Lógica ────────────────────────────────────────
        private void TxtRut_Leave(object? sender, EventArgs e)
        {
            // Formateo básico: si ingresaron solo números, no formateamos
            // Solo validamos que no esté vacío al guardar
        }

        private void ActualizarEdad()
        {
            if (chkSinFecha.Checked) return;
            var hoy  = DateTime.Today;
            var nac  = dtpNacimiento.Value;
            var edad = hoy.Year - nac.Year;
            if (nac.Date > hoy.AddYears(-edad)) edad--;
            txtEdad.Text = edad >= 0 ? edad.ToString() + " años" : "";
        }

        private void CargarPaciente(Paciente p)
        {
            txtRut.Text    = p.Rut ?? "";
            txtNombre.Text = p.NombreCompleto;
            txtEdad.Text   = p.Edad ?? "";

            if (p.FechaNacimiento.HasValue)
                dtpNacimiento.Value = p.FechaNacimiento.Value.ToDateTime(TimeOnly.MinValue);
            else
                chkSinFecha.Checked = true;

            txtDireccion.Text = p.Direccion  ?? "";
            txtPrevision.Text = p.Prevision  ?? "";
            txtTelefono.Text  = p.Telefono   ?? "";
            txtCorreo.Text    = p.Correo     ?? "";
            txtTutor.Text     = p.Tutor      ?? "";
            txtMotivo.Text    = p.MotivoConsulta ?? "";
        }

        private void BtnGuardar_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre del paciente es obligatorio.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return;
            }

            try
            {
                using var ctx = new CentroContext();

                bool esNuevo = PacienteGuardado == null || PacienteGuardado.Id == 0;
                var pac = esNuevo ? new Paciente() : ctx.Pacientes.Find(PacienteGuardado.Id)!;

                pac.Rut            = txtRut.Text.Trim().NullIfEmpty();
                pac.NombreCompleto = txtNombre.Text.Trim();
                pac.FechaNacimiento = chkSinFecha.Checked
                    ? null
                    : DateOnly.FromDateTime(dtpNacimiento.Value);
                pac.Edad           = txtEdad.Text.Trim().NullIfEmpty();
                pac.Direccion      = txtDireccion.Text.Trim().NullIfEmpty();
                pac.Prevision      = txtPrevision.Text.Trim().NullIfEmpty();
                pac.Telefono       = txtTelefono.Text.Trim().NullIfEmpty();
                pac.Correo         = txtCorreo.Text.Trim().NullIfEmpty();
                pac.Tutor          = txtTutor.Text.Trim().NullIfEmpty();
                pac.MotivoConsulta = txtMotivo.Text.Trim().NullIfEmpty();

                if (esNuevo)
                    ctx.Pacientes.Add(pac);
                else
                    ctx.Pacientes.Update(pac);

                ctx.SaveChanges();
                PacienteGuardado = pac;
                DialogResult     = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
