using SistemaBancario.Models;
using SistemaBancario.Services;

namespace SistemaBancario.Forms
{
    public partial class FormPrincipal : Form
    {
        private readonly BancoRepository _banco = new();
        private CuentaBancaria? _cuentaActiva;

        public FormPrincipal()
        {
            InitializeComponent();
            AgregarEventos();
            CargarDemostracion();
            RefrescarGridCuentas(_banco.ObtenerTodas());
            RefrescarHistorialGlobal();
            ActualizarSidebar();
            SetStatus("Sistema Bancario iniciado. 5 cuentas de demostración cargadas.");
        }

        // ════════════════════════════════════════════════════════════════════
        //  EVENTOS
        // ════════════════════════════════════════════════════════════════════
        private void AgregarEventos()
        {
            // Tab Cuentas
            btnAbrirCuenta.Click   += BtnAbrirCuenta_Click;
            btnBuscar.Click        += BtnBuscar_Click;
            btnMostrarTodas.Click  += (s, e) => { RefrescarGridCuentas(_banco.ObtenerTodas()); SetStatus("Mostrando todas las cuentas."); };
            dgvCuentas.CellDoubleClick += DgvCuentas_DoubleClick;
            txtBuscarNum.KeyDown   += (s, e) => { if (e.KeyCode == Keys.Enter) BtnBuscar_Click(s, e); };

            // Tab Operaciones
            btnCargarCuenta.Click  += BtnCargarCuenta_Click;
            btnDepositar.Click     += BtnDepositar_Click;
            btnRetirar.Click       += BtnRetirar_Click;
            btnTransferir.Click    += BtnTransferir_Click;
            txtOpCuenta.KeyDown    += (s, e) => { if (e.KeyCode == Keys.Enter) BtnCargarCuenta_Click(s, e); };

            // Tab Historial
            btnHistCargar.Click    += BtnHistCargar_Click;
            btnHistTodas.Click     += (s, e) => { RefrescarHistorialGlobal(); lblHistInfo.Text = "Mostrando todos los movimientos de todas las cuentas."; };
        }

        // ════════════════════════════════════════════════════════════════════
        //  TAB CUENTAS
        // ════════════════════════════════════════════════════════════════════

