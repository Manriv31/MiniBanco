namespace MiniBanco.Models
{
    public class Cliente
    {
        public int IdCliente { get; set; }
        public string Primer_Nombre { get; set; } = string.Empty;
        public string Segundo_Nombre { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
        public int Dui { get; set; }
        public string Telefono { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;

        // Relación: Un cliente puede tener muchas cuentas
        public List<Cuenta> Cuentas { get; set; } = new List<Cuenta>();
    }
}
