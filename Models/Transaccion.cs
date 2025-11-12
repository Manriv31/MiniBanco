namespace MiniBanco.Models
{
    public class Transaccion
    {
        public int IdTransaccion { get; set; }
        public int IdCuenta { get; set; }
        public string Tipo { get; set; }
        public decimal Monto { get; set; }
        public DateTime? Fecha { get; set; }
        public string Descripcion { get; set; }

        // Relación: Una transacción pertenece a una Cuenta
        public Cuenta Cuenta { get; set; }
    }
}