namespace MiniBanco.Models
{
    public class Empleado
    {
        public int IdEmpleado { get; set; }
        public string Nombres { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Usuario { get; set; } = string.Empty;
        public string Clave { get; set; } = string.Empty;
        public int IdRol { get; set; }
        public bool IsActive { get; set; }
        public DateTime? created_at { get; set; }
        public DateTime? update_at { get; set; }

        // Relación: Un empleado tiene un Rol
        public Rol Rol { get; set; }
    }
}