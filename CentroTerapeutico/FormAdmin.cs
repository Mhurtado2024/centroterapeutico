using CentroTerapeutico.Data;
using CentroTerapeutico.Models;
using Microsoft.EntityFrameworkCore;

namespace CentroTerapeutico
{
    public class FormAdmin : Form
    {
        private static readonly Color CDark   = Color.FromArgb(27,  58,  75);
        private static readonly Color CCyan   = Color.FromArgb(58,  150, 170);
        private static readonly Color CLight  = Color.FromArgb(220, 242, 247);
        private static readonly Color CPurple = Color.FromArgb(114, 96,  168);

        public FormAdmin()
        {
            Text            = "Administración";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition   = FormStartPosition.CenterParent;
            MaximizeBox     = false;
            MinimizeBox     = false;
            BackColor       = Color.FromArgb(245, 248, 250);
            Font            = new Font("Segoe UI", 9f);
            ClientSize      = new Size(1060, 680);

            var header = new Panel { Dock = DockStyle.Top, Height = 48, BackColor = CDark };
            header.Controls.Add(new Label
            {
                Text = "⚙  Panel de Administración", Dock = DockStyle.Fill,
                ForeColor = Color.White, Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            });

            var tc = new TabControl { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9.5f), Padding = new Point(16, 6) };
            tc.TabPages.Add(CrearTabDashboard());
            tc.TabPages.Add(CrearTabProfesionales());
            tc.TabPages.Add(CrearTabEspecialidades());
            tc.TabPages.Add(CrearTabServiciosProfesional());
            tc.TabPages.Add(CrearTabFeriados());
            tc.TabPages.Add(CrearTabConfiguracion());

            // Fill primero, luego Top
            Controls.Add(tc);
            Controls.Add(header);
        }

        // ══════════════════════════════════════════════════
        //  TAB 0 — DASHBOARD
        // ══════════════════════════════════════════════════
        private TabPage CrearTabDashboard()
        {
            var tab = new TabPage("📊  Dashboard") { BackColor = Color.FromArgb(245, 248, 250) };
            var panel = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(16, 10, 16, 10) };
            tab.Controls.Add(panel);

            var hoy = DateOnly.FromDateTime(DateTime.Today);

            // ── Barra de filtros ───────────────────────────
            var pFiltro = new Panel { Left = 0, Top = 0, Width = 1020, Height = 38, BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            panel.Controls.Add(pFiltro);

            pFiltro.Controls.Add(new Label { Text = "Desde:", Left = 8, Top = 10, AutoSize = true, Font = new Font("Segoe UI", 8.5f), ForeColor = CDark });
            var dtpDesde = new DateTimePicker { Left = 56, Top = 7, Width = 110, Format = DateTimePickerFormat.Short,
                Value = new DateTime(hoy.Year, hoy.Month, 1) };
            pFiltro.Controls.Add(dtpDesde);

            pFiltro.Controls.Add(new Label { Text = "Hasta:", Left = 174, Top = 10, AutoSize = true, Font = new Font("Segoe UI", 8.5f), ForeColor = CDark });
            var dtpHasta = new DateTimePicker { Left = 222, Top = 7, Width = 110, Format = DateTimePickerFormat.Short,
                Value = DateTime.Today };
            pFiltro.Controls.Add(dtpHasta);

            // Botones de atajo
            Button BtnAtajo(string t, int x) {
                var b = new Button { Text = t, Left = x, Top = 6, Width = 82, Height = 26,
                    BackColor = CLight, ForeColor = CDark, FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 8f) };
                b.FlatAppearance.BorderColor = Color.FromArgb(160, 210, 220);
                pFiltro.Controls.Add(b); return b;
            }
            var btnHoy    = BtnAtajo("Hoy",           346);
            var btnSemana = BtnAtajo("Esta semana",    436);
            var btnMes    = BtnAtajo("Este mes",       526);
            var btnMesAnt = BtnAtajo("Mes anterior",   616);
            var btnAno    = BtnAtajo("Este año",       706);
            var btnAnoAnt = BtnAtajo("Año anterior",   796);

