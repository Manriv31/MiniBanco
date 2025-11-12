using System;
using System.Windows.Forms;
using MiniBanco.Models;
using MiniBanco.Helpers;

namespace MiniBanco.Forms
{
    public partial class MainForm : Form
    {
        private Empleado _empleadoActual;
        public MainForm(Empleado empleado)
        {
            InitializeComponent();
            _empleadoActual = empleado;
            ConfigurarFormulario();
            ConfigurarPermisos();
            ConectarEventosMenu();
        }

        private void ConfigurarPermisos()
        {
            int idRol = _empleadoActual.IdRol;

            // Configurar visibilidad de menús según permisos
            clientesToolStripMenuItem.Visible = PermisosHelper.PuedeGestionarClientes(idRol);
            cuentasToolStripMenuItem.Visible = PermisosHelper.PuedeGestionarCuentas(idRol);
            transaccionesToolStripMenuItem.Visible = true; // Todos pueden ver el menú

            // Pero dentro de transacciones, controlar los sub-menús
            realizarTransaccionesToolStripMenuItem.Visible = PermisosHelper.PuedeRealizarTransacciones(idRol);
            historialDeTransaccionesToolStripMenuItem.Visible = PermisosHelper.PuedeVerHistorial(idRol);

            // Menú de empleados (solo Admin)
            empleadosToolStripMenuItem.Visible = PermisosHelper.PuedeGestionarEmpleados(idRol);
        }

        private void ConfigurarFormulario()
        {
            // Mostrar información del usuario en el título
            this.Text = $"MiniBanco - Sistema de Gestión - Usuario: {_empleadoActual.Nombres} {_empleadoActual.Apellidos} ({_empleadoActual.Rol.NombreRol})";
        }

        private void ConectarEventosMenu()
        {
            // Conectar el evento directamente usando el nombre del control del diseñador
            gestionDeClientesToolStripMenuItem.Click += GestionarClientes_Click!;
            gestionarCuentasToolStripMenuItem.Click += GestionarCuentas_Click!;
            realizarTransaccionesToolStripMenuItem.Click += RealizarTransacciones_Click!;
            historialDeTransaccionesToolStripMenuItem.Click += HistorialTransacciones_Click!;
            gestionarEmpleadosToolStripMenuItem.Click += GestionarEmpleados_Click!;
        }

        private void GestionarClientes_Click(object? sender, EventArgs e)
        {
            ClientesForm clientesForm = new ClientesForm();
            clientesForm.ShowDialog();
        }

        private void GestionarCuentas_Click(object? sender, EventArgs e)
        {
            CuentasForm cuentasForm = new CuentasForm();
            cuentasForm.ShowDialog();
        }

        private void RealizarTransacciones_Click(object? sender, EventArgs e)
        {
            TransaccionesForm transaccionesForm = new TransaccionesForm();
            transaccionesForm.ShowDialog();
        }

        private void HistorialTransacciones_Click(object? sender, EventArgs e)
        {
            HistorialForm historialForm = new HistorialForm();
            historialForm.ShowDialog();
        }

        private void GestionarEmpleados_Click(object? sender, EventArgs e)
        {
            EmpleadosForm empleadosForm = new EmpleadosForm();
            empleadosForm.ShowDialog();
        }

        private void cerrarSesionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult resultado = MessageBox.Show(
              "¿Está seguro que desea cerrar sesión?",
              "Confirmar Cierre de Sesión",
              MessageBoxButtons.YesNo,
              MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult resultado = MessageBox.Show(
               "¿Está seguro que desea salir de la aplicación?",
               "Confirmar Salida",
               MessageBoxButtons.YesNo,
               MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                Application.Exit();
            }

        }
    }
}
