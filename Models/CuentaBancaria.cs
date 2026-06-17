namespace SistemaBancario.Models
{
    /// <summary>
    /// Clase CuentaBancaria con:
    ///  • Atributos encapsulados
    ///  • Constructor vacío y constructor con parámetros
    ///  • Métodos con y sin retorno
    ///  • Sobrecarga: Depositar(int) / Depositar(double)
    ///                Retirar(int)   / Retirar(double)
    ///  • Validaciones internas
    /// </summary>
    public class CuentaBancaria
    {
        // ── Atributos privados ───────────────────────────────────────────────
        private string _numeroCuenta = string.Empty;
        private string _titular      = string.Empty;
        private double _saldo;

        private readonly List<Movimiento> _historial = new();

        // ── Constructor vacío ────────────────────────────────────────────────
        public CuentaBancaria() { }

        // ── Constructor con parámetros ───────────────────────────────────────
        public CuentaBancaria(string numeroCuenta, string titular, double saldoInicial = 0)
        {
            NumeroCuenta = numeroCuenta;
            Titular      = titular;
            _saldo       = ValidarMonto(saldoInicial, "saldo inicial");

            RegistrarMovimiento(TipoMovimiento.AperturaCtaCuenta,
                _saldo, $"Apertura de cuenta con saldo ${_saldo:N2}");
        }

        // ── Propiedades ──────────────────────────────────────────────────────
        public string NumeroCuenta
        {
            get => _numeroCuenta;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("El número de cuenta no puede estar vacío.");
                _numeroCuenta = value.Trim().ToUpper();
            }
        }

        public string Titular
        {
            get => _titular;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("El titular no puede estar vacío.");
                _titular = value.Trim();
            }
        }

        public double Saldo => _saldo;   // Solo lectura pública

        // ── Historial (copia de solo lectura) ────────────────────────────────
        public IReadOnlyList<Movimiento> Historial => _historial.AsReadOnly();

        // ════════════════════════════════════════════════════════════════════
        //  DEPOSITAR — sobrecarga (int / double)
        // ════════════════════════════════════════════════════════════════════

        /// <summary>Deposita una cantidad entera. Retorna el nuevo saldo.</summary>
        public double Depositar(int cantidad)
        {
            double monto = ValidarMonto(cantidad, "depósito");
            _saldo += monto;
            RegistrarMovimiento(TipoMovimiento.Deposito, monto, $"Depósito de ${monto:N2}");
            return _saldo;
        }

        /// <summary>Deposita una cantidad decimal. Retorna el nuevo saldo.</summary>
        public double Depositar(double cantidad)
        {
            double monto = ValidarMonto(cantidad, "depósito");
            _saldo += monto;
            RegistrarMovimiento(TipoMovimiento.Deposito, monto, $"Depósito de ${monto:N2}");
            return _saldo;
        }

        // ════════════════════════════════════════════════════════════════════
        //  RETIRAR — sobrecarga (int / double)
        // ════════════════════════════════════════════════════════════════════

        /// <summary>Retira una cantidad entera. Retorna true si fue exitoso.</summary>
        public bool Retirar(int cantidad)
        {
            double monto = ValidarMonto(cantidad, "retiro");
            VerificarSaldo(monto);
            _saldo -= monto;
            RegistrarMovimiento(TipoMovimiento.Retiro, monto, $"Retiro de ${monto:N2}");
            return true;
        }

        /// <summary>Retira una cantidad decimal. Retorna true si fue exitoso.</summary>
        public bool Retirar(double cantidad)
        {
            double monto = ValidarMonto(cantidad, "retiro");
            VerificarSaldo(monto);
            _saldo -= monto;
            RegistrarMovimiento(TipoMovimiento.Retiro, monto, $"Retiro de ${monto:N2}");
            return true;
        }

        // ════════════════════════════════════════════════════════════════════
        //  CONSULTAR SALDO — método con retorno
        // ════════════════════════════════════════════════════════════════════

        /// <summary>Consulta y retorna el saldo actual.</summary>
        public double ConsultarSaldo() => _saldo;

        /// <summary>Retorna el resumen del estado de cuenta como texto.</summary>
        public string ObtenerResumen() =>
            $"Cuenta: {NumeroCuenta} | Titular: {Titular} | Saldo: ${_saldo:N2}";

        // ════════════════════════════════════════════════════════════════════
        //  TRANSFERIR — método sin retorno que modifica ambas cuentas
        // ════════════════════════════════════════════════════════════════════

        /// <summary>
        /// Transfiere monto a otra cuenta.
        /// Método sin retorno (void); las validaciones lanzan excepciones.
        /// </summary>
        public void Transferir(CuentaBancaria destino, double monto)
        {
            if (destino is null)
                throw new ArgumentNullException(nameof(destino), "La cuenta destino no puede ser nula.");
            if (destino.NumeroCuenta == NumeroCuenta)
                throw new InvalidOperationException("No puedes transferir a la misma cuenta.");

            double montoVal = ValidarMonto(monto, "transferencia");
            VerificarSaldo(montoVal);

            _saldo -= montoVal;
            RegistrarMovimiento(TipoMovimiento.TransferenciaEnviada, montoVal,
                $"Transferencia enviada a {destino.NumeroCuenta} ({destino.Titular}) por ${montoVal:N2}");

            destino._saldo += montoVal;
            destino.RegistrarMovimiento(TipoMovimiento.TransferenciaRecibida, montoVal,
                $"Transferencia recibida de {NumeroCuenta} ({Titular}) por ${montoVal:N2}");
        }

        // ════════════════════════════════════════════════════════════════════
        //  Helpers privados
        // ════════════════════════════════════════════════════════════════════

        private static double ValidarMonto(double monto, string operacion)
        {
            if (monto <= 0)
                throw new ArgumentException($"El monto de {operacion} debe ser mayor a cero.");
            return Math.Round(monto, 2);
        }

        private void VerificarSaldo(double monto)
        {
            if (_saldo < monto)
                throw new InvalidOperationException(
                    $"Saldo insuficiente. Saldo actual: ${_saldo:N2} | Monto solicitado: ${monto:N2}");
        }

        private void RegistrarMovimiento(TipoMovimiento tipo, double monto, string descripcion)
        {
            _historial.Add(new Movimiento(tipo, monto, _saldo, descripcion));
        }

        public override string ToString() => ObtenerResumen();
    }
}
