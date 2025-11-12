namespace MiniBanco.Models
{
    public class Rol
    {
        public int IdRol { get; set; }
        public string NombreRol { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;

        // Relación: Un rol puede tener muchos empleados
        public List<Empleado> Empleados { get; set; } = new List<Empleado>();
    }
}