            var btnFiltrar = new Button { Text = "🔍  Filtrar", Left = 900, Top = 6, Width = 106, Height = 26,
                BackColor = CCyan, ForeColor = Color.White, FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold) };
            btnFiltrar.FlatAppearance.BorderSize = 0;
            pFiltro.Controls.Add(btnFiltrar);

            // ── Tarjetas métricas (período / pagados / pendientes / promedio diario) ──
            var pCards = new Panel { Left = 0, Top = 48, Width = 1020, Height = 96 };
            panel.Controls.Add(pCards);

            Label[] lblTitulos = new Label[4];
            Label[] lblMontos  = new Label[4];
            Label[] lblCounts  = new Label[4];
            string[] cardTitlesBase = { "TOTAL PERÍODO", "COBROS PAGADOS", "COBROS PENDIENTES", "PROMEDIO DIARIO" };
            Color[]  cardColors = {
                Color.FromArgb(58,150,170), Color.FromArgb(27,94,32),
                Color.FromArgb(183,28,28),  Color.FromArgb(114,96,168)
            };
            for (int i = 0; i < 4; i++)
            {
                int xi = i * 258;
                var card = new Panel { Left = xi, Top = 0, Width = 248, Height = 92,
                    BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
                card.Controls.Add(new Panel { Left=0,Top=0,Width=6,Height=92, BackColor=cardColors[i] });
                lblTitulos[i] = new Label { Text = cardTitlesBase[i], Left=14, Top=8, Width=226, Height=18,
                    Font=new Font("Segoe UI",7.5f,FontStyle.Bold), ForeColor=Color.FromArgb(120,120,120) };
                lblMontos[i]  = new Label { Text = "$ —", Left=14, Top=26, Width=226, Height=32,
                    Font=new Font("Segoe UI",14f,FontStyle.Bold), ForeColor=cardColors[i] };
                lblCounts[i]  = new Label { Text = "—", Left=14, Top=62, Width=226, Height=20,
                    Font=new Font("Segoe UI",8f), ForeColor=Color.FromArgb(100,100,100) };
                card.Controls.Add(lblTitulos[i]);
                card.Controls.Add(lblMontos[i]);
                card.Controls.Add(lblCounts[i]);
                pCards.Controls.Add(card);
            }

            // ── Ranking profesionales ──────────────────────
            var lblSecPro = new Panel { Left=0, Top=154, Width=494, Height=22, BackColor=CLight };
            lblSecPro.Controls.Add(new Label { Text="Profesionales con más atenciones", Dock=DockStyle.Fill,
                Font=new Font("Segoe UI",8.5f,FontStyle.Bold), ForeColor=CDark,
                TextAlign=ContentAlignment.MiddleLeft, Padding=new Padding(6,0,0,0) });
            panel.Controls.Add(lblSecPro);

            var dgvPro = new DataGridView
            {
                Left=0, Top=180, Width=494, Height=390,
                ReadOnly=true, AllowUserToAddRows=false, AllowUserToDeleteRows=false,
                RowHeadersVisible=false, SelectionMode=DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor=Color.White, BorderStyle=BorderStyle.FixedSingle,
                ColumnHeadersHeightSizeMode=DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight=30, RowTemplate={Height=26},
                Font=new Font("Segoe UI",9f), GridColor=Color.FromArgb(210,225,232)
            };
            dgvPro.ColumnHeadersDefaultCellStyle.BackColor = CLight;
            dgvPro.ColumnHeadersDefaultCellStyle.ForeColor = CDark;
            dgvPro.ColumnHeadersDefaultCellStyle.Font      = new Font("Segoe UI",8.5f,FontStyle.Bold);
            dgvPro.Columns.Add(new DataGridViewTextBoxColumn { HeaderText="#",             FillWeight=15 });
            dgvPro.Columns.Add(new DataGridViewTextBoxColumn { HeaderText="Profesional",   FillWeight=120 });
            dgvPro.Columns.Add(new DataGridViewTextBoxColumn { HeaderText="Reservas",      FillWeight=50 });
            dgvPro.Columns.Add(new DataGridViewTextBoxColumn { HeaderText="Horas",         FillWeight=45 });
            dgvPro.Columns.Add(new DataGridViewTextBoxColumn { HeaderText="Cobrado $",     FillWeight=70 });
            panel.Controls.Add(dgvPro);

            // ── Desglose mensual ───────────────────────────
            var lblSecMes = new Panel { Left=510, Top=154, Width=510, Height=22, BackColor=CLight };
            lblSecMes.Controls.Add(new Label { Text="Desglose mensual", Dock=DockStyle.Fill,
                Font=new Font("Segoe UI",8.5f,FontStyle.Bold), ForeColor=CDark,
                TextAlign=ContentAlignment.MiddleLeft, Padding=new Padding(6,0,0,0) });
            panel.Controls.Add(lblSecMes);

            var dgvMes = new DataGridView
            {
                Left=510, Top=180, Width=510, Height=390,
                ReadOnly=true, AllowUserToAddRows=false, AllowUserToDeleteRows=false,
                RowHeadersVisible=false, SelectionMode=DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor=Color.White, BorderStyle=BorderStyle.FixedSingle,
                ColumnHeadersHeightSizeMode=DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight=30, RowTemplate={Height=26},
                Font=new Font("Segoe UI",9f), GridColor=Color.FromArgb(210,225,232)
            };
            dgvMes.ColumnHeadersDefaultCellStyle.BackColor = CLight;
            dgvMes.ColumnHeadersDefaultCellStyle.ForeColor = CDark;
            dgvMes.ColumnHeadersDefaultCellStyle.Font      = new Font("Segoe UI",8.5f,FontStyle.Bold);
            dgvMes.Columns.Add(new DataGridViewTextBoxColumn { HeaderText="Período",    FillWeight=90 });
            dgvMes.Columns.Add(new DataGridViewTextBoxColumn { HeaderText="Cobros",     FillWeight=50 });
            dgvMes.Columns.Add(new DataGridViewTextBoxColumn { HeaderText="Pagados",    FillWeight=50 });
            dgvMes.Columns.Add(new DataGridViewTextBoxColumn { HeaderText="Pendientes", FillWeight=55 });
            dgvMes.Columns.Add(new DataGridViewTextBoxColumn { HeaderText="Total $",    FillWeight=75 });
            panel.Controls.Add(dgvMes);

            // ── Lógica ─────────────────────────────────────
            void Cargar()
            {
                try
                {
                    var desde = DateOnly.FromDateTime(dtpDesde.Value);
                    var hasta = DateOnly.FromDateTime(dtpHasta.Value);
                    if (desde > hasta) { MessageBox.Show("'Desde' debe ser anterior a 'Hasta'.","Filtro",MessageBoxButtons.OK,MessageBoxIcon.Warning); return; }

                    using var ctx = new CentroContext();
                    var rango = ctx.CobrosProfesional
                        .Where(c => c.Fecha >= desde && c.Fecha <= hasta
                                 && !(c.Tipo == "sesion" && c.PackId != null))
                        .Select(c => new { c.Fecha, c.Estado, c.Monto, c.ProfesionalId })
                        .ToList();
                    var pagados    = rango.Where(c => c.Estado == "pagado").ToList();
                    var pendientes = rango.Where(c => c.Estado == "pendiente").ToList();
                    int dias = Math.Max(1, (hasta.ToDateTime(TimeOnly.MinValue) - desde.ToDateTime(TimeOnly.MinValue)).Days + 1);

                    lblMontos[0].Text = $"$ {rango.Sum(c=>c.Monto):N0}";      lblCounts[0].Text = $"{rango.Count} cobros";
                    lblMontos[1].Text = $"$ {pagados.Sum(c=>c.Monto):N0}";    lblCounts[1].Text = $"{pagados.Count} cobros";
                    lblMontos[2].Text = $"$ {pendientes.Sum(c=>c.Monto):N0}"; lblCounts[2].Text = $"{pendientes.Count} cobros";
                    decimal prom = dias > 0 ? pagados.Sum(c=>c.Monto) / dias : 0;
                    lblMontos[3].Text = $"$ {prom:N0}";                        lblCounts[3].Text = $"{dias} días en período";

                    // Ranking — agrupado en BD filtrando por fecha
                    var ranking = ctx.Reservas
                        .Where(r => r.ProfesionalId.HasValue && r.FechaAtencion >= desde && r.FechaAtencion <= hasta)
                        .GroupBy(r => new { r.ProfesionalId, r.Profesional!.NombreCompleto })
                        .Select(g => new {
                            Nombre   = g.Key.NombreCompleto,
                            ProfId   = g.Key.ProfesionalId,
                            Reservas = g.Count(),
                            Horas    = g.Sum(r => (double)r.Duracion) / 60.0
                        })
                        .OrderByDescending(x => x.Reservas)
                        .ToList()
                        .Select(x => new {
                            x.Nombre, x.Reservas, x.Horas,
                            Monto = pagados.Where(c => c.ProfesionalId == x.ProfId).Sum(c => c.Monto)
                        }).ToList();
                    dgvPro.Rows.Clear();
                    for (int i = 0; i < ranking.Count; i++)
                    {
                        var r = ranking[i];
                        int row = dgvPro.Rows.Add(i+1, r.Nombre, r.Reservas, $"{r.Horas:0.#} h", $"$ {r.Monto:N0}");
                        if      (i==0) dgvPro.Rows[row].DefaultCellStyle.BackColor = Color.FromArgb(255,253,231);
                        else if (i==1) dgvPro.Rows[row].DefaultCellStyle.BackColor = Color.FromArgb(242,242,242);
                        else if (i==2) dgvPro.Rows[row].DefaultCellStyle.BackColor = Color.FromArgb(255,243,224);
                    }

                    // Desglose: si el rango abarca más de 31 días → por mes; si no → por día
                    dgvMes.Rows.Clear();
                    string[] nombresMes = {"Enero","Febrero","Marzo","Abril","Mayo","Junio",
                                           "Julio","Agosto","Septiembre","Octubre","Noviembre","Diciembre"};
                    if (dias > 31)
                    {
                        // Agrupar por año-mes
                        var porMes = rango.GroupBy(c => new { c.Fecha.Year, c.Fecha.Month })
                            .OrderBy(g=>g.Key.Year).ThenBy(g=>g.Key.Month);
                        foreach (var g in porMes)
                        {
                            string label = g.Key.Year == hoy.Year
                                ? nombresMes[g.Key.Month-1]
                                : $"{nombresMes[g.Key.Month-1]} {g.Key.Year}";
                            int pag = g.Count(c=>c.Estado=="pagado");
                            int pen = g.Count(c=>c.Estado=="pendiente");
                            decimal tot = g.Where(c=>c.Estado=="pagado").Sum(c=>c.Monto);
                            int rowIdx = dgvMes.Rows.Add(label, g.Count(), pag, pen, $"$ {tot:N0}");
                            if (g.Key.Month == hoy.Month && g.Key.Year == hoy.Year)
                                dgvMes.Rows[rowIdx].DefaultCellStyle.BackColor = CLight;
                        }
                    }
                    else
                    {
                        // Agrupar por día
                        var porDia = rango.GroupBy(c => c.Fecha).OrderBy(g=>g.Key);
                        foreach (var g in porDia)
                        {
                            int pag = g.Count(c=>c.Estado=="pagado");
                            int pen = g.Count(c=>c.Estado=="pendiente");
                            decimal tot = g.Where(c=>c.Estado=="pagado").Sum(c=>c.Monto);
                            int rowIdx = dgvMes.Rows.Add(g.Key.ToString("dd/MM/yyyy"), g.Count(), pag, pen, $"$ {tot:N0}");
                            if (g.Key == hoy)
                                dgvMes.Rows[rowIdx].DefaultCellStyle.BackColor = CLight;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: "+ex.Message,"Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
                }
            }

            // Atajos de fecha
            btnHoy.Click    += (_,_) => { dtpDesde.Value = DateTime.Today; dtpHasta.Value = DateTime.Today; Cargar(); };
            btnSemana.Click += (_,_) => {
                var lun = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek+1);
                dtpDesde.Value = lun; dtpHasta.Value = lun.AddDays(6); Cargar(); };
            btnMes.Click    += (_,_) => {
                dtpDesde.Value = new DateTime(hoy.Year,hoy.Month,1);
                dtpHasta.Value = new DateTime(hoy.Year,hoy.Month,DateTime.DaysInMonth(hoy.Year,hoy.Month)); Cargar(); };
            btnMesAnt.Click += (_,_) => {
                var ant = DateTime.Today.AddMonths(-1);
                dtpDesde.Value = new DateTime(ant.Year,ant.Month,1);
                dtpHasta.Value = new DateTime(ant.Year,ant.Month,DateTime.DaysInMonth(ant.Year,ant.Month)); Cargar(); };
            btnAno.Click    += (_,_) => {
                dtpDesde.Value = new DateTime(hoy.Year,1,1);
                dtpHasta.Value = new DateTime(hoy.Year,12,31); Cargar(); };
            btnAnoAnt.Click += (_,_) => {
                dtpDesde.Value = new DateTime(hoy.Year-1,1,1);
                dtpHasta.Value = new DateTime(hoy.Year-1,12,31); Cargar(); };
            btnFiltrar.Click += (_,_) => Cargar();
            tab.Enter        += (_,_) => Cargar();
            Cargar();
            return tab;
        }

        // ══════════════════════════════════════════════════
        //  TAB 1 — PROFESIONALES
        // ══════════════════════════════════════════════════
        private TabPage CrearTabProfesionales()
        {
            var tab = new TabPage("👤  Profesionales") { BackColor = Color.FromArgb(245, 248, 250) };

            // Panel izquierdo fijo (lista)
            var pIzq = new Panel { Dock = DockStyle.Left, Width = 260, BackColor = Color.White };
            var lstProf = new ListBox { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9.5f), BorderStyle = BorderStyle.None };
            var btnNuevoProf = MakeBtn("➕  Nuevo profesional", CPurple);
            btnNuevoProf.Dock = DockStyle.Bottom;
            btnNuevoProf.Height = 36;
            pIzq.Controls.Add(lstProf);
            pIzq.Controls.Add(btnNuevoProf);

            // Separador
            var sep = new Panel { Dock = DockStyle.Left, Width = 1, BackColor = Color.FromArgb(200, 220, 228) };

            // Panel derecho (detalle con scroll)
            var pDer = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(10) };

            var txtNombre    = MakeTxt(pDer, "Nombre completo *", 10);
            var txtRut       = MakeTxt(pDer, "RUT",               60);
            var txtTelefono  = MakeTxt(pDer, "Teléfono",          110);
            var txtCorreo    = MakeTxt(pDer, "Correo",            160);
            var txtProfesion = MakeTxt(pDer, "Profesión",         210);
            var chkActivo    = new CheckBox { Text = "Activo", Left = 130, Top = 255, Checked = true, Font = new Font("Segoe UI", 9f) };
            pDer.Controls.Add(chkActivo);

            AddSectionLabel(pDer, "Especialidades asignadas", 290);

            var clbEsp = new CheckedListBox
            {
                Left = 10, Top = 318, Width = 540, Height = 140,
                Font = new Font("Segoe UI", 9f), BorderStyle = BorderStyle.FixedSingle, CheckOnClick = true
            };
            pDer.Controls.Add(clbEsp);

            var btnGuardar  = MakeBtn("💾  Guardar", CCyan);
            var btnEliminar = MakeBtn("🗑  Eliminar", Color.FromArgb(183, 28, 28));
            btnGuardar.Left  = 10;  btnGuardar.Top  = 470; btnGuardar.Width = 160; btnGuardar.Height = 34;
            btnEliminar.Left = 180; btnEliminar.Top = 470; btnEliminar.Width = 160; btnEliminar.Height = 34;
            pDer.Controls.Add(btnGuardar);
            pDer.Controls.Add(btnEliminar);

            // Fill primero, luego Left
            tab.Controls.Add(pDer);
            tab.Controls.Add(sep);
            tab.Controls.Add(pIzq);

            // Lógica
            Profesional? profActual = null;
            List<Especialidad> todasEsp = new();

            void CargarEsp()
            {
                using var ctx = new CentroContext();
                todasEsp = ctx.Especialidades.Where(e => e.Activo).OrderBy(e => e.Nombre).ToList();
                clbEsp.Items.Clear();
                foreach (var e in todasEsp) clbEsp.Items.Add(e.Nombre);
            }

            void CargarLista()
            {
                using var ctx = new CentroContext();
                lstProf.DataSource    = ctx.Profesionales.OrderBy(p => p.NombreCompleto).ToList();
                lstProf.DisplayMember = "NombreCompleto";
                lstProf.ValueMember   = "Id";
            }

            void MostrarProf(Profesional? p)
            {
                profActual        = p;
                txtNombre.Text    = p?.NombreCompleto ?? "";
                txtRut.Text       = p?.Rut            ?? "";
                txtTelefono.Text  = p?.Telefono       ?? "";
                txtCorreo.Text    = p?.Correo         ?? "";
                txtProfesion.Text = p?.Profesion      ?? "";
                chkActivo.Checked = p?.Activo         ?? true;
                btnEliminar.Enabled = p != null;
                CargarEsp();
                if (p != null)
                {
                    using var ctx = new CentroContext();
                    var asig = ctx.Profesionales.Include(x => x.Especialidades)
                        .First(x => x.Id == p.Id).Especialidades.Select(e => e.Id).ToHashSet();
                    for (int i = 0; i < todasEsp.Count; i++)
                        clbEsp.SetItemChecked(i, asig.Contains(todasEsp[i].Id));
                }
            }

            lstProf.SelectedIndexChanged += (_, _) => MostrarProf(lstProf.SelectedItem as Profesional);
            btnNuevoProf.Click           += (_, _) => { lstProf.ClearSelected(); MostrarProf(null); txtNombre.Focus(); };

            btnGuardar.Click += (_, _) =>
            {
                if (string.IsNullOrWhiteSpace(txtNombre.Text))
                { MessageBox.Show("El nombre es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning); txtNombre.Focus(); return; }
                try
                {
                    using var ctx = new CentroContext();
                    bool esNuevo = profActual == null || profActual.Id == 0;
                    Profesional p = esNuevo
                        ? new Profesional()
                        : ctx.Profesionales.Include(x => x.Especialidades).First(x => x.Id == profActual!.Id);

                    p.NombreCompleto = txtNombre.Text.Trim();
                    p.Rut            = txtRut.Text.Trim().NullIfEmpty();
                    p.Telefono       = txtTelefono.Text.Trim().NullIfEmpty();
                    p.Correo         = txtCorreo.Text.Trim().NullIfEmpty();
                    p.Profesion      = txtProfesion.Text.Trim().NullIfEmpty();
                    p.Activo         = chkActivo.Checked;

                    if (esNuevo) ctx.Profesionales.Add(p);
                    ctx.SaveChanges();

                    // Sincronizar especialidades
                    var pConEsp = ctx.Profesionales.Include(x => x.Especialidades).First(x => x.Id == p.Id);
                    pConEsp.Especialidades.Clear();
                    for (int i = 0; i < clbEsp.Items.Count; i++)
                        if (clbEsp.GetItemChecked(i))
                        {
                            var esp = ctx.Especialidades.Find(todasEsp[i].Id);
                            if (esp != null) pConEsp.Especialidades.Add(esp);
                        }
                    ctx.SaveChanges();

                    CargarLista();
                    MessageBox.Show("Guardado correctamente.", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex) { MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            };

            btnEliminar.Click += (_, _) =>
            {
                if (profActual == null) return;
                try
                {
                    using var ctx = new CentroContext();
                    bool tieneReservas = ctx.Reservas.Any(r => r.ProfesionalId == profActual.Id);
                    if (tieneReservas)
                    {
                        MessageBox.Show(
                            $"No se puede eliminar a {profActual.NombreCompleto} porque tiene reservas asociadas.",
                            "Eliminación no permitida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    if (MessageBox.Show($"¿Eliminar definitivamente a {profActual.NombreCompleto}?\nEsta acción no se puede deshacer.",
                        "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
                    var p = ctx.Profesionales.Find(profActual.Id);
                    if (p != null) { ctx.Profesionales.Remove(p); ctx.SaveChanges(); }
                    CargarLista(); MostrarProf(null);
                }
                catch (Exception ex) { MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            };

            CargarLista();
            btnEliminar.Enabled = false;
            return tab;
        }

        // ══════════════════════════════════════════════════
        //  TAB 2 — ESPECIALIDADES
        // ══════════════════════════════════════════════════
        private TabPage CrearTabEspecialidades()
        {
            var tab = new TabPage("🏷  Especialidades") { BackColor = Color.FromArgb(245, 248, 250) };

            var pIzq = new Panel { Dock = DockStyle.Left, Width = 260, BackColor = Color.White };
            var lstEsp = new ListBox { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9.5f), BorderStyle = BorderStyle.None };
            var btnNuevaEsp = MakeBtn("➕  Nueva especialidad", CPurple);
            btnNuevaEsp.Dock = DockStyle.Bottom; btnNuevaEsp.Height = 36;
            pIzq.Controls.Add(lstEsp);
            pIzq.Controls.Add(btnNuevaEsp);

            var sep  = new Panel { Dock = DockStyle.Left, Width = 1, BackColor = Color.FromArgb(200, 220, 228) };
            var pDer = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(10) };

            var txtNombre = MakeTxt(pDer, "Nombre *",    10);
            var txtDescr  = MakeTxt(pDer, "Descripción", 60, multiline: true);
            var chkActivo = new CheckBox { Text = "Activo", Left = 130, Top = 148, Checked = true, Font = new Font("Segoe UI", 9f) };
            pDer.Controls.Add(chkActivo);

            AddSectionLabel(pDer, "Profesionales con esta especialidad", 185);
            var lblProfs = new Label { Left = 10, Top = 215, Width = 560, Height = 80, AutoSize = false, Font = new Font("Segoe UI", 8.5f, FontStyle.Italic), ForeColor = Color.FromArgb(80, 80, 80) };
            pDer.Controls.Add(lblProfs);

            var btnGuardar  = MakeBtn("💾  Guardar", CCyan);
            var btnEliminar = MakeBtn("🗑  Eliminar", Color.FromArgb(183, 28, 28));
            btnGuardar.Left  = 10;  btnGuardar.Top  = 310; btnGuardar.Width = 160; btnGuardar.Height = 34;
            btnEliminar.Left = 180; btnEliminar.Top = 310; btnEliminar.Width = 160; btnEliminar.Height = 34;
            pDer.Controls.Add(btnGuardar);
            pDer.Controls.Add(btnEliminar);

            tab.Controls.Add(pDer);
            tab.Controls.Add(sep);
            tab.Controls.Add(pIzq);

            Especialidad? espActual = null;

            void CargarLista()
            {
                using var ctx = new CentroContext();
                lstEsp.DataSource    = ctx.Especialidades.OrderBy(e => e.Nombre).ToList();
                lstEsp.DisplayMember = "Nombre";
                lstEsp.ValueMember   = "Id";
            }

            void MostrarEsp(Especialidad? e)
            {
                espActual         = e;
                txtNombre.Text    = e?.Nombre      ?? "";
                txtDescr.Text     = e?.Descripcion ?? "";
                chkActivo.Checked = e?.Activo      ?? true;
                btnEliminar.Enabled = e != null;
                if (e != null)
                {
                    using var ctx = new CentroContext();
                    var profs = ctx.Especialidades.Include(x => x.Profesionales)
                        .First(x => x.Id == e.Id).Profesionales.Where(p => p.Activo).Select(p => p.NombreCompleto).ToList();
                    lblProfs.Text = profs.Count == 0 ? "(Ninguno)" : string.Join("  ·  ", profs);
                }
                else lblProfs.Text = "";
            }

            lstEsp.SelectedIndexChanged += (_, _) => MostrarEsp(lstEsp.SelectedItem as Especialidad);
            btnNuevaEsp.Click           += (_, _) => { lstEsp.ClearSelected(); MostrarEsp(null); txtNombre.Focus(); };

            btnGuardar.Click += (_, _) =>
            {
                if (string.IsNullOrWhiteSpace(txtNombre.Text))
                { MessageBox.Show("El nombre es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning); txtNombre.Focus(); return; }
                try
                {
                    using var ctx = new CentroContext();
                    Especialidad esp = (espActual == null || espActual.Id == 0)
                        ? new Especialidad()
                        : ctx.Especialidades.Find(espActual.Id)!;
                    if (espActual == null || espActual.Id == 0) ctx.Especialidades.Add(esp);
                    esp.Nombre      = txtNombre.Text.Trim();
                    esp.Descripcion = txtDescr.Text.Trim().NullIfEmpty();
                    esp.Activo      = chkActivo.Checked;
                    ctx.SaveChanges();
                    CargarLista();
                    MessageBox.Show("Guardado.", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex) { MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            };

            btnEliminar.Click += (_, _) =>
            {
                if (espActual == null) return;
                try
                {
                    using var ctx = new CentroContext();
                    bool tieneReservas = ctx.Reservas.Any(r => r.EspecialidadId == espActual.Id);
                    if (tieneReservas)
                    {
                        MessageBox.Show(
                            $"No se puede eliminar '{espActual.Nombre}' porque tiene reservas asociadas.",
                            "Eliminación no permitida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    if (MessageBox.Show($"¿Eliminar definitivamente '{espActual.Nombre}'?\nEsta acción no se puede deshacer.",
                        "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
                    var e = ctx.Especialidades.Find(espActual.Id);
                    if (e != null) { ctx.Especialidades.Remove(e); ctx.SaveChanges(); }
                    CargarLista(); MostrarEsp(null);
                }
                catch (Exception ex) { MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            };

            CargarLista();
            btnEliminar.Enabled = false;
            return tab;
        }

        // ══════════════════════════════════════════════════
        //  TAB 3 — CONFIGURACIÓN
        // ══════════════════════════════════════════════════
        private TabPage CrearTabServiciosProfesional()
        {
            var tab = new TabPage("📋  Servicios") { BackColor = Color.FromArgb(245, 248, 250) };

            // ── Barra superior ────────────────────────────────
            var pTop = new Panel { Dock = DockStyle.Top, Height = 46, BackColor = CLight, Padding = new Padding(8, 8, 8, 0) };

            pTop.Controls.Add(new Label { Text = "Profesional:", Left = 8, Top = 14, AutoSize = true, Font = new Font("Segoe UI", 9f), ForeColor = CDark });

            var cmbProf = new ComboBox { Left = 96, Top = 11, Width = 260, DropDownStyle = ComboBoxStyle.DropDown, AutoCompleteMode = AutoCompleteMode.SuggestAppend, AutoCompleteSource = AutoCompleteSource.ListItems, Font = new Font("Segoe UI", 9f) };
            pTop.Controls.Add(cmbProf);

            var btnNuevo = new Button
            {
                Text = "➕  Nuevo", Left = 370, Top = 9, Width = 110, Height = 30,
                BackColor = CCyan, ForeColor = Color.White, FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold)
            };
            btnNuevo.FlatAppearance.BorderSize = 0;
            pTop.Controls.Add(btnNuevo);

            tab.Controls.Add(pTop);

            // ── Grid ─────────────────────────────────────────
            var dgv = new DataGridView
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

            dgv.Columns.Add(new DataGridViewTextBoxColumn  { Name = "ColProfesional", HeaderText = "Profesional",    Width = 170 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn  { Name = "ColDesc",        HeaderText = "Descripción",    Width = 380, DataPropertyName = "Descripcion" });
            dgv.Columns.Add(new DataGridViewTextBoxColumn  { Name = "ColPrecio",      HeaderText = "Precio ($)",     Width = 100, DataPropertyName = "Precio",          DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "N0" } });
            dgv.Columns.Add(new DataGridViewTextBoxColumn  { Name = "ColNotas",       HeaderText = "Notas",          AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, DataPropertyName = "Notas" });
            dgv.Columns.Add(new DataGridViewCheckBoxColumn { Name = "ColActivo",      HeaderText = "Activo",         Width = 60,  DataPropertyName = "Activo", DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter }, Visible = false });

            tab.Controls.Add(dgv);

            // ── Barra inferior ────────────────────────────────
            var pBottom = new Panel { Dock = DockStyle.Bottom, Height = 44, BackColor = CLight };

            var btnEditar = new Button { Text = "✏  Editar", Left = 8, Top = 7, Width = 110, Height = 30, BackColor = CCyan, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9f, FontStyle.Bold) };
            btnEditar.FlatAppearance.BorderSize = 0;
            pBottom.Controls.Add(btnEditar);

            var btnEliminar = new Button { Text = "🗑  Eliminar", Left = 126, Top = 7, Width = 110, Height = 30, BackColor = Color.FromArgb(183, 28, 28), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9f, FontStyle.Bold) };
            btnEliminar.FlatAppearance.BorderSize = 0;
            pBottom.Controls.Add(btnEliminar);

            tab.Controls.Add(pBottom);

            // ── Dock ordering ─────────────────────────────────
            tab.Controls.SetChildIndex(dgv,     0);
            tab.Controls.SetChildIndex(pBottom, 1);
            tab.Controls.SetChildIndex(pTop,    2);

            // ── Lógica ────────────────────────────────────────
            List<ServicioProfesional> servicios = new();
            List<Profesional>         profs     = new();

            void CargarServicios()
            {
                using var ctx = new CentroContext();
                var query = ctx.ServiciosProfesional
                    .Include(s => s.Profesional)
                    .AsQueryable();

                if (cmbProf.SelectedValue is int profId)
                    query = query.Where(s => s.ProfesionalId == profId);

                servicios = query.OrderBy(s => s.ProfesionalId).ThenBy(s => s.Id).ToList();
                dgv.Rows.Clear();
                foreach (var s in servicios)
                {
                    var i = dgv.Rows.Add();
                    var row = dgv.Rows[i];
                    row.Tag                           = s.Id;
                    row.Cells["ColProfesional"].Value = s.Profesional?.NombreCompleto ?? "";
                    row.Cells["ColDesc"].Value        = s.Descripcion;
                    row.Cells["ColPrecio"].Value      = s.Precio;
                    row.Cells["ColNotas"].Value       = s.Notas;
                    row.Cells["ColActivo"].Value      = s.Activo;
                }
            }

            // Cargar profesionales en combo (con opción "Todos")
            tab.VisibleChanged += (_, _) =>
            {
                if (!tab.Visible) return;
                using var ctx = new CentroContext();
                profs = ctx.Profesionales.Where(p => p.Activo).OrderBy(p => p.NombreCompleto).ToList();
                var items = new List<object> { new { Id = (int?)null, NombreCompleto = "(Todos)" } };
                items.AddRange(profs.Select(p => new { Id = (int?)p.Id, p.NombreCompleto }).Cast<object>());
                cmbProf.DataSource    = items;
                cmbProf.DisplayMember = "NombreCompleto";
                cmbProf.ValueMember   = "Id";
                cmbProf.SelectedIndex = 0;
                CargarServicios();
            };

            cmbProf.SelectedIndexChanged += (_, _) => CargarServicios();

            ServicioProfesional? ServicioDeRow(DataGridViewRow? row) =>
                row?.Tag is int id ? servicios.FirstOrDefault(s => s.Id == id) : null;

            dgv.CellDoubleClick += (_, e) =>
            {
                if (e.RowIndex < 0) return;
                var s = ServicioDeRow(dgv.Rows[e.RowIndex]);
                if (s == null) return;
                using var form = new FormEditarServicio(s, profs);
                if (form.ShowDialog(this) == DialogResult.OK) CargarServicios();
            };

            btnEditar.Click += (_, _) =>
            {
                var s = ServicioDeRow(dgv.CurrentRow);
                if (s == null) return;
                using var form = new FormEditarServicio(s, profs);
                if (form.ShowDialog(this) == DialogResult.OK) CargarServicios();
            };

            btnNuevo.Click += (_, _) =>
            {
                var profId = cmbProf.SelectedValue as int? ?? (profs.Count > 0 ? (int?)profs[0].Id : null);
                var nuevo  = new ServicioProfesional { ProfesionalId = profId ?? 0, Activo = true };
                using var form = new FormEditarServicio(nuevo, profs);
                if (form.ShowDialog(this) == DialogResult.OK) CargarServicios();
            };

            btnEliminar.Click += (_, _) =>
            {
                var s = ServicioDeRow(dgv.CurrentRow);
                if (s == null) return;
                var txt = s.Descripcion.Length > 60 ? s.Descripcion[..60] + "…" : s.Descripcion;
                if (MessageBox.Show($"¿Eliminar:\n\"{txt}\"?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
                using var ctx = new CentroContext();
                var ent = ctx.ServiciosProfesional.Find(s.Id);
                if (ent != null) { ctx.ServiciosProfesional.Remove(ent); ctx.SaveChanges(); }
                CargarServicios();
            };

            return tab;
        }

        private TabPage CrearTabConfiguracion()
        {
            var tab   = new TabPage("⚙  Configuración") { BackColor = Color.FromArgb(245, 248, 250) };
            var panel = new Panel { Dock = DockStyle.Fill, AutoScroll = true };
            tab.Controls.Add(panel);

            AddSectionLabel(panel, "Cobros de arriendo de box", 20);
            int y = 58;
            panel.Controls.Add(MakeLabel("Tarifa por hora ($):", y));
            var nudTarifa = new NumericUpDown { Left = 220, Top = y, Width = 160, Maximum = 999999, ThousandsSeparator = true, Font = new Font("Segoe UI", 10f), Value = AppConfig.TarifaArriendoHora };
            panel.Controls.Add(nudTarifa);
            y += 46;
            panel.Controls.Add(MakeLabel("Tarifa media hora ($):", y));
            var nudTarifaMH = new NumericUpDown { Left = 220, Top = y, Width = 160, Maximum = 999999, ThousandsSeparator = true, Font = new Font("Segoe UI", 10f), Value = AppConfig.TarifaMediaHora };
            panel.Controls.Add(nudTarifaMH);

            AddSectionLabel(panel, "Packs de box", 160);
            y = 198;
            panel.Controls.Add(MakeLabel("Monto del pack ($):", y));
            var nudPackMonto = new NumericUpDown { Left = 220, Top = y, Width = 160, Maximum = 999999, ThousandsSeparator = true, Font = new Font("Segoe UI", 10f), Value = AppConfig.TarifaPack };
            panel.Controls.Add(nudPackMonto);
            y += 46;
            panel.Controls.Add(MakeLabel("Sesiones por pack:", y));
            var nudPackSes = new NumericUpDown { Left = 220, Top = y, Width = 100, Maximum = 100, Minimum = 1, Font = new Font("Segoe UI", 10f), Value = AppConfig.SesionesPack };
            panel.Controls.Add(nudPackSes);

            AddSectionLabel(panel, "Horario de atención", 310);
            y = 348;
            panel.Controls.Add(MakeLabel("Hora de inicio:", y));
            var dtpInicio = new DateTimePicker { Left = 220, Top = y, Width = 120, Format = DateTimePickerFormat.Time, ShowUpDown = true, Value = DateTime.Today.Add(AppConfig.HorarioInicio.ToTimeSpan()) };
            panel.Controls.Add(dtpInicio);
            y += 46;
            panel.Controls.Add(MakeLabel("Intervalo (min):", y));
            var nudIntervalo = new NumericUpDown { Left = 220, Top = y, Width = 100, Maximum = 60, Minimum = 15, Increment = 15, Font = new Font("Segoe UI", 10f), Value = AppConfig.IntervaloMinutos };
            panel.Controls.Add(nudIntervalo);
            y += 46;
            panel.Controls.Add(MakeLabel("Hora de fin:", y));
            var finInicial = DateTime.Today.Add(AppConfig.HorarioInicio.ToTimeSpan())
                                           .AddMinutes((AppConfig.SlotsCantidad - 1) * AppConfig.IntervaloMinutos);
            var dtpFin = new DateTimePicker { Left = 220, Top = y, Width = 120, Format = DateTimePickerFormat.Time, ShowUpDown = true, Value = finInicial };
            panel.Controls.Add(dtpFin);

            y += 60;
            var btnGuardar = MakeBtn("💾  Guardar configuración", CCyan);
            btnGuardar.Left = 220; btnGuardar.Top = y; btnGuardar.Width = 220; btnGuardar.Height = 36;
            panel.Controls.Add(btnGuardar);

            btnGuardar.Click += (_, _) =>
            {
                try
                {
                    var tsInicio = dtpInicio.Value.TimeOfDay;
                    var tsFin    = dtpFin.Value.TimeOfDay;
                    if (tsFin <= tsInicio)
                    {
                        MessageBox.Show("La hora de fin debe ser posterior a la hora de inicio.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    int intervalo = (int)nudIntervalo.Value;
                    int slots = (int)Math.Round((tsFin - tsInicio).TotalMinutes / intervalo) + 1;
                    slots = Math.Max(1, slots);

                    using var ctx = new CentroContext();
                    void Set(string k, string v) { var c = ctx.Configuracion.FirstOrDefault(x => x.Clave == k); if (c == null) ctx.Configuracion.Add(new Configuracion { Clave = k, Valor = v }); else c.Valor = v; }
                    Set("tarifa_arriendo_hora",      nudTarifa.Value.ToString("0"));
                    Set("tarifa_media_hora",         nudTarifaMH.Value.ToString("0"));
                    Set("pack_monto",                nudPackMonto.Value.ToString("0"));
                    Set("pack_sesiones",             nudPackSes.Value.ToString("0"));
                    Set("horario_inicio",            dtpInicio.Value.ToString("HH:mm"));
                    Set("horario_intervalo_minutos", nudIntervalo.Value.ToString("0"));
                    Set("horario_slots_cantidad",    slots.ToString());
                    ctx.SaveChanges();
                    AppConfig.Cargar(ctx);
                    MessageBox.Show("Configuración guardada.", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex) { MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            };

            return tab;
        }

        // ── Helpers ────────────────────────────────────────
        // ══════════════════════════════════════════════════
        //  TAB — FERIADOS
        // ══════════════════════════════════════════════════
        private TabPage CrearTabFeriados()
        {
            var tab = new TabPage("📅  Feriados") { BackColor = Color.FromArgb(245, 248, 250) };

            var dgv = new DataGridView
            {
                Dock = DockStyle.Fill, AutoGenerateColumns = false,
                AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false, RowHeadersVisible = false,
                BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
                ColumnHeadersHeight = 32, Font = new Font("Segoe UI", 9f),
                RowTemplate = { Height = 28 }
            };
            dgv.ColumnHeadersDefaultCellStyle.BackColor  = CDark;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor  = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font       = new Font("Segoe UI", 9f, FontStyle.Bold);
            dgv.EnableHeadersVisualStyles                 = false;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(255, 245, 245);
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "ColFecha", HeaderText = "Fecha", Width = 130 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "ColDesc",  HeaderText = "Descripción", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });

            // ── Panel filtros ──
            var pFiltro = new Panel { Dock = DockStyle.Bottom, Height = 44, BackColor = Color.FromArgb(235, 240, 245) };
            var lblAno  = new Label   { Text = "Año:", Left = 8,   Top = 13, Width = 38, TextAlign = ContentAlignment.MiddleRight, Font = new Font("Segoe UI", 9f) };
            var cmbAno  = new ComboBox { Left = 50,  Top = 10, Width = 80,  DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9f) };
            var lblMes  = new Label   { Text = "Mes:", Left = 142, Top = 13, Width = 38, TextAlign = ContentAlignment.MiddleRight, Font = new Font("Segoe UI", 9f) };
            var cmbMes  = new ComboBox { Left = 184, Top = 10, Width = 120, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9f) };
            cmbMes.Items.AddRange(["Todos", "Enero", "Febrero", "Marzo", "Abril", "Mayo", "Junio",
                                    "Julio", "Agosto", "Septiembre", "Octubre", "Noviembre", "Diciembre"]);
            cmbMes.SelectedIndex = 0;
            pFiltro.Controls.AddRange([lblAno, cmbAno, lblMes, cmbMes]);

            // ── Panel botones ──
            var pBottom     = new Panel  { Dock = DockStyle.Bottom, Height = 44, BackColor = CLight };
            var btnNuevo    = new Button { Text = "➕  Nuevo",    Left = 8,   Top = 7, Width = 110, Height = 30, BackColor = CCyan,                           ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9f, FontStyle.Bold) };
            var btnEditar   = new Button { Text = "✏  Editar",    Left = 126, Top = 7, Width = 110, Height = 30, BackColor = Color.FromArgb(45, 90, 110),     ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9f, FontStyle.Bold) };
            var btnEliminar = new Button { Text = "🗑  Eliminar", Left = 244, Top = 7, Width = 110, Height = 30, BackColor = Color.FromArgb(183, 28, 28),     ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9f, FontStyle.Bold) };
            btnNuevo.FlatAppearance.BorderSize    = 0;
            btnEditar.FlatAppearance.BorderSize   = 0;
            btnEliminar.FlatAppearance.BorderSize = 0;
            pBottom.Controls.AddRange([btnNuevo, btnEditar, btnEliminar]);

            tab.Controls.Add(dgv);
            tab.Controls.Add(pFiltro);
            tab.Controls.Add(pBottom);
            tab.Controls.SetChildIndex(dgv,      0);
            tab.Controls.SetChildIndex(pFiltro,  1);
            tab.Controls.SetChildIndex(pBottom,  2);

            List<Feriado> feriados = new();

            void AplicarFiltro()
            {
                var filtro = feriados.AsEnumerable();
                if (cmbAno.SelectedItem is int ano) filtro = filtro.Where(f => f.Fecha.Year == ano);
                if (cmbMes.SelectedIndex > 0)       filtro = filtro.Where(f => f.Fecha.Month == cmbMes.SelectedIndex);
                dgv.Rows.Clear();
                foreach (var f in filtro)
                {
                    var i   = dgv.Rows.Add();
                    var row = dgv.Rows[i];
                    row.Tag                     = f.Id;
                    row.Cells["ColFecha"].Value = f.Fecha.ToString("dd/MM/yyyy");
                    row.Cells["ColDesc"].Value  = f.Descripcion;
                }
            }

            void Cargar()
            {
                using var ctx = new CentroContext();
                feriados = ctx.Feriados.OrderBy(f => f.Fecha).ToList();

                int? selAno = cmbAno.SelectedItem is int y ? y : (int?)null;
                cmbAno.Items.Clear();
                cmbAno.Items.Add("Todos");
                foreach (var yr in feriados.Select(f => f.Fecha.Year).Distinct().OrderBy(x => x))
                    cmbAno.Items.Add(yr);
                cmbAno.SelectedItem = selAno.HasValue && cmbAno.Items.Contains(selAno.Value)
                    ? (object)selAno.Value : "Todos";

                AplicarFiltro();
            }

            tab.VisibleChanged += (_, _) => { if (tab.Visible) Cargar(); };

            cmbAno.SelectedIndexChanged += (_, _) => AplicarFiltro();
            cmbMes.SelectedIndexChanged += (_, _) => AplicarFiltro();

            btnNuevo.Click += (_, _) =>
            {
                using var dlg = new FormEditarFeriado(null);
                if (dlg.ShowDialog(this) == DialogResult.OK) Cargar();
            };

            btnEditar.Click += (_, e) =>
            {
                if (dgv.CurrentRow?.Tag is not int id) return;
                var f = feriados.FirstOrDefault(x => x.Id == id);
                if (f == null) return;
                using var dlg = new FormEditarFeriado(f);
                if (dlg.ShowDialog(this) == DialogResult.OK) Cargar();
            };

            btnEliminar.Click += (_, _) =>
            {
                if (dgv.CurrentRow?.Tag is not int id) return;
                var f = feriados.FirstOrDefault(x => x.Id == id);
                if (f == null) return;
                if (MessageBox.Show($"¿Eliminar feriado \"{f.Descripcion}\"?", "Confirmar",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
                using var ctx = new CentroContext();
                var ent = ctx.Feriados.Find(id);
                if (ent != null) { ctx.Feriados.Remove(ent); ctx.SaveChanges(); }
                Cargar();
            };

            dgv.CellDoubleClick += (_, e) =>
            {
                if (e.RowIndex < 0 || dgv.Rows[e.RowIndex].Tag is not int id) return;
                var f = feriados.FirstOrDefault(x => x.Id == id);
                if (f == null) return;
                using var dlg = new FormEditarFeriado(f);
                if (dlg.ShowDialog(this) == DialogResult.OK) Cargar();
            };

            return tab;
        }

        private static Button MakeBtn(string text, Color back)
        {
            var b = new Button { Text = text, BackColor = back, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9f, FontStyle.Bold), Height = 32 };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }

        private static Label MakeLabel(string text, int top) =>
            new Label { Text = text, Left = 20, Top = top + 3, Width = 195, Height = 24, TextAlign = ContentAlignment.MiddleRight, Font = new Font("Segoe UI", 9f), ForeColor = CDark };

        private static void AddSectionLabel(Panel parent, string text, int top)
        {
            var p = new Panel { Left = 10, Top = top, Width = 860, Height = 24, BackColor = CLight };
            p.Controls.Add(new Label { Text = text, Dock = DockStyle.Fill, Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = CDark, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(8, 0, 0, 0) });
            parent.Controls.Add(p);
        }

        private static TextBox MakeTxt(Panel parent, string label, int top, bool multiline = false)
        {
            parent.Controls.Add(new Label { Text = label, Left = 10, Top = top + 2, Width = 115, Height = 22, TextAlign = ContentAlignment.MiddleRight, Font = new Font("Segoe UI", 8.5f), ForeColor = CDark });
            var tb = new TextBox { Left = 130, Top = top, Width = 540, Font = new Font("Segoe UI", 9.5f), Multiline = multiline };
            if (multiline) tb.Height = 52;
            parent.Controls.Add(tb);
            return tb;
        }
    }

    internal class FormEditarFeriado : Form
    {
        private readonly Feriado? _feriado;
        private DateTimePicker dtpFecha  = null!;
        private TextBox        txtDesc   = null!;

        private static readonly Color CDark = Color.FromArgb(27, 58, 75);
        private static readonly Color CCyan = Color.FromArgb(58, 150, 170);

        public FormEditarFeriado(Feriado? feriado)
        {
            _feriado        = feriado;
            Text            = feriado == null ? "Nuevo Feriado" : "Editar Feriado";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition   = FormStartPosition.CenterParent;
            MaximizeBox     = false; MinimizeBox = false;
            BackColor       = Color.FromArgb(245, 248, 250);
            Font            = new Font("Segoe UI", 9f);
            ClientSize      = new Size(380, 200);

            var header = new Panel { Dock = DockStyle.Top, Height = 44, BackColor = CDark };
            header.Controls.Add(new Label { Text = Text, Dock = DockStyle.Fill, ForeColor = Color.White, Font = new Font("Segoe UI", 11f, FontStyle.Bold), TextAlign = ContentAlignment.MiddleCenter });
            Controls.Add(header);

            Controls.Add(new Label { Text = "Fecha:", Left = 20, Top = 62, Width = 100, Height = 24, TextAlign = ContentAlignment.MiddleRight, ForeColor = CDark });
            dtpFecha = new DateTimePicker { Left = 128, Top = 62, Width = 160, Format = DateTimePickerFormat.Short, Value = feriado != null ? feriado.Fecha.ToDateTime(TimeOnly.MinValue) : DateTime.Today };
            Controls.Add(dtpFecha);

            Controls.Add(new Label { Text = "Descripción:", Left = 20, Top = 98, Width = 100, Height = 24, TextAlign = ContentAlignment.MiddleRight, ForeColor = CDark });
            txtDesc = new TextBox { Left = 128, Top = 98, Width = 230, Text = feriado?.Descripcion ?? "" };
            Controls.Add(txtDesc);

            var btnOk = new Button { Text = "✔  Guardar", Left = 80, Top = 144, Width = 120, Height = 32, BackColor = CCyan, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
            btnOk.FlatAppearance.BorderSize = 0;
            btnOk.Click += BtnOk_Click;
            Controls.Add(btnOk);

            var btnCancelar = new Button { Text = "Cancelar", Left = 210, Top = 144, Width = 100, Height = 32, BackColor = Color.FromArgb(200, 200, 200), FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5f) };
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
            Controls.Add(btnCancelar);
        }

        private void BtnOk_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDesc.Text))
            {
                MessageBox.Show("Ingresa una descripción.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                using var ctx = new CentroContext();
                if (_feriado == null)
                {
                    ctx.Feriados.Add(new Feriado
                    {
                        Fecha       = DateOnly.FromDateTime(dtpFecha.Value),
                        Descripcion = txtDesc.Text.Trim()
                    });
                }
                else
                {
                    var ent = ctx.Feriados.Find(_feriado.Id);
                    if (ent != null) { ent.Fecha = DateOnly.FromDateTime(dtpFecha.Value); ent.Descripcion = txtDesc.Text.Trim(); }
                }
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
}
