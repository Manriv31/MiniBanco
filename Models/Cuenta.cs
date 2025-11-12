namespace MiniBanco.Models
{
    public class Cuenta
    {
        public int IdCuenta { get; set; }
        public int IdCliente { get; set; }
        public string NumeroCuenta { get; set; } = string.Empty;
        public string TipoCuenta { get; set; } = string.Empty;
        public decimal Saldo { get; set; }
        public DateTime? FechaApertura { get; set; }
        public bool Estado { get; set; }

        // Relación: Una cuenta pertenece a un Cliente
        public Cliente? Cliente { get; set; }  

        // Relación: Una cuenta puede tener muchas transacciones
        public List<Transaccion>? Transacciones { get; set; }
    }
}