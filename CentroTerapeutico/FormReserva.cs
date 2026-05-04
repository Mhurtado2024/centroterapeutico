using CentroTerapeutico.Data;
using CentroTerapeutico.Models;
using Microsoft.EntityFrameworkCore;

namespace CentroTerapeutico
{
    public class FormReserva : Form
    {
        // ── Sección búsqueda de paciente ───────────────────
        private TextBox    txtBuscar        = null!;
        private Button     btnBuscar        = null!;
        private ListBox    lstResultados    = null!;
        private Label      lblSinResultados = null!;
        private TextBox    txtPaciente      = null!;
        private TextBox    txtRut           = null!;
        private TextBox    txtFechaNac      = null!;
        private TextBox    txtEdad          = null!;
        private TextBox    txtDireccion     = null!;
        private TextBox    txtTelefono      = null!;
        private TextBox    txtCorreo        = null!;
        private TextBox    txtTutor         = null!;
        private TextBox    txtMotivo        = null!;
        private Button     btnVerPaciente      = null!;
        private Button     btnEliminarPaciente = null!;
        private Button     btnHistorialPaciente = null!;
        private Button     btnNuevoPaciente    = null!;

        private ToolTip        toolTip1        = new ToolTip();

        // ── Sección reserva ────────────────────────────────
        private ComboBox       cmbBox          = null!;
        private DateTimePicker dtpFecha        = null!;
        private ComboBox       cmbDuracion     = null!;
        private ComboBox       cmbEspecialidad = null!;
        private ComboBox       cmbProfesional  = null!;
        private ComboBox       cmbConfirmacion = null!;
        private NumericUpDown  nudAbono       = null!;
        private ComboBox       cmbEstado      = null!;
        private ComboBox       cmbPagoProfesional = null!;
        private Button         btnGuardar     = null!;
        private Button         btnCancelar    = null!;

        // ── Panel de horarios ──────────────────────────────
        private FlowLayoutPanel _flowSlots        = null!;
        private Label           _lblSlotInfo      = null!;
        private Button          _btnMediasHoras   = null!;
        private readonly HashSet<TimeOnly> _horasSeleccionadas = new();
        private bool            _mostrarMediasHoras = false;

        // ── Estado interno ─────────────────────────────────
        private int?           _pacienteId         = null;
        private List<Paciente> _resultadosBusqueda = new();

        public Reserva   Reserva      { get; private set; }
        public DateOnly  FechaGuardada { get; private set; }

        private readonly List<Box>         _boxes;
        private readonly List<Profesional> _profesionales;
        private readonly List<Especialidad> _especialidades;

        private readonly List<TimeOnly> Slots = AppConfig.GenerarSlots();

        // ── Constructores ──────────────────────────────────
        public FormReserva(DateOnly fecha, TimeOnly hora, int boxId)
            : this((Reserva?)null)
        {
            cmbBox.SelectedValue = boxId;
            dtpFecha.Value       = fecha.ToDateTime(hora);
            SeleccionarSlot(hora);
        }

        public void PreFijarFecha(DateOnly fecha)
        {
            dtpFecha.Value = fecha.ToDateTime(new TimeOnly(9, 0));
        }

        public void PreFijarBox(int boxId)
        {
            cmbBox.SelectedValue = boxId;
        }

        public void PreFijarHora(TimeOnly hora)
        {
            SeleccionarSlot(hora);
        }

        public FormReserva(Reserva? reservaExistente)
        {
            using var ctx   = new CentroContext();
            _boxes          = ctx.Boxes.Where(b => b.Activo).OrderBy(b => b.Id).ToList();
            _especialidades = ctx.Especialidades.Where(e => e.Activo).OrderBy(e => e.Nombre).ToList();
            _profesionales  = ctx.Profesionales.Where(p => p.Activo)
                                .Include(p => p.Especialidades)
                                .OrderBy(p => p.NombreCompleto).ToList();

            Reserva = reservaExistente ?? new Reserva
            {
                FechaAtencion = DateOnly.FromDateTime(DateTime.Today),
                EstadoBono    = AppConfig.EstadosBono.FirstOrDefault()?.Codigo ?? "pendiente"
            };

            BuildUI();
            CargarCombos();

            if (reservaExistente != null)
                CargarDesdeReserva(reservaExistente);
        }

        // ── Construcción de UI ─────────────────────────────
        private void BuildUI()
        {
            Text            = Reserva.Id == 0 ? "Nueva Reserva" : "Editar Reserva";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition   = FormStartPosition.CenterParent;
            MaximizeBox     = false;
            MinimizeBox     = false;
            BackColor       = Color.FromArgb(245, 248, 250);
            Font            = new Font("Segoe UI", 9f);

            // ── Dimensiones (3 columnas lado a lado) ─────────
            const int C_PAC     = 360;   // columna paciente
            const int C_DET     = 346;   // columna detalle
            const int C_SLOTS   = 272;   // columna horarios
            const int HEADER_H  = 48;
            const int CONTENT_H = 510;   // alto del contenido

            var cDark   = Color.FromArgb(27,  58,  75);
            var cMed    = Color.FromArgb(45,  90,  110);
            var cCyan   = Color.FromArgb(58,  150, 170);
            var cLight  = Color.FromArgb(220, 242, 247);
            var cPurple = Color.FromArgb(114, 96,  168);

            // ── Header ──────────────────────────────────────
            var header = new Panel { Dock = DockStyle.Top, Height = HEADER_H, BackColor = cDark };
            header.Controls.Add(new Label
            {
                Text      = Reserva.Id == 0 ? "Nueva Reserva" : "Editar Reserva",
                Dock      = DockStyle.Fill,
                ForeColor = Color.White,
                Font      = new Font("Segoe UI", 12f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            });
            Controls.Add(header);

            // ════════════════════════════════════════════════
            // ── Columna PACIENTE (izquierda) ─────────────────
            // ════════════════════════════════════════════════
            var pp = new Panel
            {
                Left = 0, Top = HEADER_H,
                Width = C_PAC, Height = CONTENT_H,
                BackColor = cLight
            };
            Controls.Add(pp);

            const int LX = 6; const int LW = 84; const int FX = 94; const int FW = 258;

            Label Lp(string t, int y2)
            {
                var l = new Label
                {
                    Text = t, Left = LX, Top = y2 + 3, Width = LW, Height = 22,
                    TextAlign = ContentAlignment.MiddleRight,
                    Font = new Font("Segoe UI", 8.5f), ForeColor = cDark
                };
                pp.Controls.Add(l);
                return l;
            }
            TextBox Tp(int x, int y2, int w, bool multi = false)
            {
                var tb = new TextBox
                {
                    Left = x, Top = y2, Width = w, ReadOnly = true,
                    BackColor = Color.FromArgb(200, 236, 244),
                    BorderStyle = BorderStyle.FixedSingle,
                    Font = new Font("Segoe UI", 9f), Multiline = multi
                };
                if (multi) tb.Height = 52;
                pp.Controls.Add(tb);
                return tb;
            }

            // Header strip paciente
            var lblSecPac = new Panel { Left = 0, Top = 0, Width = C_PAC, Height = 28, BackColor = Color.FromArgb(190, 228, 238) };
            lblSecPac.Controls.Add(new Label { Text = "👤  PACIENTE", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = cDark, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(8, 0, 0, 0) });
            pp.Controls.Add(lblSecPac);

            // Buscar
            pp.Controls.Add(new Label { Text = "Buscar:", Left = LX, Top = 38, Width = LW, Height = 22, TextAlign = ContentAlignment.MiddleRight, Font = new Font("Segoe UI", 9f), ForeColor = cDark });
            txtBuscar = new TextBox { Left = FX, Top = 36, Width = 160, Font = new Font("Segoe UI", 9.5f), PlaceholderText = "Nombre del paciente..." };
            txtBuscar.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; BuscarPorNombre(); } };
            pp.Controls.Add(txtBuscar);

