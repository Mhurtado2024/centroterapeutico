using System.ComponentModel.DataAnnotations;
using System.Reflection;
using CentroTerapeutico.Data;
using CentroTerapeutico.Models;
using Microsoft.EntityFrameworkCore;

namespace CentroTerapeutico
{
    public class FormPanorama : Form
    {
        private DateOnly _semanaInicio;
        private DateOnly _diaActivo;
        private Bitmap?  _iconBmp;       // mantiene vivo el handle del ícono
        private Image?   _logo;          // logo a pantalla completa
        private List<Reserva> _reservas = new();
        private List<Box>     _boxes    = new();
        private Dictionary<int, Color> _coloresPro = new();
        private bool _vistaGrilla       = true;
        private bool _mostrarMediasHoras = false;
        private bool _actualizandoTabs   = false;
        private HashSet<DateOnly> _feriados = new();

        private TabControl     _tc        = null!;
        private Label          _lblSem    = null!;
        private DateTimePicker _dtp       = null!;
        private Button         _btnVista  = null!;
        private Button         _btnMedias = null!;

        private static readonly Color[] Paleta =
        [
            Color.FromArgb(187,222,251), Color.FromArgb(200,230,201),
            Color.FromArgb(255,224,178), Color.FromArgb(225,190,231),
            Color.FromArgb(255,249,196), Color.FromArgb(178,235,242),
            Color.FromArgb(255,205,210), Color.FromArgb(220,237,200),
        ];

        private static readonly string[] NombresDias =
            ["Lunes","Martes","Miércoles","Jueves","Viernes","Sábado"];

        private List<TimeOnly> Slots = AppConfig.GenerarSlots();

        public FormPanorama()
        {
            _diaActivo    = DateOnly.FromDateTime(DateTime.Today);
            _semanaInicio = LunesDeSemana(_diaActivo);

            Text            = "Lelikelen Küpa – Panorama Semanal";
            WindowState     = FormWindowState.Maximized;
            MinimumSize     = new Size(900, 600);
            BackColor       = Color.FromArgb(245, 245, 245);
            Font            = new Font("Segoe UI", 9f);

            var logo = CargarLogo();
            _logo = logo;

            // Cargar ícono desde recurso embebido (garantiza ícono correcto en taskbar)
            var asm        = System.Reflection.Assembly.GetExecutingAssembly();
            var icoResName = asm.GetManifestResourceNames()
                                .FirstOrDefault(n => n.EndsWith("logo_icon.ico", StringComparison.OrdinalIgnoreCase));
            if (icoResName != null)
            {
                using var stream = asm.GetManifestResourceStream(icoResName)!;
                Icon = new Icon(stream);
            }
            else
            {
                var icoPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logo", "logo_icon.ico");
                if (File.Exists(icoPath))
                    Icon = new Icon(icoPath);
                else if (logo != null)
                {
                    _iconBmp = new Bitmap(logo, 32, 32);
                    var icono = BitmapToIcon(_iconBmp);
                    if (icono != null) Icon = icono;
                }
            }

            // ── Toolbar ──
            var panelTop = new Panel { Dock = DockStyle.Top, Height = 64,
                BackColor = Color.FromArgb(27,58,75), Padding = new Padding(10,0,10,0) };

            if (logo != null)
            {
                var pb = new PictureBox
                {
                    Image    = logo,
                    SizeMode = PictureBoxSizeMode.Zoom,
                    Left = 8, Top = 7, Width = 50, Height = 50,
                    BackColor = Color.Transparent
                };
                panelTop.Controls.Add(pb);
            }

            var btnAnt = MakeNavBtn("◀  Anterior");
            btnAnt.Left = 66; btnAnt.Top = 15;
            btnAnt.Click += (_, _) => { _semanaInicio = _semanaInicio.AddDays(-7); _diaActivo = _semanaInicio; CargarDatos(); };

            _lblSem = new Label { Left = 130, Top = 0, Width = 460, Height = 64,
                TextAlign = ContentAlignment.MiddleCenter, ForeColor = Color.White,
                Font = new Font("Segoe UI", 12f, FontStyle.Bold) };

            var btnSig = MakeNavBtn("Siguiente  ▶");
            btnSig.Left = 600; btnSig.Top = 15;
            btnSig.Click += (_, _) => { _semanaInicio = _semanaInicio.AddDays(7); _diaActivo = _semanaInicio; CargarDatos(); };

            _dtp = new DateTimePicker { Left = 720, Top = 20, Width = 110, Height = 28,
                Format = DateTimePickerFormat.Custom, CustomFormat = "dd-MM-yyyy",
                Value = DateTime.Today };

            var btnIr = new Button { Text = "Ir", Left = 835, Top = 20, Width = 40, Height = 28,
                BackColor = Color.FromArgb(45,90,110), ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9f) };
            btnIr.FlatAppearance.BorderSize = 0;
            btnIr.Click += (_, _) => {
                _diaActivo    = DateOnly.FromDateTime(_dtp.Value);
                _semanaInicio = LunesDeSemana(_diaActivo);
                CargarDatos();
            };