        private void BtnAbrirCuenta_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitular.Text))
            { MsgError("El nombre del titular es requerido."); txtTitular.Focus(); return; }

            try
            {
                double saldoInicial = (double)nudSaldoInicial.Value;
                var cuenta = _banco.AbrirCuenta(txtTitular.Text.Trim(), saldoInicial);

                RefrescarGridCuentas(_banco.ObtenerTodas());
                ActualizarSidebar();
                RefrescarHistorialGlobal();

                txtTitular.Clear();
                nudSaldoInicial.Value = 0;

                SetStatus($"✅ Cuenta {cuenta.NumeroCuenta} abierta para {cuenta.Titular} con saldo inicial ${saldoInicial:N2}");
                MsgOk($"Cuenta creada exitosamente.\n\nNúmero de cuenta: {cuenta.NumeroCuenta}\nTitular: {cuenta.Titular}\nSaldo inicial: ${saldoInicial:N2}");

                // Seleccionar la nueva fila
                ResaltarFilaCuenta(cuenta.NumeroCuenta, dgvCuentas);
            }
            catch (Exception ex) { MsgError(ex.Message); }
        }

        private void BtnBuscar_Click(object? sender, EventArgs e)
        {
            var termino = txtBuscarNum.Text.Trim();
            if (string.IsNullOrEmpty(termino)) { MsgError("Escribe un número de cuenta para buscar."); return; }

            // Intentar exacto primero
            var exacta = _banco.BuscarPorNumero(termino);
            if (exacta != null)
            {
                RefrescarGridCuentas(new List<CuentaBancaria> { exacta });
                SetStatus($"🔍 Cuenta encontrada: {exacta.ObtenerResumen()}");
                return;
            }
            // Por titular
            var por_titular = _banco.BuscarPorTitular(termino);
            RefrescarGridCuentas(por_titular);
            SetStatus(por_titular.Count > 0
                ? $"🔍 {por_titular.Count} cuenta(s) encontrada(s) para '{termino}'."
                : $"Sin resultados para '{termino}'.");
        }

        private void DgvCuentas_DoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var num = dgvCuentas.Rows[e.RowIndex].Cells["CColNum"].Value?.ToString() ?? "";
            CargarCuentaActiva(num);
            tabMain.SelectedTab = tabOperaciones;
        }

        // ════════════════════════════════════════════════════════════════════
        //  TAB OPERACIONES
        // ════════════════════════════════════════════════════════════════════

        private void BtnCargarCuenta_Click(object? sender, EventArgs e)
        {
            var num = txtOpCuenta.Text.Trim();
            if (string.IsNullOrEmpty(num)) { MsgError("Ingresa el número de cuenta."); return; }
            CargarCuentaActiva(num);
        }

        private void CargarCuentaActiva(string numero)
        {
            var c = _banco.BuscarPorNumero(numero);
            if (c is null) { MsgError($"No existe una cuenta con el número '{numero.ToUpper()}'."); return; }

            _cuentaActiva = c;
            txtOpCuenta.Text = c.NumeroCuenta;

            // Actualizar panel de info
            lblInfoNombre.Text = $"{c.NumeroCuenta}  —  {c.Titular}";
            lblInfoSaldo.Text  = $"Saldo: ${c.Saldo:N2}";

            // Sidebar
            ActualizarSidebarCuentaActiva();

            // Mini historial
            RefrescarMiniHistorial(c);

            SetStatus($"⚡ Cuenta cargada: {c.NumeroCuenta} | {c.Titular} | Saldo: ${c.Saldo:N2}");
        }

        // ─── DEPOSITAR ────────────────────────────────────────────────────────
        private void BtnDepositar_Click(object? sender, EventArgs e)
        {
            if (!VerificarCuentaActiva()) return;
            double monto = (double)nudDepMonto.Value;

            try
            {
                double nuevoSaldo;

                if (rbDepInt.Checked)
                {
                    // Sobrecarga Depositar(int)
                    nuevoSaldo = _cuentaActiva!.Depositar((int)monto);
                    SetStatus($"✅ Depósito (int) de ${(int)monto:N0} realizado. Nuevo saldo: ${nuevoSaldo:N2}");
                    MsgOk($"Depósito exitoso  [Depositar(int)]\n\nMonto: ${(int)monto:N0}\nNuevo saldo: ${nuevoSaldo:N2}");
                }
                else
                {
                    // Sobrecarga Depositar(double)
                    nuevoSaldo = _cuentaActiva!.Depositar(monto);
                    SetStatus($"✅ Depósito (double) de ${monto:N2} realizado. Nuevo saldo: ${nuevoSaldo:N2}");
                    MsgOk($"Depósito exitoso  [Depositar(double)]\n\nMonto: ${monto:N2}\nNuevo saldo: ${nuevoSaldo:N2}");
                }

                PostOperacion();
            }
            catch (Exception ex) { MsgError(ex.Message); }
        }

        // ─── RETIRAR ─────────────────────────────────────────────────────────
        private void BtnRetirar_Click(object? sender, EventArgs e)
        {
            if (!VerificarCuentaActiva()) return;
            double monto = (double)nudRetMonto.Value;

            try
            {
                bool ok;
                if (rbRetInt.Checked)
                {
                    // Sobrecarga Retirar(int)
                    ok = _cuentaActiva!.Retirar((int)monto);
                    SetStatus($"✅ Retiro (int) de ${(int)monto:N0} realizado. Saldo: ${_cuentaActiva.Saldo:N2}");
                    MsgOk($"Retiro exitoso  [Retirar(int)]\n\nMonto retirado: ${(int)monto:N0}\nSaldo restante: ${_cuentaActiva.Saldo:N2}");
                }
                else
                {
                    // Sobrecarga Retirar(double)
                    ok = _cuentaActiva!.Retirar(monto);
                    SetStatus($"✅ Retiro (double) de ${monto:N2} realizado. Saldo: ${_cuentaActiva.Saldo:N2}");
                    MsgOk($"Retiro exitoso  [Retirar(double)]\n\nMonto retirado: ${monto:N2}\nSaldo restante: ${_cuentaActiva.Saldo:N2}");
                }

                PostOperacion();
            }
            catch (Exception ex) { MsgError(ex.Message); }
        }

        // ─── TRANSFERIR ──────────────────────────────────────────────────────
        private void BtnTransferir_Click(object? sender, EventArgs e)
        {
            if (!VerificarCuentaActiva()) return;

            var numDestino = txtTrfDestino.Text.Trim();
            if (string.IsNullOrEmpty(numDestino)) { MsgError("Ingresa el número de cuenta destino."); return; }

            var destino = _banco.BuscarPorNumero(numDestino);
            if (destino is null) { MsgError($"No existe la cuenta destino '{numDestino.ToUpper()}'."); return; }

            double monto = (double)nudTrfMonto.Value;

            try
            {
                // Método void Transferir(CuentaBancaria, double)
                _cuentaActiva!.Transferir(destino, monto);

                PostOperacion();
                RefrescarGridCuentas(_banco.ObtenerTodas());
                ActualizarSidebar();

                SetStatus($"✅ Transferencia de ${monto:N2} enviada a {destino.NumeroCuenta} ({destino.Titular}).");
                MsgOk($"Transferencia exitosa  [Transferir(CuentaBancaria, double)]\n\n" +
                      $"Origen:  {_cuentaActiva.NumeroCuenta} — {_cuentaActiva.Titular}\n" +
                      $"Destino: {destino.NumeroCuenta} — {destino.Titular}\n" +
                      $"Monto:   ${monto:N2}\n\n" +
                      $"Tu nuevo saldo: ${_cuentaActiva.Saldo:N2}");
            }
            catch (Exception ex) { MsgError(ex.Message); }
        }

        // ════════════════════════════════════════════════════════════════════
        //  TAB HISTORIAL
        // ════════════════════════════════════════════════════════════════════

        private void BtnHistCargar_Click(object? sender, EventArgs e)
        {
            var num = txtHistCuenta.Text.Trim();
            if (string.IsNullOrEmpty(num)) { RefrescarHistorialGlobal(); return; }

            var c = _banco.BuscarPorNumero(num);
            if (c is null) { MsgError($"Cuenta '{num.ToUpper()}' no encontrada."); return; }

            RefrescarHistorial(c.Historial.ToList(), c.NumeroCuenta);
            lblHistInfo.Text = $"Historial de {c.NumeroCuenta} — {c.Titular}  ({c.Historial.Count} movimientos)";
            SetStatus($"Historial de {c.NumeroCuenta} cargado.");
        }

        // ════════════════════════════════════════════════════════════════════
        //  GRID HELPERS
        // ════════════════════════════════════════════════════════════════════

        private void RefrescarGridCuentas(List<CuentaBancaria> cuentas)
        {
            dgvCuentas.Columns.Clear();
            var cols = new (string n, string h, int w)[]
            {
                ("CColNum",    "N° Cuenta", 80),
                ("CColTitular","Titular",   200),
                ("CColSaldo",  "Saldo",     100),
                ("CColMovs",   "Movimientos",70),
                ("CColAbierta","Apertura",  110),
            };
            foreach (var (n, h, w) in cols)
                dgvCuentas.Columns.Add(new DataGridViewTextBoxColumn { Name = n, HeaderText = h, FillWeight = w, SortMode = DataGridViewColumnSortMode.Automatic });

            foreach (var c in cuentas)
            {
                var ri = dgvCuentas.Rows.Add(
                    c.NumeroCuenta,
                    c.Titular,
                    $"${c.Saldo:N2}",
                    c.Historial.Count,
                    c.Historial.FirstOrDefault()?.Fecha.ToString("dd/MM/yyyy HH:mm") ?? "—"
                );
                // Color saldo según monto
                var cell = dgvCuentas.Rows[ri].Cells["CColSaldo"];
                cell.Style.ForeColor = c.Saldo >= 1000
                    ? Color.FromArgb(18, 110, 60)
                    : c.Saldo > 0
                        ? Color.FromArgb(160, 100, 10)
                        : Color.FromArgb(180, 30, 30);
                cell.Style.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            }
        }

        private void RefrescarMiniHistorial(CuentaBancaria c)
        {
            // Find the mini grid inside pnlResultado in tabOperaciones
            var dgvMini = tabOperaciones.Controls.Find("dgvMiniHistorial", true).FirstOrDefault() as DataGridView;
            if (dgvMini is null) return;
            RefrescarHistorial(c.Historial.ToList(), c.NumeroCuenta, dgvMini);
        }

        private void RefrescarHistorialGlobal()
        {
            // Recopilar todos los movimientos
            var todos = _banco.ObtenerTodas()
                .SelectMany(c => c.Historial.Select(m => (Cuenta: c, Mov: m)))
                .OrderByDescending(x => x.Mov.Fecha)
                .ToList();

            dgvHistorial.Columns.Clear();
            var cols = new (string n, string h, int w)[]
            {
                ("HColFecha",   "Fecha/Hora",     100),
                ("HColCuenta",  "Cuenta",          70),
                ("HColTitular", "Titular",         140),
                ("HColTipo",    "Tipo",            130),
                ("HColMonto",   "Monto",            90),
                ("HColSaldo",   "Saldo Resultante", 100),
                ("HColDesc",    "Descripción",      200),
            };
            foreach (var (n, h, w) in cols)
                dgvHistorial.Columns.Add(new DataGridViewTextBoxColumn { Name = n, HeaderText = h, FillWeight = w });

            foreach (var (cuenta, m) in todos)
            {
                var ri = dgvHistorial.Rows.Add(
                    m.Fecha.ToString("dd/MM/yy HH:mm"),
                    cuenta.NumeroCuenta,
                    cuenta.Titular,
                    $"{m.IconoTipo} {m.TipoTexto}",
                    $"${m.Monto:N2}",
                    $"${m.SaldoResultante:N2}",
                    m.Descripcion
                );
                ColorearFilaHistorial(dgvHistorial.Rows[ri], m.Tipo);
            }
            lblHistInfo.Text = $"Todos los movimientos — {todos.Count} registros";
        }

        private void RefrescarHistorial(List<Movimiento> movimientos, string numCuenta, DataGridView? target = null)
        {
            var dgv = target ?? dgvHistorial;
            dgv.Columns.Clear();
            var cols = new (string n, string h, int w)[]
            {
                ("HColFecha","Fecha/Hora",    100),
                ("HColTipo", "Tipo",          130),
                ("HColMonto","Monto",          90),
                ("HColSaldo","Saldo Result.", 100),
                ("HColDesc", "Descripción",   220),
            };
            foreach (var (n, h, w) in cols)
                dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = n, HeaderText = h, FillWeight = w });

            foreach (var m in movimientos.OrderByDescending(x => x.Fecha))
            {
                var ri = dgv.Rows.Add(
                    m.Fecha.ToString("dd/MM/yy HH:mm"),
                    $"{m.IconoTipo} {m.TipoTexto}",
                    $"${m.Monto:N2}",
                    $"${m.SaldoResultante:N2}",
                    m.Descripcion
                );
                ColorearFilaHistorial(dgv.Rows[ri], m.Tipo);
            }
        }

        private static void ColorearFilaHistorial(DataGridViewRow row, TipoMovimiento tipo)
        {
            Color fc = tipo switch
            {
                TipoMovimiento.Deposito or TipoMovimiento.TransferenciaRecibida
                    => Color.FromArgb(14, 100, 50),
                TipoMovimiento.Retiro or TipoMovimiento.TransferenciaEnviada
                    => Color.FromArgb(165, 30, 30),
                _ => Color.FromArgb(30, 50, 130),
            };
            if (row.Cells.Count > 1)
            {
                row.Cells[1].Style.ForeColor = fc;
                row.Cells[1].Style.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            }
        }

        // ════════════════════════════════════════════════════════════════════
        //  SIDEBAR
        // ════════════════════════════════════════════════════════════════════
        private void ActualizarSidebar()
        {
            lblCuentasVal.Text   = _banco.TotalCuentas.ToString();
            lblSaldoTotalVal.Text = $"${_banco.SaldoTotal:N2}";
        }

        private void ActualizarSidebarCuentaActiva()
        {
            if (_cuentaActiva is null) return;
            lblCuentaActivaNum.Text     = _cuentaActiva.NumeroCuenta;
            lblCuentaActivaTitular.Text = _cuentaActiva.Titular;
            lblCuentaActivaSaldo.Text   = $"${_cuentaActiva.Saldo:N2}";
            lblInfoSaldo.Text           = $"Saldo: ${_cuentaActiva.Saldo:N2}";
        }

        private void PostOperacion()
        {
            ActualizarSidebar();
            ActualizarSidebarCuentaActiva();
            RefrescarGridCuentas(_banco.ObtenerTodas());
            RefrescarHistorialGlobal();
            if (_cuentaActiva != null) RefrescarMiniHistorial(_cuentaActiva);
        }

        // ════════════════════════════════════════════════════════════════════
        //  UTILIDADES
        // ════════════════════════════════════════════════════════════════════
        private bool VerificarCuentaActiva()
        {
            if (_cuentaActiva is null)
            {
                MsgError("Primero carga una cuenta en el campo 'Número de cuenta a operar'.");
                txtOpCuenta.Focus();
                return false;
            }
            return true;
        }

        private static void ResaltarFilaCuenta(string num, DataGridView dgv)
        {
            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.Cells["CColNum"].Value?.ToString() == num)
                { dgv.ClearSelection(); row.Selected = true; dgv.FirstDisplayedScrollingRowIndex = row.Index; break; }
            }
        }

        private void SetStatus(string msg) => lblStatus.Text = msg;
        private static void MsgError(string msg) =>
            MessageBox.Show(msg, "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        private static void MsgOk(string msg) =>
            MessageBox.Show(msg, "Operación exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);

        // ═══ DATOS DE DEMOSTRACIÓN ═══════════════════════════════════════════
        private void CargarDemostracion()
        {
            var c1 = _banco.AbrirCuenta("María González López",   50_000.00);
            var c2 = _banco.AbrirCuenta("Carlos Ramírez Pérez",   12_500.50);
            var c3 = _banco.AbrirCuenta("Sofía Torres Hernández",  8_750.75);
            var c4 = _banco.AbrirCuenta("Luis Mendoza García",    100_000.00);
            var c5 = _banco.AbrirCuenta("Ana Castillo Vega",        500.00);

            // Algunas operaciones previas para poblar el historial
            c1.Depositar(5_000);          // Depositar(int)
            c1.Depositar(1_234.56);       // Depositar(double)
            c1.Retirar(2_000);            // Retirar(int)
            c2.Depositar(3_500.99);       // Depositar(double)
            c2.Retirar(1_500.25);         // Retirar(double)
            c4.Transferir(c3, 10_000.00); // Transferir
            c4.Transferir(c5, 500.00);
            c5.Depositar(2_500);
        }
    }
}