            btnBuscar = new Button { Text = "🔍 Buscar", Left = FX + 164, Top = 34, Width = 90, Height = 28, BackColor = cCyan, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 8.5f) };
            btnBuscar.FlatAppearance.BorderSize = 0;
            btnBuscar.Click += (_, _) => BuscarPorNombre();
            pp.Controls.Add(btnBuscar);

            btnNuevoPaciente = new Button { Text = "➕  Nuevo Paciente", Left = FX, Top = 68, Width = FW, Height = 36, BackColor = cPurple, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10f, FontStyle.Bold) };
            btnNuevoPaciente.FlatAppearance.BorderSize = 0;
            btnNuevoPaciente.Click += BtnNuevoPaciente_Click;
            pp.Controls.Add(btnNuevoPaciente);

            lstResultados = new ListBox { Left = FX, Top = 108, Width = FW, Height = 54, Font = new Font("Segoe UI", 9f), Visible = false, BorderStyle = BorderStyle.FixedSingle, SelectionMode = SelectionMode.One, ItemHeight = 20 };
            lstResultados.DoubleClick          += LstResultados_DoubleClick;
            lstResultados.SelectedIndexChanged += LstResultados_SelectedIndexChanged;
            pp.Controls.Add(lstResultados);

            lblSinResultados = new Label { Text = "Sin resultados.", Left = FX, Top = 110, Width = FW, Height = 34, ForeColor = Color.FromArgb(183, 28, 28), Font = new Font("Segoe UI", 8.5f, FontStyle.Italic), Visible = false };
            pp.Controls.Add(lblSinResultados);

            // Separador datos paciente
            var sepDatos = new Panel { Left = 8, Top = 170, Width = C_PAC - 16, Height = 20, BackColor = Color.FromArgb(175, 218, 230) };
            sepDatos.Controls.Add(new Label { Text = "Datos del paciente", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 7.5f, FontStyle.Bold), ForeColor = cDark, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(6, 0, 0, 0) });
            pp.Controls.Add(sepDatos);

            // Nombre
            Lp("Nombre:", 196);
            txtPaciente = new TextBox { Left = FX, Top = 196, Width = FW, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), ReadOnly = true, BackColor = Color.FromArgb(200, 236, 244), BorderStyle = BorderStyle.FixedSingle };
            pp.Controls.Add(txtPaciente);

            // RUT | F.Nac (muestra fecha + edad)
            Lp("RUT:", 228);
            txtRut = Tp(FX, 228, 98);
            pp.Controls.Add(new Label { Text = "F.Nac:", Left = FX + 102, Top = 231, Width = 46, Height = 20, TextAlign = ContentAlignment.MiddleRight, Font = new Font("Segoe UI", 8.5f), ForeColor = cDark });
            txtFechaNac = Tp(FX + 152, 228, 106);   // muestra "dd/MM/yyyy (XXa)"
            txtEdad = new TextBox { Visible = false, Width = 1, Height = 1, Left = 0, Top = 0 };
            pp.Controls.Add(txtEdad);

            // Dirección
            Lp("Dirección:", 260);
            txtDireccion = Tp(FX, 260, FW);

            // Teléfono | Email
            Lp("Teléfono:", 292);
            txtTelefono = Tp(FX, 292, 96);
            pp.Controls.Add(new Label { Text = "Email:", Left = FX + 100, Top = 295, Width = 42, Height = 20, TextAlign = ContentAlignment.MiddleRight, Font = new Font("Segoe UI", 8.5f), ForeColor = cDark });
            txtCorreo = Tp(FX + 146, 292, 112);

            // Tutor
            Lp("Tutor:", 324);
            txtTutor = Tp(FX, 324, FW);

            // Motivo
            Lp("Motivo:", 356);
            txtMotivo = Tp(FX, 356, FW, multi: true);

            // Ver ficha
            btnVerPaciente = new Button { Text = "👤 Ver ficha", Left = FX, Top = 418, Width = 120, Height = 26, BackColor = cMed, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 8.5f), Visible = false };
            btnVerPaciente.FlatAppearance.BorderSize = 0;
            btnVerPaciente.Click += BtnVerPaciente_Click;
            pp.Controls.Add(btnVerPaciente);

            // Eliminar paciente
            btnEliminarPaciente = new Button { Text = "🗑 Eliminar", Left = FX + 130, Top = 418, Width = 110, Height = 26, BackColor = Color.FromArgb(183, 28, 28), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 8.5f), Visible = false };
            btnEliminarPaciente.FlatAppearance.BorderSize = 0;
            btnEliminarPaciente.Click += BtnEliminarPaciente_Click;
            pp.Controls.Add(btnEliminarPaciente);

            // Historial paciente
            btnHistorialPaciente = new Button { Text = "📋 Historial", Left = FX, Top = 448, Width = FW, Height = 26, BackColor = Color.FromArgb(58, 120, 140), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 8.5f), Visible = false };
            btnHistorialPaciente.FlatAppearance.BorderSize = 0;
            btnHistorialPaciente.Click += (_, _) => { if (_pacienteId.HasValue) using (var f = new FormHistorialPaciente(_pacienteId.Value)) f.ShowDialog(this); };
            pp.Controls.Add(btnHistorialPaciente);

            // ════════════════════════════════════════════════
            // ── Columna DETALLE (centro) ─────────────────────
            // ════════════════════════════════════════════════
            Controls.Add(new Panel { Left = C_PAC, Top = HEADER_H, Width = 1, Height = CONTENT_H, BackColor = Color.FromArgb(180, 210, 225) });

            var pDet = new Panel { Left = C_PAC + 1, Top = HEADER_H, Width = C_DET - 1, Height = CONTENT_H, BackColor = Color.White };
            Controls.Add(pDet);

            // Header strip detalle
            var detHeader = new Panel { Left = 0, Top = 0, Width = C_DET, Height = 30, BackColor = Color.FromArgb(210, 225, 232) };
            detHeader.Controls.Add(new Label { Text = "📋  DETALLE DE LA RESERVA", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = cDark, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(8, 0, 0, 0) });
            pDet.Controls.Add(detHeader);

            const int lx = 8, lw = 112, fx = 124, fw = 210;
            int y = 40;

            void L(string t, int top) => pDet.Controls.Add(new Label
            {
                Text = t, Left = lx, Top = top + 2, Width = lw, Height = 24,
                TextAlign = ContentAlignment.MiddleRight,
                Font = new Font("Segoe UI", 9f), ForeColor = Color.FromArgb(60, 60, 60)
            });

            L("Box:", y);
            cmbBox = new ComboBox { Left = fx, Top = y, Width = fw, DropDownStyle = ComboBoxStyle.DropDownList };
            pDet.Controls.Add(cmbBox); y += 34;

            L("Fecha:", y);
            dtpFecha = new DateTimePicker { Left = fx, Top = y, Width = 148, Format = DateTimePickerFormat.Short };
            pDet.Controls.Add(dtpFecha); y += 34;

            L("Duración:", y);
            cmbDuracion = new ComboBox { Left = fx, Top = y, Width = 162, DropDownStyle = ComboBoxStyle.DropDownList };
            pDet.Controls.Add(cmbDuracion); y += 34;

            L("Especialidad:", y);
            cmbEspecialidad = new ComboBox { Left = fx, Top = y, Width = fw, DropDownStyle = ComboBoxStyle.DropDown, AutoCompleteMode = AutoCompleteMode.SuggestAppend, AutoCompleteSource = AutoCompleteSource.ListItems };
            pDet.Controls.Add(cmbEspecialidad); y += 34;

            L("Profesional:", y);
            cmbProfesional = new ComboBox { Left = fx, Top = y, Width = fw, DropDownStyle = ComboBoxStyle.DropDownList };
            pDet.Controls.Add(cmbProfesional); y += 34;

            L("Confirmación:", y);
            cmbConfirmacion = new ComboBox { Left = fx, Top = y, Width = 162, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbConfirmacion.Items.Add("Seleccione...");
            foreach (var e in AppConfig.EstadosConfirmacion)
                cmbConfirmacion.Items.Add(e.Codigo);
            cmbConfirmacion.SelectedIndex = 0;
            pDet.Controls.Add(cmbConfirmacion); y += 34;


            L("Abono ($):", y);
            nudAbono = new NumericUpDown { Left = fx, Top = y, Width = 120, Maximum = 9999999 };
            nudAbono.ThousandsSeparator = true;
            pDet.Controls.Add(nudAbono); y += 34;

            L("Bono:", y);
            cmbEstado = new ComboBox { Left = fx, Top = y, Width = 162, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbEstado.Items.Add("Seleccione...");
            foreach (var e in AppConfig.EstadosBono)
                cmbEstado.Items.Add(e.Codigo);
            cmbEstado.SelectedIndex = 0;
            pDet.Controls.Add(cmbEstado); y += 34;

            L("Pago de Box:", y);
            cmbPagoProfesional = new ComboBox { Left = fx, Top = y, Width = 162, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbPagoProfesional.Items.Add("Seleccione...");
            foreach (var e in AppConfig.EstadosPagoBox)
                cmbPagoProfesional.Items.Add(e.Codigo);
            cmbPagoProfesional.SelectedIndex = 0;
            pDet.Controls.Add(cmbPagoProfesional); y += 14;

            // Botones guardar / cancelar
            int btnBarTop = y + 16;

            btnGuardar = new Button
            {
                Text = "💾  Guardar", Left = lx, Top = btnBarTop, Width = 140, Height = 36,
                BackColor = cCyan, ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.Click += BtnGuardar_Click;
            pDet.Controls.Add(btnGuardar);

            btnCancelar = new Button
            {
                Text = "Cancelar", Left = lx + 148, Top = btnBarTop, Width = 110, Height = 36,
                BackColor = Color.FromArgb(190, 190, 190), ForeColor = Color.FromArgb(60, 60, 60),
                FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5f)
            };
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
            pDet.Controls.Add(btnCancelar);

            // ════════════════════════════════════════════════
            // ── Columna HORARIOS (derecha) ────────────────────
            // ════════════════════════════════════════════════
            int slotsLeft = C_PAC + C_DET;
            Controls.Add(new Panel { Left = slotsLeft - 1, Top = HEADER_H, Width = 1, Height = CONTENT_H, BackColor = Color.FromArgb(200, 220, 228) });

            var panelHorarios = new Panel
            {
                Left = slotsLeft, Top = HEADER_H,
                Width = C_SLOTS, Height = CONTENT_H,
                BackColor = Color.FromArgb(245, 245, 245)
            };
            Controls.Add(panelHorarios);

            panelHorarios.Controls.Add(new Label
            {
                Text = "HORARIO", Left = 0, Top = 0, Width = C_SLOTS, Height = 36,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = cDark, ForeColor = Color.White,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold)
            });

            _lblSlotInfo = new Label
            {
                Text = "Selecciona box y fecha",
                Left = 8, Top = 42, Width = C_SLOTS - 16, Height = 30,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.FromArgb(100, 100, 100),
                Font = new Font("Segoe UI", 8.5f, FontStyle.Italic)
            };
            panelHorarios.Controls.Add(_lblSlotInfo);

            _btnMediasHoras = new Button
            {
                Text = "½  Habilitar medias horas",
                Left = 8, Top = 76, Width = C_SLOTS - 16, Height = 26,
                BackColor = Color.FromArgb(224, 224, 224),
                ForeColor = Color.FromArgb(70, 70, 70),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8.5f), Cursor = Cursors.Hand
            };
            _btnMediasHoras.FlatAppearance.BorderColor = Color.FromArgb(189, 189, 189);
            _btnMediasHoras.FlatAppearance.BorderSize  = 1;
            _btnMediasHoras.Click += (_, _) =>
            {
                _mostrarMediasHoras = !_mostrarMediasHoras;
                _btnMediasHoras.Text      = _mostrarMediasHoras ? "½  Ocultar medias horas"   : "½  Habilitar medias horas";
                _btnMediasHoras.BackColor = _mostrarMediasHoras ? Color.FromArgb(255, 224, 178) : Color.FromArgb(224, 224, 224);
                _btnMediasHoras.ForeColor = _mostrarMediasHoras ? Color.FromArgb(230, 81, 0)    : Color.FromArgb(70, 70, 70);
                ActualizarHorasDisponibles();
            };
            panelHorarios.Controls.Add(_btnMediasHoras);

            _flowSlots = new FlowLayoutPanel
            {
                Left = 8, Top = 108, Width = C_SLOTS - 16, Height = CONTENT_H - 116,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents  = true, AutoScroll = false,
                Padding       = new Padding(0)
            };
            panelHorarios.Controls.Add(_flowSlots);

            ClientSize = new Size(C_PAC + C_DET + C_SLOTS, HEADER_H + CONTENT_H);
        }

        // ── Combos ────────────────────────────────────────
        private void CargarCombos()
        {
            cmbBox.DataSource    = _boxes;
            cmbBox.DisplayMember = "Descripcion";
            cmbBox.ValueMember   = "Id";

            var sinEsp = new List<object> { new { Id = (int?)null, Nombre = "Seleccione..." } };
            sinEsp.AddRange(_especialidades.Select(e => new { Id = (int?)e.Id, e.Nombre }).ToList<object>());
            cmbEspecialidad.DataSource    = sinEsp;
            cmbEspecialidad.DisplayMember = "Nombre";
            cmbEspecialidad.ValueMember   = "Id";

            // Duraciones desde AppConfig
            cmbDuracion.DataSource    = AppConfig.Duraciones;
            cmbDuracion.DisplayMember = "Nombre";
            cmbDuracion.ValueMember   = "Minutos";
            var defaultDur = AppConfig.Duraciones.FirstOrDefault(d => d.Minutos == 60)
                          ?? AppConfig.Duraciones.FirstOrDefault();
            if (defaultDur != null) cmbDuracion.SelectedItem = defaultDur;


            cmbEspecialidad.SelectedIndexChanged += (_, _) => FiltrarProfesionales();
            cmbProfesional.SelectedIndexChanged  += (_, _) => ActualizarPagoProfesional();
            FiltrarProfesionales();

            cmbBox.SelectedIndexChanged     += (_, _) => ActualizarHorasDisponibles();
            dtpFecha.ValueChanged           += (_, _) => ActualizarHorasDisponibles();
            cmbDuracion.SelectedIndexChanged += (_, _) => ActualizarHorasDisponibles();
            ActualizarHorasDisponibles();
        }

        private void ActualizarPagoProfesional()
        {
            // Solo auto-setear en reservas nuevas; en edición respetar el valor guardado
            if (Reserva.Id != 0) return;
            if (cmbProfesional.SelectedValue is not int profId) return;
            using var ctx = new Data.CentroContext();
            bool tienePackActivo = ctx.PacksDisponibles.Any(p => p.ProfesionalId == profId);
            cmbPagoProfesional.SelectedItem = tienePackActivo ? "pagado" : "pendiente";
        }

        private void FiltrarProfesionales()
        {
            var prevId = cmbProfesional.SelectedValue as int?;

            var lista = cmbEspecialidad.SelectedValue is int espId
                ? _profesionales.Where(p => p.Especialidades.Any(e => e.Id == espId)).ToList()
                : _profesionales;

            var sinPro = new List<object> { new { Id = (int?)null, NombreCompleto = "Seleccione..." } };
            sinPro.AddRange(lista.Select(p => new { Id = (int?)p.Id, p.NombreCompleto }).ToList<object>());
            cmbProfesional.DataSource    = sinPro;
            cmbProfesional.DisplayMember = "NombreCompleto";
            cmbProfesional.ValueMember   = "Id";

            if (prevId.HasValue && lista.Any(p => p.Id == prevId.Value))
                cmbProfesional.SelectedValue = prevId;
        }

        private int DuracionMinutos =>
            (cmbDuracion.SelectedItem as DuracionAtencion)?.Minutos ?? 60;

        // ── Grilla de horarios ─────────────────────────────
        private void ActualizarHorasDisponibles()
        {
            if (cmbBox.SelectedValue is not int boxId)
            {
                _lblSlotInfo.Text = "Selecciona box y fecha";
                _flowSlots.Controls.Clear();
                return;
            }

            var fecha     = DateOnly.FromDateTime(dtpFecha.Value);
            var boxNombre = _boxes.FirstOrDefault(b => b.Id == boxId)?.Descripcion ?? "Box";
            int durMin    = DuracionMinutos;

            _lblSlotInfo.Text = $"{boxNombre}  ·  {fecha:ddd dd MMM}";

            try
            {
                using var ctx = new CentroContext();
                // Traer hora + duración de cada reserva existente en ese box/día
                var existentes = ctx.Reservas
                    .Where(r => r.BoxId == boxId && r.FechaAtencion == fecha && r.Id != Reserva.Id && r.Hora != null)
                    .Select(r => new { r.Hora, r.Duracion })
                    .ToList();

                // Construir conjunto de slots bloqueados (cada media hora cubierta)
                var bloqueados = new HashSet<TimeOnly>();
                foreach (var res in existentes)
                    for (int i = 0; i < res.Duracion / 30; i++)
                        bloqueados.Add(res.Hora!.Value.AddMinutes(i * 30));

                _flowSlots.SuspendLayout();
                _flowSlots.Controls.Clear();

                int slotsNecesarios = durMin / 30;

                // Rangos cubiertos por slots seleccionados
                var rangosSeleccionados = _horasSeleccionadas
                    .SelectMany(h => Enumerable.Range(0, slotsNecesarios)
                        .Select(i => h.AddMinutes(i * 30)))
                    .ToHashSet();

                // Mostrar solo horas exactas salvo que el toggle esté activo
                // Los slots seleccionados siempre se incluyen aunque sean medias horas
                var slotsVisibles = Slots.Where(s =>
                    _mostrarMediasHoras || s.Minute == 0 || _horasSeleccionadas.Contains(s)).ToList();

                foreach (var slot in slotsVisibles)
                {
                    // ¿Puede este slot ser inicio de la duración elegida?
                    bool puedeIniciar = Enumerable.Range(0, slotsNecesarios)
                        .All(i => !bloqueados.Contains(slot.AddMinutes(i * 30)));

                    bool esSeleccionado = _horasSeleccionadas.Contains(slot);
                    bool enRango        = !esSeleccionado && rangosSeleccionados.Contains(slot);

                    var btn = new Button
                    {
                        Text      = slot.ToString("HH:mm"),
                        Width     = 60, Height = 36,
                        Tag       = slot,
                        FlatStyle = FlatStyle.Flat,
                        Enabled   = puedeIniciar || esSeleccionado,
                        Margin    = new Padding(3, 3, 3, 3),
                        Cursor    = (puedeIniciar || esSeleccionado) ? Cursors.Hand : Cursors.Default
                    };
                    btn.FlatAppearance.BorderSize = 1;

                    if (esSeleccionado)
                    {
                        btn.BackColor = Color.FromArgb(58, 150, 170);
                        btn.ForeColor = Color.White;
                        btn.FlatAppearance.BorderColor = Color.FromArgb(27, 58, 75);
                        btn.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
                    }
                    else if (enRango)
                    {
                        btn.BackColor = Color.FromArgb(147, 210, 220);
                        btn.ForeColor = Color.FromArgb(27, 58, 75);
                        btn.FlatAppearance.BorderColor = Color.FromArgb(58, 150, 170);
                        btn.Font = new Font("Segoe UI", 9f);
                    }
                    else if (!puedeIniciar)
                    {
                        btn.BackColor = Color.FromArgb(235, 235, 235);
                        btn.ForeColor = Color.FromArgb(170, 170, 170);
                        btn.FlatAppearance.BorderColor = Color.FromArgb(210, 210, 210);
                        btn.Font = new Font("Segoe UI", 9f);
                    }
                    else
                    {
                        btn.BackColor = Color.FromArgb(220, 242, 247);
                        btn.ForeColor = Color.FromArgb(27, 58, 75);
                        btn.FlatAppearance.BorderColor = Color.FromArgb(147, 210, 220);
                        btn.Font = new Font("Segoe UI", 9f);
                    }

                    if (puedeIniciar || esSeleccionado)
                        btn.Click += (s, _) => SeleccionarSlot((TimeOnly)((Button)s!).Tag!);

                    _flowSlots.Controls.Add(btn);
                }

                _flowSlots.ResumeLayout();
            }
            catch { /* mantener grilla vacía si falla BD */ }
        }

        private void SeleccionarSlot(TimeOnly hora)
        {
            // En modo edición: selección simple (reemplaza la anterior)
            if (Reserva.Id != 0)
            {
                _horasSeleccionadas.Clear();
                _horasSeleccionadas.Add(hora);
            }
            else
            {
                // Nueva reserva: toggle (clic = selecciona, clic de nuevo = deselecciona)
                if (!_horasSeleccionadas.Add(hora))
                    _horasSeleccionadas.Remove(hora);
            }

            int durMin = DuracionMinutos;
            var rangos = _horasSeleccionadas
                .SelectMany(h => Enumerable.Range(0, durMin / 30).Select(i => h.AddMinutes(i * 30)))
                .ToHashSet();

            foreach (Button btn in _flowSlots.Controls.OfType<Button>())
            {
                if (btn.Tag is not TimeOnly slot) continue;

                bool esSeleccionado = _horasSeleccionadas.Contains(slot);
                bool enRango        = !esSeleccionado && rangos.Contains(slot);

                if (esSeleccionado)
                {
                    btn.BackColor = Color.FromArgb(58, 150, 170);
                    btn.ForeColor = Color.White;
                    btn.FlatAppearance.BorderColor = Color.FromArgb(27, 58, 75);
                    btn.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
                }
                else if (enRango)
                {
                    btn.BackColor = Color.FromArgb(147, 210, 220);
                    btn.ForeColor = Color.FromArgb(27, 58, 75);
                    btn.FlatAppearance.BorderColor = Color.FromArgb(58, 150, 170);
                    btn.Font = new Font("Segoe UI", 9f);
                }
                else if (btn.Enabled)
                {
                    btn.BackColor = Color.FromArgb(220, 242, 247);
                    btn.ForeColor = Color.FromArgb(27, 58, 75);
                    btn.FlatAppearance.BorderColor = Color.FromArgb(147, 210, 220);
                    btn.Font = new Font("Segoe UI", 9f);
                }
            }
        }

        private void CargarDesdeReserva(Reserva r)
        {
            if (r.BoxId.HasValue) cmbBox.SelectedValue = r.BoxId.Value;
            dtpFecha.Value = r.FechaAtencion.ToDateTime(r.Hora ?? new TimeOnly(9, 0));

            var dur = AppConfig.Duraciones.FirstOrDefault(d => d.Minutos == r.Duracion)
                   ?? AppConfig.Duraciones.FirstOrDefault();
            if (dur != null) cmbDuracion.SelectedItem = dur;

            if (r.Hora.HasValue)
            {
                _horasSeleccionadas.Clear();
                _horasSeleccionadas.Add(r.Hora.Value);
                ActualizarHorasDisponibles();
            }

            _pacienteId      = r.PacienteId;
            txtPaciente.Text = r.PacienteNombre ?? "";
            txtTelefono.Text = r.PacienteTelefono ?? "";

            if (r.PacienteId.HasValue)
            {
                using var ctx = new CentroContext();
                var pac = ctx.Pacientes.Find(r.PacienteId.Value);
                if (pac != null)
                {
                    txtBuscar.Text               = pac.NombreCompleto;
                    btnVerPaciente.Visible       = true;
                    btnEliminarPaciente.Visible  = true;
                    btnHistorialPaciente.Visible = true;
                    PopularCamposPaciente(pac);
                }
            }

            if (r.EspecialidadId.HasValue) cmbEspecialidad.SelectedValue = (int?)r.EspecialidadId.Value;
            cmbConfirmacion.SelectedItem = AppConfig.EstadosConfirmacion.Any(e => e.Codigo == r.ConfirmacionPaciente)
                ? r.ConfirmacionPaciente : "Seleccione...";
            nudAbono.Value         = (decimal)(r.Abono ?? 0);
            cmbEstado.SelectedItem = AppConfig.EstadosBono.Any(e => e.Codigo == r.EstadoBono)
                ? r.EstadoBono : (AppConfig.EstadosBono.FirstOrDefault()?.Codigo ?? "pendiente");

            // Releer desde BD para obtener el valor actualizado (el objeto en memoria puede estar desactualizado)
            using var ctxFresh = new CentroContext();
            var reservaFresh = ctxFresh.Reservas
                .Include(x => x.Cobro)
                .FirstOrDefault(x => x.Id == r.Id);
            var estadoPago = reservaFresh?.EstadoPagoProfesional ?? r.EstadoPagoProfesional ?? "";
            cmbPagoProfesional.SelectedItem = estadoPago is "pagado" or "pendiente" ? estadoPago : "pendiente";

            // Si el cobro fue pagado por pack, bloquear el combo de pago
            bool pagadoPorPack = reservaFresh?.Cobro?.PackId != null;
            cmbPagoProfesional.Enabled = !pagadoPorPack;
            if (pagadoPorPack)
            {
                cmbPagoProfesional.BackColor = Color.FromArgb(220, 242, 247);
                toolTip1.SetToolTip(cmbPagoProfesional, "El pago de box fue cubierto por un pack y no puede modificarse.");
            }
            else
            {
                cmbPagoProfesional.BackColor = SystemColors.Window;
                toolTip1.SetToolTip(cmbPagoProfesional, "");
            }

            if (r.ProfesionalId.HasValue)
                cmbProfesional.SelectedValue = (int?)r.ProfesionalId.Value;
        }

        // ── Búsqueda por nombre con LIKE ───────────────────
        private void BuscarPorNombre()
        {
            var termino = txtBuscar.Text.Trim();
            if (string.IsNullOrEmpty(termino)) return;

            lstResultados.Visible    = false;
            lblSinResultados.Visible = false;

            try
            {
                using var ctx = new CentroContext();
                _resultadosBusqueda = ctx.Pacientes
                    .Where(p => p.Activo && EF.Functions.Like(p.NombreCompleto, $"%{termino}%"))
                    .OrderBy(p => p.NombreCompleto).Take(30).ToList();

                if (_resultadosBusqueda.Count == 0)
                {
                    lblSinResultados.Visible = true;
                }
                else if (_resultadosBusqueda.Count == 1)
                {
                    SeleccionarPaciente(_resultadosBusqueda[0]);
                }
                else
                {
                    lstResultados.Items.Clear();
                    foreach (var p in _resultadosBusqueda)
                    {
                        var rut = string.IsNullOrEmpty(p.Rut)     ? "" : $"  [{p.Rut}]";
                        var tel = string.IsNullOrEmpty(p.Telefono) ? "" : $"  📞{p.Telefono}";
                        lstResultados.Items.Add($"{p.NombreCompleto}{rut}{tel}");
                    }
                    lstResultados.Visible    = true;
                    lstResultados.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LstResultados_SelectedIndexChanged(object? sender, EventArgs e) { }

        private void LstResultados_DoubleClick(object? sender, EventArgs e)
        {
            if (lstResultados.SelectedIndex < 0) return;
            SeleccionarPaciente(_resultadosBusqueda[lstResultados.SelectedIndex]);
        }

        private void SeleccionarPaciente(Paciente p)
        {
            _pacienteId      = p.Id;
            txtBuscar.Text   = p.NombreCompleto;
            PopularCamposPaciente(p);

            lstResultados.Visible        = false;
            lblSinResultados.Visible     = false;
            btnVerPaciente.Visible       = true;
            btnEliminarPaciente.Visible  = true;
            btnHistorialPaciente.Visible = true;

            cmbEspecialidad.Focus();
        }

        private void PopularCamposPaciente(Paciente p)
        {
            txtPaciente.Text  = p.NombreCompleto;
            txtTelefono.Text  = p.Telefono    ?? "";
            txtRut.Text       = p.Rut         ?? "";
            txtDireccion.Text = p.Direccion   ?? "";
            txtCorreo.Text    = p.Correo      ?? "";
            txtTutor.Text     = p.Tutor       ?? "";
            txtMotivo.Text    = p.MotivoConsulta ?? "";

            if (p.FechaNacimiento.HasValue)
            {
                int edad = CalcularEdad(p.FechaNacimiento.Value);
                txtFechaNac.Text = $"{p.FechaNacimiento.Value:dd/MM/yyyy} ({edad}a)";
                txtEdad.Text     = edad.ToString();
            }
            else
            {
                txtFechaNac.Text = "";
                txtEdad.Text     = "";
            }
        }

        private static int CalcularEdad(DateOnly fechaNac)
        {
            var hoy  = DateOnly.FromDateTime(DateTime.Today);
            int edad = hoy.Year - fechaNac.Year;
            if (fechaNac.AddYears(edad) > hoy) edad--;
            return edad;
        }

        // ── Botón Ver Ficha ────────────────────────────────
        private void BtnVerPaciente_Click(object? sender, EventArgs e)
        {
            if (!_pacienteId.HasValue) return;
            using var ctx = new CentroContext();
            var pac = ctx.Pacientes.Find(_pacienteId.Value);
            if (pac == null) return;

            using var frm = new FormPaciente(pac);
            if (frm.ShowDialog(this) == DialogResult.OK)
            {
                txtBuscar.Text = frm.PacienteGuardado.NombreCompleto;
                PopularCamposPaciente(frm.PacienteGuardado);
            }
        }

        // ── Botón Eliminar Paciente ───────────────────────────
        private void BtnEliminarPaciente_Click(object? sender, EventArgs e)
        {
            if (!_pacienteId.HasValue) return;

            var confirm = MessageBox.Show(
                $"¿Desactivar al paciente \"{txtPaciente.Text}\"?\nNo podrá ser encontrado en futuras búsquedas.",
                "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes) return;

            try
            {
                using var ctx = new CentroContext();
                var pac = ctx.Pacientes.Find(_pacienteId.Value);
                if (pac == null) return;
                pac.Activo = false;
                ctx.SaveChanges();

                MessageBox.Show("Paciente desactivado correctamente.", "Listo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Limpiar sección paciente
                _pacienteId = null;
                txtBuscar.Text = txtPaciente.Text = txtRut.Text = "";
                txtFechaNac.Text = txtDireccion.Text = txtTelefono.Text = "";
                txtCorreo.Text = txtTutor.Text = txtMotivo.Text = "";
                btnVerPaciente.Visible       = false;
                btnEliminarPaciente.Visible  = false;
                btnHistorialPaciente.Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Botón Nuevo Paciente ───────────────────────────
        private void BtnNuevoPaciente_Click(object? sender, EventArgs e)
        {
            using var frm = new FormPaciente(txtBuscar.Text.Trim());
            if (frm.ShowDialog(this) == DialogResult.OK)
                SeleccionarPaciente(frm.PacienteGuardado);
        }

        // ── Guardar reserva ────────────────────────────────
        private void BtnGuardar_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPaciente.Text))
            {
                MessageBox.Show("Busca y selecciona un paciente antes de guardar.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBuscar.Focus();
                return;
            }

            if (cmbBox.SelectedValue == null)
            {
                MessageBox.Show("Debes seleccionar un Box.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbBox.Focus();
                return;
            }

            if (cmbDuracion.SelectedValue == null)
            {
                MessageBox.Show("Debes seleccionar la duración de la sesión.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbDuracion.Focus();
                return;
            }

            if (cmbEspecialidad.SelectedValue is not int)
            {
                MessageBox.Show("Debes seleccionar una especialidad.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbEspecialidad.Focus();
                return;
            }

            if (cmbProfesional.SelectedValue is not int)
            {
                MessageBox.Show("Debes seleccionar un profesional.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbProfesional.Focus();
                return;
            }

            if (_horasSeleccionadas.Count == 0)
            {
                MessageBox.Show("Selecciona al menos un horario antes de guardar.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbEstado.SelectedItem?.ToString() == "Seleccione...")
            {
                MessageBox.Show("Debes seleccionar el estado del Bono.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbEstado.Focus();
                return;
            }

            if (cmbPagoProfesional.SelectedItem?.ToString() == "Seleccione...")
            {
                MessageBox.Show("Debes seleccionar el estado del Pago de Box.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbPagoProfesional.Focus();
                return;
            }

            // Poblar datos comunes en Reserva (la hora se asigna por cada slot)
            Reserva.BoxId                = (int?)cmbBox.SelectedValue;
            Reserva.FechaAtencion        = DateOnly.FromDateTime(dtpFecha.Value);
            Reserva.Duracion             = DuracionMinutos;
            Reserva.PacienteId           = _pacienteId;
            Reserva.PacienteNombre       = txtPaciente.Text.Trim();
            Reserva.PacienteTelefono     = txtTelefono.Text.Trim().NullIfEmpty();
            Reserva.EspecialidadId       = cmbEspecialidad.SelectedValue as int?;
            Reserva.ConfirmacionPaciente = cmbConfirmacion.SelectedItem?.ToString() is "Seleccione..." or null
                ? null : cmbConfirmacion.SelectedItem.ToString();
            Reserva.Abono                = nudAbono.Value > 0 ? nudAbono.Value : null;
            Reserva.EstadoBono           = cmbEstado.SelectedItem?.ToString() ?? "pendiente";
            Reserva.EstadoPagoProfesional = cmbPagoProfesional.SelectedItem?.ToString() ?? "pendiente";
            Reserva.ProfesionalId        = cmbProfesional.SelectedValue as int?;
            Reserva.TipoAtencion         = _boxes.FirstOrDefault(b => b.Id == (int?)cmbBox.SelectedValue)?.Tipo == "online"
                ? "online" : "presencial";
            if (Reserva.Id == 0) Reserva.FechaReserva = DateOnly.FromDateTime(DateTime.Today);

            var horasOrdenadas = _horasSeleccionadas.OrderBy(h => h).ToList();

            try
            {
                using var ctx = new CentroContext();

                // Validar solapamiento para cada hora seleccionada
                if (Reserva.BoxId.HasValue)
                {
                    var existentes = ctx.Reservas
                        .Where(r => r.BoxId == Reserva.BoxId && r.FechaAtencion == Reserva.FechaAtencion
                                 && r.Id != Reserva.Id && r.Hora != null)
                        .Select(r => new { r.Hora, r.Duracion })
                        .ToList();

                    foreach (var h in horasOrdenadas)
                    {
                        var horaFin = h.AddMinutes(Reserva.Duracion);
                        var conflicto = existentes.Any(r =>
                            r.Hora < horaFin && r.Hora.Value.AddMinutes(r.Duracion) > h);
                        if (conflicto)
                        {
                            MessageBox.Show(
                                $"El rango {h:HH:mm}–{horaFin:HH:mm} se solapa con otra reserva en ese box.",
                                "Horario ocupado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            ActualizarHorasDisponibles();
                            return;
                        }
                    }
                }

                // Obtener o crear PanoramaSemanal de la semana
                var fechaBase    = Reserva.FechaAtencion.ToDateTime(TimeOnly.MinValue);
                var inicioSemana = DateOnly.FromDateTime(
                    fechaBase.AddDays(-((int)fechaBase.DayOfWeek == 0 ? 6 : (int)fechaBase.DayOfWeek - 1)));
                var finSemana = inicioSemana.AddDays(6);

                var panorama = ctx.PanoramasSemanales.FirstOrDefault(p =>
                    p.FechaInicio == inicioSemana && p.Anio == inicioSemana.Year);

                if (panorama == null)
                {
                    var cultura   = new System.Globalization.CultureInfo("es-CL");
                    var numSemana = cultura.Calendar.GetWeekOfYear(
                        inicioSemana.ToDateTime(TimeOnly.MinValue),
                        System.Globalization.CalendarWeekRule.FirstDay,
                        DayOfWeek.Monday);

                    panorama = new PanoramaSemanal
                    {
                        NumeroSemana = numSemana,
                        Mes          = cultura.DateTimeFormat.GetMonthName(inicioSemana.Month),
                        Anio         = inicioSemana.Year,
                        FechaInicio  = inicioSemana,
                        FechaFin     = finSemana
                    };
                    ctx.PanoramasSemanales.Add(panorama);
                    ctx.SaveChanges();
                }

                Reserva.PanoramaId = panorama.Id;

                bool esNueva = Reserva.Id == 0;

                if (!esNueva || horasOrdenadas.Count == 1)
                {
                    // ── Guardado simple (edición o reserva única) ──
                    Reserva.Hora = horasOrdenadas[0];
                    if (esNueva)
                        ctx.Reservas.Add(Reserva);
                    else
                        ctx.Reservas.Update(Reserva);
                    ctx.SaveChanges();
                    GestionarCobro(ctx, esNueva);
                    if (esNueva && Reserva.ProfesionalId.HasValue)
                    {
                        var packMsg = MensajePack(ctx, Reserva.ProfesionalId.Value);
                        if (packMsg != "")
                            MessageBox.Show("Reserva guardada." + packMsg,
                                "Información de Pack", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    // ── Múltiples horarios: crear una reserva por cada hora ──
                    int creadas = 0;
                    foreach (var hora in horasOrdenadas)
                    {
                        var nueva = new Reserva
                        {
                            BoxId                 = Reserva.BoxId,
                            FechaAtencion         = Reserva.FechaAtencion,
                            Hora                  = hora,
                            Duracion              = Reserva.Duracion,
                            PacienteId            = Reserva.PacienteId,
                            PacienteNombre        = Reserva.PacienteNombre,
                            PacienteTelefono      = Reserva.PacienteTelefono,
                            EspecialidadId        = Reserva.EspecialidadId,
                            ProfesionalId         = Reserva.ProfesionalId,
                            ConfirmacionPaciente  = Reserva.ConfirmacionPaciente,
                            Abono                 = Reserva.Abono,
                            EstadoBono            = Reserva.EstadoBono,
                            EstadoPagoProfesional = Reserva.EstadoPagoProfesional,
                            TipoAtencion          = Reserva.TipoAtencion,
                            FechaReserva          = DateOnly.FromDateTime(DateTime.Today),
                            PanoramaId            = panorama.Id
                        };
                        ctx.Reservas.Add(nueva);
                        ctx.SaveChanges();
                        Reserva = nueva;
                        GestionarCobro(ctx, true);
                        creadas++;
                    }
                    var packMsgMulti = Reserva.ProfesionalId.HasValue
                        ? MensajePack(ctx, Reserva.ProfesionalId.Value) : "";
                    MessageBox.Show($"Se crearon {creadas} reservas correctamente.{packMsgMulti}",
                        "Reservas creadas", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                FechaGuardada = Reserva.FechaAtencion;
                DialogResult  = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Cobro de arriendo de box ───────────────────────
        private void GestionarCobro(CentroContext ctx, bool esNueva)
        {
            bool sinCobro = !Reserva.ProfesionalId.HasValue;

            if (sinCobro)
            {
                var cobroExistente = ctx.CobrosProfesional
                    .FirstOrDefault(c => c.ReservaId == Reserva.Id);
                if (cobroExistente != null && cobroExistente.Estado == "pendiente")
                {
                    cobroExistente.Estado = "cancelado";
                    ctx.SaveChanges();
                }
                return;
            }

            if (esNueva)
            {
                // Sesiones necesarias: 60min=1.0, 90min=1.5, 120min=2.0
                decimal sesionesNecesarias = Reserva.Duracion / 60m;
                var packDisp = ctx.PacksDisponibles
                    .Where(p => p.ProfesionalId == Reserva.ProfesionalId.Value
                             && p.SesionesDisponibles >= sesionesNecesarias)
                    .OrderBy(p => p.FechaCompra)
                    .FirstOrDefault();
                var pack = packDisp != null ? ctx.PacksBox.Find(packDisp.PackId) : null;

                if (pack != null)
                {
                    pack.SesionesUsadas += sesionesNecesarias;
                    ctx.SaveChanges(); // guardar pack antes de agregar cobro

                    ctx.CobrosProfesional.Add(new CobroProfesional
                    {
                        ProfesionalId   = Reserva.ProfesionalId.Value,
                        ReservaId       = Reserva.Id,
                        PackId          = pack.Id,
                        Fecha           = Reserva.FechaAtencion,
                        DuracionMinutos = Reserva.Duracion,
                        Monto           = 0m,
                        Estado          = "pagado",
                        FechaPago       = DateOnly.FromDateTime(DateTime.Today),
                        Notas           = $"Pack #{pack.Id} · {sesionesNecesarias:0.##} ses. · saldo {pack.SesionesRestantes:0.##}/{pack.SesionesTotal:0.##}"
                    });
                }
                else
                {
                    ctx.CobrosProfesional.Add(new CobroProfesional
                    {
                        ProfesionalId   = Reserva.ProfesionalId.Value,
                        ReservaId       = Reserva.Id,
                        Fecha           = Reserva.FechaAtencion,
                        DuracionMinutos = Reserva.Duracion,
                        Monto           = CobroProfesional.CalcularMonto(Reserva.Duracion),
                        Estado          = "pendiente"
                    });
                }
            }
            else
            {
                var cobro = ctx.CobrosProfesional.FirstOrDefault(c => c.ReservaId == Reserva.Id);
                if (cobro != null && cobro.Estado == "pendiente")
                {
                    // Solo actualizar cobros normales pendientes (no tocar los de pack)
                    cobro.ProfesionalId   = Reserva.ProfesionalId.Value;
                    cobro.Fecha           = Reserva.FechaAtencion;
                    cobro.DuracionMinutos = Reserva.Duracion;
                    cobro.Monto           = CobroProfesional.CalcularMonto(Reserva.Duracion);
                }
                else if (cobro == null)
                {
                    // Reserva sin cobro asociado → generar (no consume pack en edición)
                    ctx.CobrosProfesional.Add(new CobroProfesional
                    {
                        ProfesionalId   = Reserva.ProfesionalId.Value,
                        ReservaId       = Reserva.Id,
                        Fecha           = Reserva.FechaAtencion,
                        DuracionMinutos = Reserva.Duracion,
                        Monto           = CobroProfesional.CalcularMonto(Reserva.Duracion),
                        Estado          = "pendiente"
                    });
                }
            }

            ctx.SaveChanges();

            // Sincronizar cobro con el estado de pago del profesional
            // Solo aplica a cobros sin pack (los de pack ya tienen monto=0 y estado=pagado)
            SincronizarCobroPago(ctx);
        }

        private static string MensajePack(Data.CentroContext ctx, int profId)
        {
            var pack = ctx.PacksBox
                .Where(p => p.ProfesionalId == profId)
                .OrderByDescending(p => p.FechaCompra)
                .FirstOrDefault();
            if (pack == null) return "";
            decimal restantes = pack.SesionesRestantes;
            return restantes > 0
                ? $"\n\nPack #{pack.Id}: quedan {restantes:0.##} sesiones disponibles."
                : $"\n\nPack #{pack.Id}: agotado — la próxima sesión quedará pendiente de pago.";
        }

        private void SincronizarCobroPago(Data.CentroContext ctx)
        {
            var cobro = ctx.CobrosProfesional
                .FirstOrDefault(c => c.ReservaId == Reserva.Id && c.PackId == null);
            if (cobro == null) return;

            if (Reserva.ProfesionalId.HasValue)
            {
                decimal sesNecesarias = Reserva.Duracion / 60m;
                var pdDisp = ctx.PacksDisponibles
                    .Where(p => p.ProfesionalId == Reserva.ProfesionalId.Value
                             && p.SesionesDisponibles >= sesNecesarias)
                    .OrderBy(p => p.FechaCompra)
                    .FirstOrDefault();
                var pack = pdDisp != null ? ctx.PacksBox.Find(pdDisp.PackId) : null;

                if (pack != null)
                {
                    cobro.PackId    = pack.Id;
                    cobro.Estado    = "pagado";
                    cobro.Monto     = 0m;
                    cobro.FechaPago = DateOnly.FromDateTime(DateTime.Today);
                    cobro.Notas     = $"Pack #{pack.Id} · {sesNecesarias:0.##} ses. · saldo {pack.SesionesRestantes - sesNecesarias:0.##}/{pack.SesionesTotal:0.##}";
                    pack.SesionesUsadas += sesNecesarias;
                    ctx.SaveChanges();
                    return;
                }

                // Sin sesiones disponibles — verificar si el profesional tiene un pack agotado.
                // Si es así, la sesión superó el límite del pack → debe quedar pendiente,
                // independientemente de lo que el usuario eligió en el formulario.
                bool tienePackAgotado = ctx.PacksBox.Any(p =>
                    p.ProfesionalId == Reserva.ProfesionalId.Value &&
                    p.SesionesUsadas >= p.SesionesTotal);

                if (tienePackAgotado)
                {
                    cobro.Estado    = "pendiente";
                    cobro.Monto     = CobroProfesional.CalcularMonto(Reserva.Duracion);
                    cobro.FechaPago = null;
                    ctx.SaveChanges();
                    return;
                }
            }

            // Sin pack en absoluto: respetar lo que eligió el usuario
            if (Reserva.EstadoPagoProfesional == "pagado")
            {
                cobro.Estado    = "pagado";
                cobro.FechaPago = DateOnly.FromDateTime(DateTime.Today);
            }
            else
            {
                cobro.Estado    = "pendiente";
                cobro.Monto     = CobroProfesional.CalcularMonto(Reserva.Duracion);
                cobro.FechaPago = null;
            }

            ctx.SaveChanges();
        }
    }
}