            _btnVista = new Button { Text = "☰  Lista detallada", Left = 885, Top = 15, Width = 155, Height = 34,
                BackColor = Color.FromArgb(58,150,170), ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
            _btnVista.FlatAppearance.BorderSize = 0;
            _btnVista.Click += (_, _) => {
                _vistaGrilla = !_vistaGrilla;
                _btnVista.Text = _vistaGrilla ? "☰  Lista detallada" : "⊞  Ver horario";
                RenderTabs();
            };

            var btnNueva = new Button { Text = "+  Nueva Reserva", Left = 1050, Top = 15, Width = 145, Height = 34,
                BackColor = Color.FromArgb(114,96,168), ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), Visible = false };
            btnNueva.FlatAppearance.BorderSize = 0;
            btnNueva.Click += (_, _) => AbrirNuevaReserva();

            var btnCobros = new Button { Text = "💰  Cobros", Left = 1048, Top = 15, Width = 115, Height = 34,
                BackColor = Color.FromArgb(45,90,110), ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
            btnCobros.FlatAppearance.BorderSize = 0;
            btnCobros.Click += (_, _) => { using var f = new FormCobros(); f.ShowDialog(this); CargarDatos(); };

            var btnPacks = new Button { Text = "📦  Packs", Left = 1171, Top = 15, Width = 110, Height = 34,
                BackColor = Color.FromArgb(114, 96, 168), ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
            btnPacks.FlatAppearance.BorderSize = 0;
            btnPacks.Click += (_, _) => { using var f = new FormPacks(); f.ShowDialog(this); CargarDatos(); };

            _btnMedias = new Button { Text = "½  Medias horas", Left = 1289, Top = 15, Width = 140, Height = 34,
                BackColor = Color.FromArgb(224, 224, 224), ForeColor = Color.FromArgb(70, 70, 70),
                FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9f) };
            _btnMedias.FlatAppearance.BorderColor = Color.FromArgb(189, 189, 189);
            _btnMedias.FlatAppearance.BorderSize  = 1;
            _btnMedias.Click += (_, _) =>
            {
                _mostrarMediasHoras = !_mostrarMediasHoras;
                _btnMedias.Text      = _mostrarMediasHoras ? "½  Ocultar medias horas" : "½  Medias horas";
                _btnMedias.BackColor = _mostrarMediasHoras ? Color.FromArgb(255, 224, 178) : Color.FromArgb(224, 224, 224);
                _btnMedias.ForeColor = _mostrarMediasHoras ? Color.FromArgb(230, 81, 0)    : Color.FromArgb(70, 70, 70);
                RenderTabs();
            };

            var btnAdmin = new Button { Text = "⚙  Administración", Left = 1437, Top = 15, Width = 140, Height = 34,
                BackColor = Color.FromArgb(80, 80, 80), ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9f, FontStyle.Bold) };
            btnAdmin.FlatAppearance.BorderSize = 0;
            btnAdmin.Click += (_, _) => { using var f = new FormAdmin(); f.ShowDialog(this); CargarDatos(); };

            panelTop.Controls.AddRange([btnAnt, _lblSem, btnSig, _dtp, btnIr, _btnVista, btnCobros, btnPacks, _btnMedias, btnAdmin]);

            // ── TabControl ──
            _tc = new TabControl
            {
                Dock     = DockStyle.Fill,
                Font     = new Font("Segoe UI", 9.5f),
                Padding  = new Point(18, 8),
                DrawMode = TabDrawMode.OwnerDrawFixed,
                SizeMode = TabSizeMode.Fixed,
                ItemSize = new Size(200, 36)
            };
            _tc.DrawItem += (s, e) =>
            {
                var tab      = _tc.TabPages[e.Index];
                bool activo  = e.Index == _tc.SelectedIndex;
                var  bounds  = e.Bounds;
                var  fecha   = _semanaInicio.AddDays(e.Index);
                bool feriado = _feriados.Contains(fecha);

                Color bgColor = feriado
                    ? (activo ? Color.FromArgb(183, 28, 28) : Color.FromArgb(239, 154, 154))
                    : (activo ? Color.FromArgb(58, 150, 170) : Color.FromArgb(220, 220, 220));

                using var bgBrush = new SolidBrush(bgColor);
                e.Graphics.FillRectangle(bgBrush, bounds);

                // Línea inferior de acento en el tab activo
                if (activo)
                {
                    using var accentPen = new Pen(feriado ? Color.FromArgb(183, 28, 28) : Color.FromArgb(27, 58, 75), 3);
                    e.Graphics.DrawLine(accentPen, bounds.Left, bounds.Bottom - 1, bounds.Right, bounds.Bottom - 1);
                }

                using var textBrush = new SolidBrush(activo ? Color.White : (feriado ? Color.FromArgb(183, 28, 28) : Color.FromArgb(70, 70, 70)));
                var font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
                var fmt  = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                e.Graphics.DrawString(tab.Text, font, textBrush, bounds, fmt);
            };

