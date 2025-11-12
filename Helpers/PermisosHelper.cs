namespace MiniBanco.Helpers
{
    public static class PermisosHelper
    {
        // IDs de Roles (deben coincidir con tu base de datos)
        public const int ROL_ADMIN = 1;
        public const int ROL_ATENCION_CLIENTE = 2;
        public const int ROL_CAJERO = 3;

        // Verificar si el empleado tiene permiso para gestionar clientes
        public static bool PuedeGestionarClientes(int idRol)
        {
            return idRol == ROL_ADMIN || idRol == ROL_ATENCION_CLIENTE;
        }

        // Verificar si el empleado puede gestionar cuentas
        public static bool PuedeGestionarCuentas(int idRol)
        {
            return idRol == ROL_ADMIN || idRol == ROL_ATENCION_CLIENTE;
        }

        // Verificar si el empleado puede realizar transacciones
        public static bool PuedeRealizarTransacciones(int idRol)
        {
            return idRol == ROL_ADMIN || idRol == ROL_CAJERO;
        }

        // Verificar si el empleado puede ver historial de transacciones
        public static bool PuedeVerHistorial(int idRol)
        {
            return idRol == ROL_ADMIN || idRol == ROL_ATENCION_CLIENTE || idRol == ROL_CAJERO;
        }

        // Verificar si el empleado puede gestionar empleados (solo Admin)
        public static bool PuedeGestionarEmpleados(int idRol)
        {
            return idRol == ROL_ADMIN;
        }

        // Obtener nombre del rol
        public static string ObtenerNombreRol(int idRol)
        {
            return idRol switch
            {
                ROL_ADMIN => "Administrador",
                ROL_ATENCION_CLIENTE => "Atención al Cliente",
                ROL_CAJERO => "Cajero",
                _ => "Sin Rol"
            };
        }
    }
}