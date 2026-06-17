namespace SistemaBancario.Forms
{
    partial class FormPrincipal
    {
        private System.ComponentModel.IContainer components = null;

        // ── Layout ───────────────────────────────────────────────────────────
        private Panel pnlSidebar;
        private Panel pnlTopBar;
        private TabControl tabMain;
        private TabPage tabCuentas;
        private TabPage tabOperaciones;
        private TabPage tabHistorial;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblStatus;

        // ── Sidebar ──────────────────────────────────────────────────────────
        private Label lblBankName;
        private Label lblBankTagline;
        private Panel pnlSepSide;
        private Label lblSideStats;
        private Label lblCuentasLabel;
        private Label lblCuentasVal;
        private Label lblSaldoTotalLabel;
        private Label lblSaldoTotalVal;
        private Panel pnlCuentaActiva;
        private Label lblCuentaActivaTitle;
        private Label lblCuentaActivaNum;
        private Label lblCuentaActivaTitular;
        private Label lblCuentaActivaSaldo;

        // ── Tab: Cuentas ─────────────────────────────────────────────────────
        private GroupBox grpNuevaCuenta;
        private Label lblTitular;
        private TextBox txtTitular;
        private Label lblSaldoInicial;
        private NumericUpDown nudSaldoInicial;
        private Button btnAbrirCuenta;
        private GroupBox grpBuscarCuenta;
        private Label lblBuscarNum;
        private TextBox txtBuscarNum;
        private Button btnBuscar;
        private Button btnMostrarTodas;
        private DataGridView dgvCuentas;

        // ── Tab: Operaciones ─────────────────────────────────────────────────
        private GroupBox grpSelCuenta;
        private Label lblOpCuenta;
        private TextBox txtOpCuenta;
        private Button btnCargarCuenta;
        private Panel pnlInfoCuenta;
        private Label lblInfoNombre;
        private Label lblInfoSaldo;

        private GroupBox grpDeposito;
        private Label lblDepMonto;
        private NumericUpDown nudDepMonto;
        private RadioButton rbDepInt;
        private RadioButton rbDepDbl;
        private Button btnDepositar;

        private GroupBox grpRetiro;
        private Label lblRetMonto;
        private NumericUpDown nudRetMonto;
        private RadioButton rbRetInt;
        private RadioButton rbRetDbl;
        private Button btnRetirar;

        private GroupBox grpTransferencia;
        private Label lblTrfDestino;
        private TextBox txtTrfDestino;
        private Label lblTrfMonto;
        private NumericUpDown nudTrfMonto;
        private Button btnTransferir;

        // ── Tab: Historial ───────────────────────────────────────────────────
        private GroupBox grpHistFiltro;
        private Label lblHistCuenta;
        private TextBox txtHistCuenta;
        private Button btnHistCargar;
        private Button btnHistTodas;
        private DataGridView dgvHistorial;
        private Label lblHistInfo;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            SuspendLayout();

            // ── Form ────────────────────────────────────────────────────────
            Text          = "Sistema Bancario — Banco Digital MX";
            Size          = new Size(1280, 800);
            MinimumSize   = new Size(1100, 720);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor     = Color.FromArgb(240, 242, 248);
            Font          = new Font("Segoe UI", 9.5f);

            // ════════════════════════════════════════════════════════════════
            //  SIDEBAR
            // ════════════════════════════════════════════════════════════════
            pnlSidebar = new Panel
            {
                Dock      = DockStyle.Left,
                Width     = 240,
                BackColor = Color.FromArgb(10, 17, 40),
            };

            lblBankName = new Label
            {
                Text      = "Banco\nDigital MX",
                Font      = new Font("Segoe UI", 16f, FontStyle.Bold),
                ForeColor = Color.White,
                Location  = new Point(18, 24),
                Size      = new Size(200, 60),
                AutoSize  = false,
            };
            lblBankTagline = new Label
            {
                Text      = "Sistema Bancario · .NET 8",
                Font      = new Font("Segoe UI", 8f),
                ForeColor = Color.FromArgb(120, 140, 200),
                Location  = new Point(20, 87),
                AutoSize  = true,
            };
            pnlSepSide = new Panel
            {
                BackColor = Color.FromArgb(35, 50, 90),
                Location  = new Point(16, 108),
                Size      = new Size(208, 1),
            };

            // Stats block
            lblSideStats = new Label
            {
                Text      = "RESUMEN GLOBAL",
                Font      = new Font("Segoe UI", 7.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 130, 190),
                Location  = new Point(20, 120),
                AutoSize  = true,
            };
            lblCuentasLabel = SideSmallLabel("Cuentas activas", new Point(20, 142));
            lblCuentasVal   = SideBigLabel("0", new Point(20, 158));
            lblSaldoTotalLabel = SideSmallLabel("Saldo total del banco", new Point(20, 196));
            lblSaldoTotalVal   = SideBigLabel("$0.00", new Point(20, 212), Color.FromArgb(80, 220, 160));

            var sep2 = new Panel
            {
                BackColor = Color.FromArgb(35, 50, 90),
                Location  = new Point(16, 255),
                Size      = new Size(208, 1),
            };

            // Active account card
            pnlCuentaActiva = new Panel
            {
                BackColor = Color.FromArgb(18, 32, 70),
                Location  = new Point(14, 264),
                Size      = new Size(212, 130),
            };
            pnlCuentaActiva.Paint += (s, e) =>
            {
                using var pen = new Pen(Color.FromArgb(45, 65, 120), 1);
                e.Graphics.DrawRectangle(pen, 0, 0, pnlCuentaActiva.Width - 1, pnlCuentaActiva.Height - 1);
            };
            lblCuentaActivaTitle = new Label
            {
                Text      = "CUENTA ACTIVA",
                Font      = new Font("Segoe UI", 7f, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 140, 210),
                Location  = new Point(10, 10),
                AutoSize  = true,
            };
            lblCuentaActivaNum = new Label
            {
                Text      = "—",
                Font      = new Font("Segoe UI", 11f, FontStyle.Bold),
                ForeColor = Color.White,
                Location  = new Point(10, 28),
                Size      = new Size(190, 22),
                AutoSize  = false,
            };
            lblCuentaActivaTitular = new Label
            {
                Text      = "Selecciona una cuenta",
                Font      = new Font("Segoe UI", 8.5f),
                ForeColor = Color.FromArgb(160, 180, 220),
                Location  = new Point(10, 52),
                Size      = new Size(190, 20),
                AutoSize  = false,
            };
            var lblSaldoTitle = new Label
            {
                Text      = "Saldo disponible",
                Font      = new Font("Segoe UI", 7.5f),
                ForeColor = Color.FromArgb(100, 130, 180),
                Location  = new Point(10, 80),
                AutoSize  = true,
            };
            lblCuentaActivaSaldo = new Label
            {
                Text      = "$0.00",
                Font      = new Font("Segoe UI", 17f, FontStyle.Bold),
                ForeColor = Color.FromArgb(80, 220, 160),
                Location  = new Point(10, 97),
                AutoSize  = true,
            };
            pnlCuentaActiva.Controls.AddRange(new Control[]
            {
                lblCuentaActivaTitle, lblCuentaActivaNum,
                lblCuentaActivaTitular, lblSaldoTitle, lblCuentaActivaSaldo,
            });

            pnlSidebar.Controls.AddRange(new Control[]
            {
                lblBankName, lblBankTagline, pnlSepSide,
                lblSideStats, lblCuentasLabel, lblCuentasVal,
                lblSaldoTotalLabel, lblSaldoTotalVal,
                sep2, pnlCuentaActiva,
            });

            // ════════════════════════════════════════════════════════════════
            //  TOP BAR
            // ════════════════════════════════════════════════════════════════
            pnlTopBar = new Panel
            {
                Dock      = DockStyle.Top,
                Height    = 52,
                BackColor = Color.White,
            };
            pnlTopBar.Paint += (s, e) =>
            {
                e.Graphics.DrawLine(new Pen(Color.FromArgb(220, 224, 234)),
                    0, pnlTopBar.Height - 1, pnlTopBar.Width, pnlTopBar.Height - 1);
            };
            var lblPageTitle = new Label
            {
                Text      = "Sistema Bancario",
                Font      = new Font("Segoe UI", 13f, FontStyle.Bold),
                ForeColor = Color.FromArgb(10, 17, 40),
                Location  = new Point(20, 14),
                AutoSize  = true,
            };
            pnlTopBar.Controls.Add(lblPageTitle);

            // ════════════════════════════════════════════════════════════════
            //  TAB CONTROL
            // ════════════════════════════════════════════════════════════════
            tabMain = new TabControl
            {
                Dock      = DockStyle.Fill,
                Font      = new Font("Segoe UI", 10f),
                Padding   = new Point(18, 8),
            };
            tabCuentas      = new TabPage("  Cuentas  ");
            tabOperaciones  = new TabPage("  Operaciones  ");
            tabHistorial    = new TabPage("  Historial  ");
            tabMain.TabPages.AddRange(new[] { tabCuentas, tabOperaciones, tabHistorial });
            tabMain.DrawMode = TabDrawMode.Normal;

            // ─────────────────────── TAB: CUENTAS ────────────────────────────
            tabCuentas.BackColor = Color.FromArgb(240, 242, 248);
            tabCuentas.Padding   = new Padding(16, 14, 16, 14);

            grpNuevaCuenta = MakeGroup("Nueva Cuenta", new Point(14, 12), new Size(340, 150));

            lblTitular = MakeLabel("Titular de la cuenta", new Point(14, 30));
            txtTitular = MakeTextBox(new Point(14, 52), 300);
            txtTitular.PlaceholderText = "Nombre completo…";

            lblSaldoInicial = MakeLabel("Saldo inicial ($)", new Point(14, 86));
            nudSaldoInicial = MakeNud(new Point(14, 108), 300, 0, 10_000_000, 500);

            btnAbrirCuenta = MakeBtn("  Abrir Cuenta", new Point(14, 108), BtnColor.Green);
            btnAbrirCuenta.Location = new Point(14, 108);
            // Repositioned below
            nudSaldoInicial.Size = new Size(190, 30);
            btnAbrirCuenta.Location = new Point(216, 106);
            btnAbrirCuenta.Size     = new Size(98, 32);

            grpNuevaCuenta.Controls.AddRange(new Control[]
                { lblTitular, txtTitular, lblSaldoInicial, nudSaldoInicial, btnAbrirCuenta });

            grpBuscarCuenta = MakeGroup("Buscar Cuenta", new Point(370, 12), new Size(350, 90));
            lblBuscarNum = MakeLabel("Número de cuenta", new Point(14, 30));
            txtBuscarNum = MakeTextBox(new Point(14, 52), 200);
            txtBuscarNum.PlaceholderText = "MX001001…";
            btnBuscar      = MakeBtn("🔍  Buscar",   new Point(224, 50), BtnColor.Navy);
            btnMostrarTodas = MakeBtn("↩  Todas",    new Point(224, 50), BtnColor.Gray);
            btnBuscar.Size        = new Size(110, 32);
            btnMostrarTodas.Size  = new Size(90, 32);
            btnBuscar.Location    = new Point(218, 50);
            btnMostrarTodas.Location = new Point(218, 50); // repositioned after

            grpBuscarCuenta.Controls.AddRange(new Control[]
                { lblBuscarNum, txtBuscarNum, btnBuscar, btnMostrarTodas });

            // Fix button positions in search group
            btnBuscar.Location       = new Point(220, 49);
            btnMostrarTodas.Location = new Point(220, 49); // stack vertically:
            btnMostrarTodas.Location = new Point(220, 49);
            btnBuscar.Size           = new Size(114, 30);
            // put mostrar todas elsewhere
            btnMostrarTodas.Location = new Point(14, 52);
            btnBuscar.Location       = new Point(218, 49);
            txtBuscarNum.Size        = new Size(196, 30);
            // Final layout: textbox | Buscar btn; Todas btn separate
            var btnTodas2 = MakeBtn("↩  Mostrar todas", new Point(736, 12), BtnColor.Gray);
            btnTodas2.Size = new Size(150, 32);
            btnMostrarTodas = btnTodas2;

            dgvCuentas = MakeGrid();
            dgvCuentas.Dock    = DockStyle.None;
            dgvCuentas.Location = new Point(14, 116);
            dgvCuentas.Size     = new Size(890, 500);
            dgvCuentas.Anchor   = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            tabCuentas.Controls.AddRange(new Control[]
                { grpNuevaCuenta, grpBuscarCuenta, btnMostrarTodas, dgvCuentas });

            // ─────────────────────── TAB: OPERACIONES ────────────────────────
            tabOperaciones.BackColor = Color.FromArgb(240, 242, 248);
            tabOperaciones.Padding   = new Padding(16, 14, 16, 14);

            grpSelCuenta = MakeGroup("Seleccionar Cuenta", new Point(14, 12), new Size(860, 80));
            lblOpCuenta = MakeLabel("Número de cuenta a operar", new Point(14, 30));
            txtOpCuenta = MakeTextBox(new Point(14, 52), 220);
            btnCargarCuenta = MakeBtn("⚡  Cargar cuenta", new Point(244, 50), BtnColor.Navy);
            btnCargarCuenta.Size = new Size(160, 30);

            pnlInfoCuenta = new Panel
            {
                BackColor = Color.FromArgb(225, 240, 255),
                Location  = new Point(420, 40),
                Size      = new Size(420, 30),
            };
            pnlInfoCuenta.Paint += (s, e) =>
            {
                using var pen = new Pen(Color.FromArgb(180, 210, 250), 1);
                e.Graphics.DrawRectangle(pen, 0, 0, pnlInfoCuenta.Width - 1, pnlInfoCuenta.Height - 1);
            };
            lblInfoNombre = new Label
            {
                Text      = "Sin cuenta cargada",
                Font      = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = Color.FromArgb(10, 50, 120),
                Location  = new Point(8, 7),
                AutoSize  = true,
            };
            lblInfoSaldo = new Label
            {
                Text      = "",
                Font      = new Font("Segoe UI", 9f),
                ForeColor = Color.FromArgb(10, 100, 60),
                Location  = new Point(260, 7),
                AutoSize  = true,
            };
            pnlInfoCuenta.Controls.AddRange(new Control[] { lblInfoNombre, lblInfoSaldo });

            grpSelCuenta.Controls.AddRange(new Control[]
                { lblOpCuenta, txtOpCuenta, btnCargarCuenta, pnlInfoCuenta });

            // Depositar
            grpDeposito = MakeGroup("Depósito", new Point(14, 108), new Size(265, 155));
            lblDepMonto = MakeLabel("Monto ($)", new Point(14, 28));
            nudDepMonto = MakeNud(new Point(14, 50), 230, 0.01, 10_000_000, 100);
            rbDepInt = new RadioButton { Text = "Entero (int)", Location = new Point(14, 88), AutoSize = true, Font = new Font("Segoe UI", 9f), Checked = true, ForeColor = Color.FromArgb(40,50,80) };
            rbDepDbl = new RadioButton { Text = "Decimal (double)", Location = new Point(14, 110), AutoSize = true, Font = new Font("Segoe UI", 9f), ForeColor = Color.FromArgb(40,50,80) };
            btnDepositar = MakeBtn("⬆  Depositar", new Point(14, 112), BtnColor.Green);
            btnDepositar.Location = new Point(14, 112);
            btnDepositar.Size     = new Size(230, 34);
            grpDeposito.Controls.AddRange(new Control[] { lblDepMonto, nudDepMonto, rbDepInt, rbDepDbl, btnDepositar });

            // Retirar
            grpRetiro = MakeGroup("Retiro", new Point(294, 108), new Size(265, 155));
            lblRetMonto = MakeLabel("Monto ($)", new Point(14, 28));
            nudRetMonto = MakeNud(new Point(14, 50), 230, 0.01, 10_000_000, 100);
            rbRetInt = new RadioButton { Text = "Entero (int)", Location = new Point(14, 88), AutoSize = true, Font = new Font("Segoe UI", 9f), Checked = true, ForeColor = Color.FromArgb(40,50,80) };
            rbRetDbl = new RadioButton { Text = "Decimal (double)", Location = new Point(14, 110), AutoSize = true, Font = new Font("Segoe UI", 9f), ForeColor = Color.FromArgb(40,50,80) };
            btnRetirar = MakeBtn("⬇  Retirar", new Point(14, 112), BtnColor.Red);
            btnRetirar.Location = new Point(14, 112);
            btnRetirar.Size     = new Size(230, 34);
            grpRetiro.Controls.AddRange(new Control[] { lblRetMonto, nudRetMonto, rbRetInt, rbRetDbl, btnRetirar });

            // Transferencia
            grpTransferencia = MakeGroup("Transferencia", new Point(574, 108), new Size(300, 155));
            lblTrfDestino = MakeLabel("Número de cuenta destino", new Point(14, 28));
            txtTrfDestino = MakeTextBox(new Point(14, 50), 270);
            lblTrfMonto   = MakeLabel("Monto ($)", new Point(14, 86));
            nudTrfMonto   = MakeNud(new Point(14, 108), 270, 0.01, 10_000_000, 100);
            btnTransferir = MakeBtn("➡  Transferir", new Point(14, 108), BtnColor.Orange);
            nudTrfMonto.Size      = new Size(160, 30);
            btnTransferir.Location = new Point(182, 106);
            btnTransferir.Size    = new Size(102, 32);
            grpTransferencia.Controls.AddRange(new Control[]
                { lblTrfDestino, txtTrfDestino, lblTrfMonto, nudTrfMonto, btnTransferir });

            // Result panel (shows after operation)
            var pnlResultado = new Panel
            {
                BackColor = Color.FromArgb(230, 250, 238),
                Location  = new Point(14, 278),
                Size      = new Size(860, 320),
                Anchor    = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
            };
            pnlResultado.Paint += (s, e) =>
            {
                using var pen = new Pen(Color.FromArgb(150, 215, 175), 1);
                e.Graphics.DrawRectangle(pen, 0, 0, pnlResultado.Width - 1, pnlResultado.Height - 1);
            };
            var lblResultTitle = new Label
            {
                Text      = "HISTORIAL DE LA CUENTA ACTIVA",
                Font      = new Font("Segoe UI", 8f, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 110, 60),
                Location  = new Point(12, 10),
                AutoSize  = true,
            };
            // mini grid inside result
            var dgvMini = MakeGrid();
            dgvMini.Name     = "dgvMiniHistorial";
            dgvMini.Dock     = DockStyle.None;
            dgvMini.Location = new Point(0, 30);
            dgvMini.Size     = new Size(860, 288);
            dgvMini.Anchor   = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlResultado.Controls.AddRange(new Control[] { lblResultTitle, dgvMini });

            tabOperaciones.Controls.AddRange(new Control[]
            {
                grpSelCuenta, grpDeposito, grpRetiro, grpTransferencia, pnlResultado,
            });

            // ─────────────────────── TAB: HISTORIAL ──────────────────────────
            tabHistorial.BackColor = Color.FromArgb(240, 242, 248);
            tabHistorial.Padding   = new Padding(16, 14, 16, 14);

            grpHistFiltro = MakeGroup("Filtrar Historial", new Point(14, 12), new Size(860, 80));
            lblHistCuenta = MakeLabel("Número de cuenta (vacío = todas las cuentas)", new Point(14, 28));
            txtHistCuenta = MakeTextBox(new Point(14, 50), 220);
            txtHistCuenta.PlaceholderText = "MX001001…";
            btnHistCargar = MakeBtn("🔍  Cargar historial", new Point(244, 49), BtnColor.Navy);
            btnHistCargar.Size = new Size(170, 30);
            btnHistTodas = MakeBtn("↩  Todos los movimientos", new Point(424, 49), BtnColor.Gray);
            btnHistTodas.Size = new Size(200, 30);
            grpHistFiltro.Controls.AddRange(new Control[]
                { lblHistCuenta, txtHistCuenta, btnHistCargar, btnHistTodas });

            lblHistInfo = new Label
            {
                Text      = "Mostrando todos los movimientos",
                Font      = new Font("Segoe UI", 8.5f, FontStyle.Italic),
                ForeColor = Color.FromArgb(100, 110, 140),
                Location  = new Point(14, 100),
                AutoSize  = true,
            };

            dgvHistorial = MakeGrid();
            dgvHistorial.Dock     = DockStyle.None;
            dgvHistorial.Location = new Point(14, 118);
            dgvHistorial.Size     = new Size(890, 520);
            dgvHistorial.Anchor   = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            tabHistorial.Controls.AddRange(new Control[] { grpHistFiltro, lblHistInfo, dgvHistorial });

            // ════════════════════════════════════════════════════════════════
            //  STATUS BAR
            // ════════════════════════════════════════════════════════════════
            statusStrip = new StatusStrip { BackColor = Color.FromArgb(10, 17, 40) };
            lblStatus   = new ToolStripStatusLabel
            {
                Text      = "Sistema listo.",
                ForeColor = Color.FromArgb(160, 185, 240),
                Font      = new Font("Segoe UI", 8.5f),
            };
            statusStrip.Items.Add(lblStatus);

            // ── Assemble ─────────────────────────────────────────────────────
            var pnlRight = new Panel { Dock = DockStyle.Fill };
            pnlRight.Controls.Add(tabMain);
            pnlRight.Controls.Add(pnlTopBar);

            Controls.Add(pnlRight);
            Controls.Add(pnlSidebar);
            Controls.Add(statusStrip);

            ResumeLayout(false);
            PerformLayout();
        }

        // ════════════════════════════════════════════════════════════════════
        //  Helpers de diseño
        // ════════════════════════════════════════════════════════════════════

        private enum BtnColor { Green, Red, Navy, Gray, Orange }

        private static Button MakeBtn(string text, Point loc, BtnColor c)
        {
            var bc = c switch
            {
                BtnColor.Green  => Color.FromArgb(34, 139, 87),
                BtnColor.Red    => Color.FromArgb(192, 57, 43),
                BtnColor.Navy   => Color.FromArgb(26, 60, 140),
                BtnColor.Orange => Color.FromArgb(211, 112, 28),
                _               => Color.FromArgb(100, 110, 140),
            };
            var btn = new Button
            {
                Text      = text,
                Location  = loc,
                Size      = new Size(140, 32),
                FlatStyle = FlatStyle.Flat,
                BackColor = bc,
                ForeColor = Color.White,
                Font      = new Font("Segoe UI", 9f, FontStyle.Bold),
                Cursor    = Cursors.Hand,
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private static Label MakeLabel(string text, Point loc) =>
            new()
            {
                Text      = text,
                Font      = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(70, 85, 120),
                Location  = loc,
                AutoSize  = true,
            };

        private static TextBox MakeTextBox(Point loc, int width) =>
            new()
            {
                Location    = loc,
                Size        = new Size(width, 30),
                Font        = new Font("Segoe UI", 9.5f),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor   = Color.FromArgb(248, 249, 252),
            };

        private static NumericUpDown MakeNud(Point loc, int width, double min, double max, double inc) =>
            new()
            {
                Location      = loc,
                Size          = new Size(width, 30),
                Minimum       = (decimal)min,
                Maximum       = (decimal)max,
                Increment     = (decimal)inc,
                DecimalPlaces = 2,
                Font          = new Font("Segoe UI", 9.5f),
                BackColor     = Color.FromArgb(248, 249, 252),
                ThousandsSeparator = true,
            };

        private static GroupBox MakeGroup(string text, Point loc, Size size) =>
            new()
            {
                Text      = text,
                Location  = loc,
                Size      = size,
                Font      = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 50, 110),
                BackColor = Color.White,
            };

        private static DataGridView MakeGrid()
        {
            var dgv = new DataGridView
            {
                AllowUserToAddRows    = false,
                AllowUserToDeleteRows = false,
                ReadOnly              = true,
                SelectionMode         = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect           = false,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight   = 36,
                RowTemplate           = { Height = 30 },
                BackgroundColor       = Color.White,
                BorderStyle           = BorderStyle.None,
                GridColor             = Color.FromArgb(228, 232, 245),
                Font                  = new Font("Segoe UI", 9.5f),
                AutoSizeColumnsMode   = DataGridViewAutoSizeColumnsMode.Fill,
                EnableHeadersVisualStyles = false,
            };
            dgv.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor          = Color.White,
                ForeColor          = Color.FromArgb(30, 40, 70),
                SelectionBackColor = Color.FromArgb(210, 225, 255),
                SelectionForeColor = Color.FromArgb(10, 17, 40),
                Padding            = new Padding(4, 0, 0, 0),
            };
            dgv.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            { BackColor = Color.FromArgb(247, 249, 255) };
            dgv.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor  = Color.FromArgb(10, 17, 40),
                ForeColor  = Color.White,
                Font       = new Font("Segoe UI", 9f, FontStyle.Bold),
                Alignment  = DataGridViewContentAlignment.MiddleLeft,
                Padding    = new Padding(4, 0, 0, 0),
            };
            return dgv;
        }

        private static Label SideSmallLabel(string text, Point loc) =>
            new()
            {
                Text      = text,
                Font      = new Font("Segoe UI", 8f),
                ForeColor = Color.FromArgb(120, 145, 200),
                Location  = loc,
                AutoSize  = true,
            };

        private static Label SideBigLabel(string text, Point loc,
            Color? color = null) =>
            new()
            {
                Text      = text,
                Font      = new Font("Segoe UI", 20f, FontStyle.Bold),
                ForeColor = color ?? Color.White,
                Location  = loc,
                AutoSize  = true,
            };
    }
}
