namespace SistemaBancario.Models
{
    public enum TipoMovimiento
    {
        Deposito,
        Retiro,
        TransferenciaEnviada,
        TransferenciaRecibida,
        AperturaCtaCuenta
    }

    /// <summary>Representa un movimiento individual en el historial de una cuenta.</summary>
    public class Movimiento
    {
        public DateTime Fecha       { get; }
        public TipoMovimiento Tipo  { get; }
        public double Monto         { get; }
        public double SaldoResultante { get; }
        public string Descripcion   { get; }

        public Movimiento(TipoMovimiento tipo, double monto, double saldoResultante, string descripcion)
        {
            Fecha             = DateTime.Now;
            Tipo              = tipo;
            Monto             = monto;
            SaldoResultante   = saldoResultante;
            Descripcion       = descripcion;
        }

        public string IconoTipo => Tipo switch
        {
            TipoMovimiento.Deposito              => "⬆",
            TipoMovimiento.Retiro                => "⬇",
            TipoMovimiento.TransferenciaEnviada  => "➡",
            TipoMovimiento.TransferenciaRecibida => "⬅",
            TipoMovimiento.AperturaCtaCuenta     => "★",
            _                                    => "•"
        };

        public string TipoTexto => Tipo switch
        {
            TipoMovimiento.Deposito              => "Depósito",
            TipoMovimiento.Retiro                => "Retiro",
            TipoMovimiento.TransferenciaEnviada  => "Transferencia enviada",
            TipoMovimiento.TransferenciaRecibida => "Transferencia recibida",
            TipoMovimiento.AperturaCtaCuenta     => "Apertura de cuenta",
            _                                    => "Otro"
        };
    }
}