            _tc.SelectedIndexChanged += (_, _) =>
            {
                if (!_actualizandoTabs && _tc.SelectedIndex >= 0)
                    _diaActivo = _semanaInicio.AddDays(_tc.SelectedIndex);
            };

            Controls.Add(_tc);
            Controls.Add(panelTop);

            Resize += (_, _) => AjustarAnchoTabs();
            Load   += (_, _) => CargarDatos();
        }

        private void AjustarAnchoTabs()
        {
            if (_tc.TabCount == 0) return;
            int w = _tc.ClientSize.Width / _tc.TabCount;
            _tc.ItemSize = new Size(Math.Max(w, 60), _tc.ItemSize.Height);
        }

        private static Button MakeNavBtn(string text) => new()
        {
            Text = text, Width = 110, Height = 34,
            BackColor = Color.FromArgb(45,90,110), ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9f)
        };

        private static DateOnly LunesDeSemana(DateOnly d)
        {
            int diff = ((int)d.DayOfWeek - (int)DayOfWeek.Monday + 7) % 7;
            return d.AddDays(-diff);
        }

        private void CargarDatos()
        {
            Slots = AppConfig.GenerarSlots();
            var semanaFin = _semanaInicio.AddDays(5);
            _lblSem.Text = $"Semana del {_semanaInicio:dd MMM} al {semanaFin:dd MMM yyyy}";
            try
            {
                using var ctx = new CentroContext();
                _boxes = ctx.Boxes.Where(b => b.Activo).OrderBy(b => b.Id).ToList();
                _reservas = ctx.Reservas
                    .Include(r => r.Profesional).Include(r => r.Box).Include(r => r.Especialidad)
                    .Include(r => r.Cobro)
                    .Where(r => r.FechaAtencion >= _semanaInicio && r.FechaAtencion <= semanaFin)
                    .OrderBy(r => r.FechaAtencion).ThenBy(r => r.Hora).ThenBy(r => r.BoxId)
                    .ToList();

                var proIds = _reservas.Where(r => r.ProfesionalId.HasValue)
                    .Select(r => r.ProfesionalId!.Value).Distinct().ToList();
                _coloresPro.Clear();
                int ci = 0;
                foreach (var id in proIds) _coloresPro[id] = Paleta[ci++ % Paleta.Length];

                _feriados = ctx.Feriados
                    .Where(f => f.Fecha >= _semanaInicio && f.Fecha <= semanaFin)
                    .Select(f => f.Fecha)
                    .ToHashSet();

                RenderTabs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RenderTabs()
        {
            _actualizandoTabs = true;
            _tc.SuspendLayout();
            _tc.TabPages.Clear();
            for (int d = 0; d < 6; d++)
            {
                var fecha   = _semanaInicio.AddDays(d);
                var del_dia = _reservas.Where(r => r.FechaAtencion == fecha).ToList();
                var count   = del_dia.Count;
                var title   = count > 0 ? $"{NombresDias[d]}  {fecha:dd/MM}  ({count} pacientes)" : $"{NombresDias[d]}  {fecha:dd/MM}";
                var tab     = new TabPage(title) { BackColor = Color.White };
                tab.Controls.Add(_vistaGrilla ? CrearGrilla(fecha, del_dia) : CrearListaDetallada(del_dia));
                _tc.TabPages.Add(tab);
            }
            for (int d = 0; d < 6; d++)
                if (_semanaInicio.AddDays(d) == _diaActivo) { _tc.SelectedIndex = d; break; }
            _tc.ResumeLayout();
            _actualizandoTabs = false;
            AjustarAnchoTabs();
        }

        private Control CrearGrilla(DateOnly fecha, List<Reserva> reservas)
        {
            var dgv = new DataGridView
            {
                Dock                  = DockStyle.Fill,
                ReadOnly              = true,
                AllowUserToAddRows    = false,
                AllowUserToDeleteRows = false,
                RowHeadersVisible     = false,
                ColumnHeadersVisible  = true,
                MultiSelect           = false,
                SelectionMode         = DataGridViewSelectionMode.CellSelect,
                BackgroundColor       = Color.White,
                GridColor             = Color.FromArgb(210, 210, 210),
                BorderStyle           = BorderStyle.None,
                ScrollBars            = ScrollBars.Vertical,
                Tag                   = fecha
            };
            dgv.DefaultCellStyle.Padding = new Padding(4, 3, 4, 3);

            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Hora", HeaderText = "Hora", Width = 65, Frozen = true,
                DefaultCellStyle = { BackColor = Color.FromArgb(45,45,45), ForeColor = Color.White,
                    Alignment = DataGridViewContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 9f, FontStyle.Bold) }
            });
            foreach (var box in _boxes)
                dgv.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "Box" + box.Id, HeaderText = box.Descripcion ?? box.Nombre, Width = 200,
                    DefaultCellStyle = { WrapMode = DataGridViewTriState.True, Padding = new Padding(5) }
                });

            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Acomodos", HeaderText = "Acomodos", Width = 180,
                DefaultCellStyle = { WrapMode = DataGridViewTriState.True, Padding = new Padding(5), ForeColor = Color.FromArgb(60, 60, 60) }
            });

            // Slots con reserva (siempre visibles aunque sean medias horas)
            var slotsConReserva = reservas
                .Where(r => r.Hora.HasValue)
                .Select(r => r.Hora!.Value)
                .ToHashSet();

            var slotsVisibles = Slots.Where(s =>
                _mostrarMediasHoras || s.Minute == 0 || slotsConReserva.Contains(s)).ToList();

            foreach (var slot in slotsVisibles)
            {
                var idx = dgv.Rows.Add();
                var row = dgv.Rows[idx];
                float scale = DeviceDpi / 96f;
                row.Height = slot.Minute == 0 ? (int)(60 * scale) : (int)(40 * scale);
                row.Tag    = slot;
                row.Cells["Hora"].Value = slot.ToString("HH:mm");
                // Fila de media hora: estilo más discreto en columna hora
                if (slot.Minute != 0)
                    row.Cells["Hora"].Style.Font = new Font("Segoe UI", 7.5f);
                foreach (var box in _boxes)
                {
                    // Reserva que inicia en este slot
                    var r = reservas.FirstOrDefault(x => x.BoxId == box.Id && x.Hora == slot);
                    // Reserva de un slot anterior que cubre este slot
                    var rCubre = r == null
                        ? reservas.FirstOrDefault(x => x.BoxId == box.Id && x.Hora.HasValue
                              && x.Hora < slot && x.Hora.Value.AddMinutes(x.Duracion) > slot)
                        : null;
                    bool esPrimerSlot = r != null;

                    var cell = row.Cells["Box" + box.Id];
                    if (r != null)
                    {
                        cell.Tag = r;
                        var pro  = r.Profesional?.NombreCompleto ?? "";
                        var esp  = r.Especialidad?.Nombre ?? "";
                        var dur  = FormatDuracion(r.Duracion);
                        var linea2 = string.Join(" · ", new[] { pro, esp }.Where(s => s.Length > 0));
                        cell.Value = $"{r.PacienteNombre ?? ""}\n{linea2}\n⏱ {dur}";
                        cell.Style.Font = new Font("Segoe UI", 8.5f);
                        Color bg = ColorPagoProfesional(r);
                        cell.Style.BackColor = bg;
                        cell.Style.ForeColor = Color.FromArgb(20,20,20);
                    }
                    else if (rCubre != null)
                    {
                        // Slot cubierto por reserva de mayor duración — misma info, color más claro
                        cell.Tag = rCubre;
                        var pro2   = rCubre.Profesional?.NombreCompleto ?? "";
                        var esp2   = rCubre.Especialidad?.Nombre ?? "";
                        var linea2 = string.Join(" · ", new[] { pro2, esp2 }.Where(s => s.Length > 0));
                        cell.Value = $"{rCubre.PacienteNombre ?? ""}\n{linea2}";
                        cell.Style.Font      = new Font("Segoe UI", 8.5f);
                        Color bg = ColorPagoProfesional(rCubre);
                        cell.Style.BackColor = AjustarBrillo(bg, 25);
                        cell.Style.ForeColor = Color.FromArgb(80, 80, 80);
                    }
                    else
                    {
                        cell.Style.BackColor = _feriados.Contains(fecha)
                            ? Color.FromArgb(255, 235, 235)
                            : ((idx % 2 == 0) ? Color.White : Color.FromArgb(250, 250, 250));
                    }
                }

                // Columna Acomodos: busca la primera reserva del slot (por Tag de las celdas de box)
                Reserva? resAcomodo = null;
                foreach (var box in _boxes)
                {
                    if (row.Cells["Box" + box.Id].Tag is Reserva rBox)
                    {
                        if (resAcomodo == null || !string.IsNullOrEmpty(rBox.Acomodos))
                            resAcomodo = rBox;
                        if (!string.IsNullOrEmpty(rBox.Acomodos)) break;
                    }
                }
                var cellAcom = row.Cells["Acomodos"];
                if (resAcomodo != null)
                {
                    cellAcom.Tag   = resAcomodo;
                    cellAcom.Value = resAcomodo.Acomodos ?? "";
                    cellAcom.Style.BackColor  = string.IsNullOrEmpty(resAcomodo.Acomodos)
                        ? Color.FromArgb(255, 253, 231)
                        : Color.FromArgb(255, 243, 200);
                    cellAcom.Style.ForeColor  = Color.FromArgb(60, 60, 60);
                    cellAcom.ToolTipText      = "Doble clic para editar acomodos";
                }
                else
                {
                    cellAcom.Style.BackColor = (idx % 2 == 0) ? Color.FromArgb(252, 252, 252) : Color.FromArgb(247, 247, 247);
                }
            }

            dgv.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;

                if (_feriados.Contains(fecha))
                {
                    MessageBox.Show("Este día es feriado. No se pueden crear ni editar reservas.",
                        "Día feriado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Doble click en columna Acomodos → siempre abre el form Acomodos
                if (e.ColumnIndex >= 0 && dgv.Columns[e.ColumnIndex].Name == "Acomodos")
                {
                    var resAcom = dgv.Rows[e.RowIndex].Cells["Acomodos"].Tag as Reserva;
                    using var dlg = new FormEditarAcomodos(resAcom);
                    if (dlg.ShowDialog() == DialogResult.OK && resAcom != null)
                    {
                        dgv.Rows[e.RowIndex].Cells["Acomodos"].Value = resAcom.Acomodos ?? "";
                        dgv.Rows[e.RowIndex].Cells["Acomodos"].Style.BackColor =
                            string.IsNullOrEmpty(resAcom.Acomodos)
                                ? Color.FromArgb(255, 253, 231)
                                : Color.FromArgb(255, 243, 200);
                    }
                    return;
                }

                bool tieneReserva = dgv.Rows[e.RowIndex].Cells[e.ColumnIndex].Tag is Reserva
                                 || dgv.Rows[e.RowIndex].Tag is Reserva;
                int?      boxId = ExtraerBoxId(dgv, e.ColumnIndex);
                TimeOnly? hora  = dgv.Rows[e.RowIndex].Tag as TimeOnly?;
                if (tieneReserva) AbrirEditarReserva(dgv); else AbrirNuevaReserva(boxId, hora);
            };

            int?      boxIdMenu = null;
            TimeOnly? horaMenu  = null;
            var menu   = new ContextMenuStrip();
            var mNueva = new ToolStripMenuItem("➕  Nueva Reserva aquí");
            var mEdit  = new ToolStripMenuItem("✏️  Editar Reserva");
            var mElim  = new ToolStripMenuItem("🗑️  Eliminar Reserva") { ForeColor = Color.DarkRed };
            menu.Items.AddRange([mNueva, mEdit, new ToolStripSeparator(), mElim]);
            menu.Opening += (_, _) =>
            {
                bool esFeriado = _feriados.Contains(fecha);
                var r = ObtenerReserva(dgv);
                mNueva.Enabled = !esFeriado;
                mEdit.Enabled  = r != null && !esFeriado;
                mElim.Enabled  = r != null && !esFeriado;
                if (dgv.CurrentCell != null)
                {
                    boxIdMenu = ExtraerBoxId(dgv, dgv.CurrentCell.ColumnIndex);
                    horaMenu  = dgv.Rows[dgv.CurrentCell.RowIndex].Tag as TimeOnly?;
                }
            };
            mNueva.Click += (_, _) => AbrirNuevaReserva(boxIdMenu, horaMenu);
            mEdit.Click  += (_, _) => AbrirEditarReserva(dgv);
            mElim.Click  += (_, _) => EliminarReserva(dgv);
            dgv.ContextMenuStrip = menu;

            dgv.CellPainting += (s, e) =>
            {
                if (e.RowIndex < 0 || e.ColumnIndex <= 0) return;
                if (dgv.Rows[e.RowIndex].Cells[e.ColumnIndex].Tag is not Reserva reserva) return;
                e.PaintBackground(e.CellBounds, true);
                var estadoColor = reserva.EstadoBono switch
                {
                    "pagado" => Color.FromArgb(46,125,50),
                    _        => Color.FromArgb(230,81,0)
                };
                using var pen = new Pen(estadoColor, 4);
                e.Graphics!.DrawLine(pen, e.CellBounds.Left+1, e.CellBounds.Top+2, e.CellBounds.Left+1, e.CellBounds.Bottom-2);
                e.PaintContent(e.CellBounds);
                e.Handled = true;
            };

            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersHeight = 36;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);

            // Dibujar logo en el área vacía a la derecha de las columnas
            if (_logo != null)
            {
                var logo = _logo;
                dgv.Paint += (_, pe) =>
                {
                    int colsWidth = dgv.Columns.GetColumnsWidth(DataGridViewElementStates.Visible)
                                    - dgv.HorizontalScrollingOffset;
                    int emptyW = dgv.ClientSize.Width - colsWidth;
                    if (emptyW < 80) return;

                    int areaY = dgv.ColumnHeadersHeight;
                    int areaH = dgv.ClientSize.Height - areaY;

                    int drawW = emptyW - 40;
                    int drawH = logo.Height > 0 ? (int)(drawW * (double)logo.Height / logo.Width) : drawW;
                    if (drawH > areaH - 40)
                    {
                        drawH = areaH - 40;
                        drawW = logo.Width > 0 ? (int)(drawH * (double)logo.Width / logo.Height) : drawH;
                    }
                    if (drawW < 60 || drawH < 40) return;

                    int x = colsWidth + (emptyW - drawW) / 2;
                    int y = areaY    + (areaH  - drawH) / 2;

                    var state = pe.Graphics.Save();
                    pe.Graphics.IntersectClip(new Rectangle(colsWidth, areaY, emptyW, areaH));
                    pe.Graphics.DrawImage(logo, x, y, drawW, drawH);
                    pe.Graphics.Restore(state);
                };

                // Al hacer scroll vertical el DGV desplaza el bitmap interno —
                // forzar repintado completo para que el logo quede en la posición correcta
                dgv.Scroll += (_, e) =>
                {
                    if (e.ScrollOrientation == ScrollOrientation.VerticalScroll)
                        dgv.Invalidate();
                };
            }

            return dgv;
        }

        private DataGridView? DgvActivo() =>
            _tc.SelectedTab?.Controls.OfType<DataGridView>().FirstOrDefault();

        private static Reserva? ObtenerReserva(DataGridView dgv)
        {
            if (dgv.CurrentCell?.Tag is Reserva rc) return rc;
            if (dgv.CurrentRow?.Tag  is Reserva rr) return rr;
            return null;
        }

        private static int? ExtraerBoxId(DataGridView dgv, int colIndex)
        {
            var colName = dgv.Columns[colIndex].Name;
            if (colName.StartsWith("Box") && int.TryParse(colName[3..], out int id))
                return id;
            return null;
        }

        private void AbrirNuevaReserva(int? boxId = null, TimeOnly? hora = null)
        {
            var dgv    = DgvActivo();
            DateOnly fecha = _diaActivo;
            if (dgv?.Tag is DateOnly f) fecha = f;
            using var frm = new FormReserva((Reserva?)null);
            frm.PreFijarFecha(fecha);
            if (boxId.HasValue) frm.PreFijarBox(boxId.Value);
            if (hora.HasValue)  frm.PreFijarHora(hora.Value);
            if (frm.ShowDialog(this) == DialogResult.OK)
            {
                _diaActivo    = frm.FechaGuardada;
                _semanaInicio = LunesDeSemana(_diaActivo);
                CargarDatos();
            }
        }

        private void AbrirEditarReserva(DataGridView dgv)
        {
            var reserva = ObtenerReserva(dgv);
            if (reserva == null) { MessageBox.Show("Selecciona una reserva para editar.", "Editar", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            using var ctx = new CentroContext();
            var r = ctx.Reservas.Find(reserva.Id);
            if (r == null) return;
            using var frm = new FormReserva(r);
            if (frm.ShowDialog(this) == DialogResult.OK)
            {
                _diaActivo    = frm.FechaGuardada;
                _semanaInicio = LunesDeSemana(_diaActivo);
                CargarDatos();
            }
        }

        private void EliminarReserva(DataGridView dgv)
        {
            var reserva = ObtenerReserva(dgv);
            if (reserva == null) return;
            if (MessageBox.Show($"¿Eliminar la reserva de {reserva.PacienteNombre}?", "Confirmar",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try
            {
                using var ctx = new CentroContext();
                var r = ctx.Reservas.Find(reserva.Id);
                if (r == null) return;

                // Eliminar cobro asociado y devolver sesiones al pack si corresponde
                var cobro = ctx.CobrosProfesional.FirstOrDefault(c => c.ReservaId == r.Id);
                if (cobro != null)
                {
                    if (cobro.PackId.HasValue && cobro.Estado == "pagado")
                    {
                        // Devolver sesiones al pack
                        var pack = ctx.PacksBox.Find(cobro.PackId.Value);
                        if (pack != null)
                        {
                            pack.SesionesUsadas = Math.Max(0m, pack.SesionesUsadas - r.Duracion / 60m);
                        }
                    }
                    ctx.CobrosProfesional.Remove(cobro);
                }

                ctx.Reservas.Remove(r);
                ctx.SaveChanges();
                CargarDatos();
            }
            catch (Exception ex) { MessageBox.Show("Error al eliminar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private static string FormatDuracion(int min) => AppConfig.FormatDuracion(min);

        private static Color AjustarBrillo(Color c, int d) =>
            Color.FromArgb(Math.Clamp(c.R+d,0,255), Math.Clamp(c.G+d,0,255), Math.Clamp(c.B+d,0,255));

        private static Color ColorPagoProfesional(Reserva r)
        {
            if (r.Cobro?.PackId != null)        return Color.FromArgb(200, 230, 201); // verde — pack
            if (r.Cobro?.Estado == "pendiente") return Color.FromArgb(255, 249, 196); // amarillo — cobro pendiente real
            if (r.EstadoPagoProfesional == "pagado") return Color.FromArgb(200, 230, 201); // verde — pagado
            return Color.FromArgb(255, 249, 196); // amarillo — pendiente
        }

        private Control CrearListaDetallada(List<Reserva> reservas)
        {
            static string DN(string prop) =>
                typeof(Reserva).GetProperty(prop)
                    ?.GetCustomAttribute<DisplayAttribute>()?.Name ?? prop;

            var cols = new (string name, string header, int width, DataGridViewContentAlignment align)[]
            {
                ("Hora",     DN(nameof(Reserva.Hora)),                    65,  DataGridViewContentAlignment.MiddleCenter),
                ("Box",      DN(nameof(Reserva.Box)),                    150,  DataGridViewContentAlignment.MiddleLeft),
                ("Paciente", DN(nameof(Reserva.PacienteNombre)),         190,  DataGridViewContentAlignment.MiddleLeft),
                ("Telefono", DN(nameof(Reserva.PacienteTelefono)),       110,  DataGridViewContentAlignment.MiddleLeft),
                ("Pro",      DN(nameof(Reserva.Profesional)),            200,  DataGridViewContentAlignment.MiddleLeft),
                ("Tipo",     DN(nameof(Reserva.TipoAtencion)),           140,  DataGridViewContentAlignment.MiddleLeft),
                ("Confirm",  DN(nameof(Reserva.ConfirmacionPaciente)),   110,  DataGridViewContentAlignment.MiddleCenter),
                ("Abono",    DN(nameof(Reserva.Abono)),                   90,  DataGridViewContentAlignment.MiddleRight),
                ("MontoBox", "Monto Box",                                  90,  DataGridViewContentAlignment.MiddleRight),
                ("Bono",      "Bono",                                     100,  DataGridViewContentAlignment.MiddleCenter),
                ("PagoBox",   "Pago de Box",                             100,  DataGridViewContentAlignment.MiddleCenter),
                ("Acomodos",  "Acomodos",                                120,  DataGridViewContentAlignment.MiddleLeft),
            };

            var dgv = new DataGridView
            {
                Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false,
                AllowUserToDeleteRows = false, RowHeadersVisible = false,
                ColumnHeadersVisible  = true, MultiSelect = false,
                SelectionMode         = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor       = Color.White, GridColor = Color.FromArgb(210,210,210),
                BorderStyle           = BorderStyle.None, ScrollBars = ScrollBars.Both,
            };
            dgv.DefaultCellStyle.Padding = new Padding(4, 3, 4, 3);

            foreach (var (name, hdr, w, align) in cols)
            {
                var col = new DataGridViewTextBoxColumn { Name = name, HeaderText = hdr, Width = w,
                    DefaultCellStyle = { Alignment = align } };
                col.HeaderCell.Style.Alignment = align;
                dgv.Columns.Add(col);
            }
            dgv.Columns["Paciente"]!.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            dgv.Columns["Hora"]!.DefaultCellStyle.Font     = new Font("Segoe UI", 9.5f, FontStyle.Bold);

            if (reservas.Count == 0)
            {
                var ei = dgv.Rows.Add();
                dgv.Rows[ei].Cells["Paciente"].Value    = "Sin reservas para este día";
                dgv.Rows[ei].DefaultCellStyle.ForeColor = Color.FromArgb(160,160,160);
                dgv.Rows[ei].DefaultCellStyle.Font      = new Font("Segoe UI", 9f, FontStyle.Italic);
            }

            foreach (var r in reservas)
            {
                var idx = dgv.Rows.Add();
                var row = dgv.Rows[idx];
                row.Height = 30; row.Tag = r;
                row.Cells["Hora"].Value     = r.Hora?.ToString("HH:mm") ?? "";
                row.Cells["Box"].Value      = r.Box?.Descripcion ?? r.Box?.Nombre ?? "";
                row.Cells["Paciente"].Value = r.PacienteNombre ?? "";
                row.Cells["Telefono"].Value = r.PacienteTelefono ?? "";
                row.Cells["Pro"].Value      = r.Profesional?.NombreCompleto ?? "";
                row.Cells["Tipo"].Value     = r.Especialidad?.Nombre ?? r.TipoAtencion ?? "";
                row.Cells["Confirm"].Value  = r.ConfirmacionPaciente ?? "";
                row.Cells["Abono"].Value    = r.Abono.HasValue ? r.Abono.Value.ToString("N0") : "";
                row.Cells["MontoBox"].Value = r.Cobro != null ? $"$ {r.Cobro.Monto:N0}" : "";
                row.Cells["Bono"].Value     = r.EstadoBono;
                row.Cells["PagoBox"].Value  = r.Cobro?.PackId != null ? "pack" : r.EstadoPagoProfesional;
                row.Cells["Acomodos"].Value = r.Acomodos ?? "";
                Color bg = r.ProfesionalId.HasValue
                    ? _coloresPro.GetValueOrDefault(r.ProfesionalId.Value, Color.FromArgb(255,249,196))
                    : Color.FromArgb(255,249,196);
                row.DefaultCellStyle.BackColor          = bg;
                row.DefaultCellStyle.SelectionBackColor = AjustarBrillo(bg, -30);
                row.DefaultCellStyle.SelectionForeColor = Color.Black;
            }

            dgv.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                if (dgv.Rows[e.RowIndex].Tag is not Reserva res) return;

                // Doble click en columna Acomodos → edición rápida
                if (e.ColumnIndex >= 0 && dgv.Columns[e.ColumnIndex].Name == "Acomodos")
                {
                    using var dlg = new FormEditarAcomodos(res);
                    if (dlg.ShowDialog() == DialogResult.OK)
                    {
                        dgv.Rows[e.RowIndex].Cells["Acomodos"].Value = res.Acomodos ?? "";
                    }
                    return;
                }

                AbrirEditarReserva(dgv);
            };

            var menu2  = new ContextMenuStrip();
            var mNueva2 = new ToolStripMenuItem("➕  Nueva Reserva");
            var mEdit2  = new ToolStripMenuItem("✏️  Editar Reserva");
            var mElim2  = new ToolStripMenuItem("🗑️  Eliminar Reserva") { ForeColor = Color.DarkRed };
            menu2.Items.AddRange([mNueva2, mEdit2, new ToolStripSeparator(), mElim2]);
            menu2.Opening += (_, _) => { var r = ObtenerReserva(dgv); mEdit2.Enabled = r != null; mElim2.Enabled = r != null; };
            mNueva2.Click += (_, _) => AbrirNuevaReserva();
            mEdit2.Click  += (_, _) => AbrirEditarReserva(dgv);
            mElim2.Click  += (_, _) => EliminarReserva(dgv);
            dgv.ContextMenuStrip = menu2;

            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersHeight = 36;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            return dgv;
        }

        private static Icon? BitmapToIcon(Bitmap bmp)
        {
            try
            {
                using var pngMs = new MemoryStream();
                bmp.Save(pngMs, System.Drawing.Imaging.ImageFormat.Png);
                var png    = pngMs.ToArray();
                using var ms = new MemoryStream();
                // ICO header
                ms.Write([0, 0, 1, 0, 1, 0]);          // reserved, type=1, count=1
                // Directorio: width, height, colorCount, reserved, planes, bpp, size(4), offset(4)
                ms.WriteByte((byte)bmp.Width);
                ms.WriteByte((byte)bmp.Height);
                ms.Write([0, 0, 1, 0, 32, 0]);
                ms.Write(BitConverter.GetBytes(png.Length), 0, 4);
                ms.Write(BitConverter.GetBytes(22), 0, 4);   // 6 + 16 = offset datos
                ms.Write(png, 0, png.Length);
                ms.Position = 0;
                return new Icon(ms);
            }
            catch { return null; }
        }

        private static Image? CargarLogo()
        {
            var asm = System.Reflection.Assembly.GetExecutingAssembly();

            // Intentar desde recurso embebido
            var resName = asm.GetManifestResourceNames()
                            .FirstOrDefault(n => n.EndsWith("logo.jpeg", StringComparison.OrdinalIgnoreCase));
            if (resName != null)
            {
                using var stream = asm.GetManifestResourceStream(resName)!;
                var bmp = new Bitmap(stream);
                return bmp;
            }

            // Fallback: archivo en disco
            var path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logo", "logo.jpeg");
            if (!File.Exists(path)) return null;
            return new Bitmap(Image.FromFile(path));
        }
    }

    internal class FormEditarAcomodos : Form
    {
        private readonly Reserva? _reserva;
        private TextBox txtAcomodos = null!;

        public FormEditarAcomodos(Reserva? reserva)
        {
            _reserva = reserva;
            BuildUI();
        }

        private void BuildUI()
        {
            Text            = "Acomodos";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition   = FormStartPosition.CenterParent;
            MaximizeBox     = false; MinimizeBox = false;
            BackColor       = Color.FromArgb(245, 248, 250);
            Font            = new Font("Segoe UI", 9f);
            ClientSize      = new Size(380, 200);

            var header = new Panel { Dock = DockStyle.Top, Height = 40, BackColor = Color.FromArgb(27, 58, 75) };
            header.Controls.Add(new Label
            {
                Text = "Acomodos", Dock = DockStyle.Fill,
                ForeColor = Color.White, Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            });
            Controls.Add(header);

            txtAcomodos = new TextBox
            {
                Left = 12, Top = 52, Width = 356, Height = 86,
                Multiline = true, ScrollBars = ScrollBars.Vertical,
                Font = new Font("Segoe UI", 9.5f),
                Text = _reserva?.Acomodos ?? ""
            };
            Controls.Add(txtAcomodos);

            var btnOk = new Button
            {
                Text = "💾  Guardar", Left = 12, Top = 152, Width = 130, Height = 32,
                BackColor = Color.FromArgb(58, 150, 170), ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9f, FontStyle.Bold)
            };
            btnOk.FlatAppearance.BorderSize = 0;
            btnOk.Click += (_, _) =>
            {
                try
                {
                    if (_reserva == null)
                    {
                        MessageBox.Show("No hay reserva en este horario para guardar acomodos.",
                            "Sin reserva", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    using var ctx = new CentroTerapeutico.Data.CentroContext();
                    var r = ctx.Reservas.Find(_reserva.Id);
                    if (r != null)
                    {
                        r.Acomodos = string.IsNullOrWhiteSpace(txtAcomodos.Text) ? null : txtAcomodos.Text.Trim();
                        ctx.SaveChanges();
                        _reserva.Acomodos = r.Acomodos;
                    }
                    DialogResult = DialogResult.OK;
                    Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };
            Controls.Add(btnOk);

            var btnCancelar = new Button
            {
                Text = "Cancelar", Left = 150, Top = 152, Width = 100, Height = 32,
                BackColor = Color.FromArgb(190, 190, 190), ForeColor = Color.FromArgb(60, 60, 60),
                FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9f)
            };
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
            Controls.Add(btnCancelar);
        }
    }
}
