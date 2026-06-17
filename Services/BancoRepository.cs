using SistemaBancario.Models;

namespace SistemaBancario.Services
{
    /// <summary>Repositorio en memoria que gestiona todas las cuentas.</summary>
    public class BancoRepository
    {
        private readonly List<CuentaBancaria> _cuentas = new();
        private int _contadorCuenta = 1000;

        // ── Generar número de cuenta único ───────────────────────────────────
        public string GenerarNumeroCuenta()
        {
            _contadorCuenta++;
            return $"MX{_contadorCuenta:D6}";
        }

        // ── Alta ─────────────────────────────────────────────────────────────
        public CuentaBancaria AbrirCuenta(string titular, double saldoInicial)
        {
            var cuenta = new CuentaBancaria(GenerarNumeroCuenta(), titular, saldoInicial);
            _cuentas.Add(cuenta);
            return cuenta;
        }

        // ── Buscar ───────────────────────────────────────────────────────────
        public CuentaBancaria? BuscarPorNumero(string numero) =>
            _cuentas.FirstOrDefault(c => c.NumeroCuenta == numero.Trim().ToUpper());

        public List<CuentaBancaria> BuscarPorTitular(string nombre) =>
            _cuentas.Where(c => c.Titular.Contains(nombre, StringComparison.OrdinalIgnoreCase)).ToList();

        public List<CuentaBancaria> ObtenerTodas() => new(_cuentas);

        public bool ExisteCuenta(string numero) => BuscarPorNumero(numero) != null;

        public int TotalCuentas => _cuentas.Count;
        public double SaldoTotal => _cuentas.Sum(c => c.Saldo);
    }
}
