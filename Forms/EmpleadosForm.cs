using System;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using MiniBanco.Data;
using MiniBanco.Models;
using MiniBanco.Helpers;

namespace MiniBanco.Forms
{
    public partial class EmpleadosForm : Form
    {
        private bool _esNuevo = false;
        private int? _empleadoIdSeleccionado = null;

        public EmpleadosForm()
        {
            InitializeComponent();
            CargarEmpleados();
            CargarRoles();
            ConfigurarEstadoInicial();
        }

        // CONFIGURACIÓN INICIAL
        private void ConfigurarEstadoInicial()
        {
            HabilitarCampos(false);
            btnGuardar.Enabled = false;
            btnCancelar.Enabled = false;
            btnNuevo.Enabled = true;
            btnEditar.Enabled = false;
            btnEliminar.Enabled = false;
        }

        private void HabilitarCampos(bool habilitar)
        {
            txtNombres.Enabled = habilitar;
            txtApellidos.Enabled = habilitar;
            txtTelefono.Enabled = habilitar;
            txtEmail.Enabled = habilitar;
            txtUsuario.Enabled = habilitar;
            txtClave.Enabled = habilitar;
            cboRol.Enabled = habilitar;
            chkActivo.Enabled = habilitar;
        }

        // CARGAR DATOS
        private void CargarEmpleados()
        {
            try
            {
                using (var context = new BancoContext(new DbContextOptions<BancoContext>()))
                {
                    var empleados = context.Empleados
                        .Include(e => e.Rol)
                        .Select(e => new
                        {
                            e.IdEmpleado,
                            e.Nombres,
                            e.Apellidos,
                            NombreCompleto = e.Nombres + " " + e.Apellidos,
                            e.Telefono,
                            e.Email,
                            e.Usuario,
                            Rol = e.Rol.NombreRol,
                            Estado = e.IsActive ? "Activo" : "Inactivo",
                            e.IsActive
                        })
                        .OrderBy(e => e.Nombres)
                        .ToList();

                    dgvEmpleados.DataSource = empleados;

                    // Configurar columnas
                    if (dgvEmpleados.Columns.Count > 0)
                    {
                        dgvEmpleados.Columns["IdEmpleado"].Visible = false;
                        dgvEmpleados.Columns["IsActive"].Visible = false;
                        dgvEmpleados.Columns["NombreCompleto"].HeaderText = "Nombre Completo";
                        dgvEmpleados.Columns["Telefono"].HeaderText = "Teléfono";
                        dgvEmpleados.Columns["Usuario"].HeaderText = "Usuario";
                        dgvEmpleados.Columns["Rol"].HeaderText = "Rol";
                        dgvEmpleados.Columns["Estado"].HeaderText = "Estado";

                        dgvEmpleados.Columns["Nombres"].Visible = false;
                        dgvEmpleados.Columns["Apellidos"].Visible = false;
                    }

                    lblTotalEmpleados.Text = $"Total de empleados: {empleados.Count}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar empleados:\n{ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void CargarRoles()
        {
            try
            {
                using (var context = new BancoContext(new DbContextOptions<BancoContext>()))
                {
                    var roles = context.Roles
                        .Select(r => new { r.IdRol, r.NombreRol })
                        .OrderBy(r => r.NombreRol)
                        .ToList();

                    cboRol.DataSource = roles;
                    cboRol.DisplayMember = "NombreRol";
                    cboRol.ValueMember = "IdRol";
                    cboRol.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar roles:\n{ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // EVENTOS DE BOTONES
        private void btnNuevo_Click(object sender, EventArgs e)
        {
            _esNuevo = true;
            _empleadoIdSeleccionado = null;
            LimpiarCampos();
            HabilitarCampos(true);
            chkActivo.Checked = true;
            
            btnGuardar.Enabled = true;
            btnCancelar.Enabled = true;
            btnNuevo.Enabled = false;
            btnEditar.Enabled = false;
            btnEliminar.Enabled = false;
            
            txtNombres.Focus();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (_empleadoIdSeleccionado == null)
            {
                MessageBox.Show("Debe seleccionar un empleado para editar.",
                    "Validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            _esNuevo = false;
            HabilitarCampos(true);
            txtUsuario.Enabled = false; // No permitir cambiar el usuario
            
            btnGuardar.Enabled = true;
            btnCancelar.Enabled = true;
            btnNuevo.Enabled = false;
            btnEditar.Enabled = false;
            btnEliminar.Enabled = false;
            
            txtNombres.Focus();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;

            try
            {
                using (var context = new BancoContext(new DbContextOptions<BancoContext>()))
                {
                    if (_esNuevo)
                    {
                        // Verificar si el usuario ya existe
                        if (context.Empleados.Any(e => e.Usuario == txtUsuario.Text.Trim()))
                        {
                            MessageBox.Show("El nombre de usuario ya existe. Por favor elija otro.",
                                "Validación",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                            txtUsuario.Focus();
                            return;
                        }

                        var nuevoEmpleado = new Empleado
                        {
                            Nombres = txtNombres.Text.Trim(),
                            Apellidos = txtApellidos.Text.Trim(),
                            Telefono = txtTelefono.Text.Trim(),
                            Email = txtEmail.Text.Trim(),
                            Usuario = txtUsuario.Text.Trim(),
                            Clave = txtClave.Text, // En producción, esto debería estar hasheado
                            IdRol = (int)cboRol.SelectedValue!,
                            IsActive = chkActivo.Checked,
                            created_at = DateTime.Now
                        };

                        context.Empleados.Add(nuevoEmpleado);
                        context.SaveChanges();

                        MessageBox.Show("Empleado registrado correctamente.",
                            "Éxito",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                    else
                    {
                        var empleado = context.Empleados.Find(_empleadoIdSeleccionado);
                        if (empleado != null)
                        {
                            empleado.Nombres = txtNombres.Text.Trim();
                            empleado.Apellidos = txtApellidos.Text.Trim();
                            empleado.Telefono = txtTelefono.Text.Trim();
                            empleado.Email = txtEmail.Text.Trim();
                            
                            // Solo actualizar la clave si se ingresó una nueva
                            if (!string.IsNullOrWhiteSpace(txtClave.Text))
                            {
                                empleado.Clave = txtClave.Text;
                            }
                            
                            empleado.IdRol = (int)cboRol.SelectedValue!;
                            empleado.IsActive = chkActivo.Checked;
                            empleado.update_at = DateTime.Now;

                            context.SaveChanges();

                            MessageBox.Show("Empleado actualizado correctamente.",
                                "Éxito",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                        }
                    }

                    CargarEmpleados();
                    ConfigurarEstadoInicial();
                    LimpiarCampos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar el empleado:\n{ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            ConfigurarEstadoInicial();
            LimpiarCampos();
            _empleadoIdSeleccionado = null;
            _esNuevo = false;
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (_empleadoIdSeleccionado == null)
            {
                MessageBox.Show("Debe seleccionar un empleado para eliminar.",
                    "Validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            DialogResult resultado = MessageBox.Show(
                "¿Está seguro que desea eliminar este empleado?\n\n",
                "Confirmar Eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                try
                {
                    using (var context = new BancoContext(new DbContextOptions<BancoContext>()))
                    {
                        var empleado = context.Empleados.Find(_empleadoIdSeleccionado);
                        if (empleado != null)
                        {
                            context.Empleados.Remove(empleado);
                            context.SaveChanges();

                            MessageBox.Show("Empleado eliminado correctamente.",
                                "Éxito",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

                            CargarEmpleados();
                            ConfigurarEstadoInicial();
                            LimpiarCampos();
                            _empleadoIdSeleccionado = null;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al eliminar el empleado:\n{ex.Message}\n\n" +
                        "Es posible que el empleado tenga registros relacionados.",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // SELECCIÓN EN EL DATAGRIDVIEW
        private void dgvEmpleados_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvEmpleados.CurrentRow != null && dgvEmpleados.CurrentRow.Index >= 0)
            {
                _empleadoIdSeleccionado = Convert.ToInt32(dgvEmpleados.CurrentRow.Cells["IdEmpleado"].Value);
                CargarDatosEmpleado(_empleadoIdSeleccionado.Value);
                
                btnEditar.Enabled = true;
                btnEliminar.Enabled = true;
            }
        }

        private void CargarDatosEmpleado(int idEmpleado)
        {
            try
            {
                using (var context = new BancoContext(new DbContextOptions<BancoContext>()))
                {
                    var empleado = context.Empleados
                        .Include(e => e.Rol)
                        .FirstOrDefault(e => e.IdEmpleado == idEmpleado);

                    if (empleado != null)
                    {
                        txtNombres.Text = empleado.Nombres;
                        txtApellidos.Text = empleado.Apellidos;
                        txtTelefono.Text = empleado.Telefono;
                        txtEmail.Text = empleado.Email;
                        txtUsuario.Text = empleado.Usuario;
                        txtClave.Text = ""; // Por seguridad no mostramos la clave
                        cboRol.SelectedValue = empleado.IdRol;
                        chkActivo.Checked = empleado.IsActive;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar datos del empleado:\n{ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // VALIDACIONES
        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtNombres.Text))
            {
                MessageBox.Show("El nombre es obligatorio.",
                    "Validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtNombres.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtApellidos.Text))
            {
                MessageBox.Show("Los apellidos son obligatorios.",
                    "Validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtApellidos.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtUsuario.Text))
            {
                MessageBox.Show("El usuario es obligatorio.",
                    "Validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtUsuario.Focus();
                return false;
            }

            if (_esNuevo && string.IsNullOrWhiteSpace(txtClave.Text))
            {
                MessageBox.Show("La contraseña es obligatoria para nuevos empleados.",
                    "Validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtClave.Focus();
                return false;
            }

            if (cboRol.SelectedIndex == -1)
            {
                MessageBox.Show("Debe seleccionar un rol.",
                    "Validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                cboRol.Focus();
                return false;
            }

            return true;
        }

        private void LimpiarCampos()
        {
            txtNombres.Clear();
            txtApellidos.Clear();
            txtTelefono.Clear();
            txtEmail.Clear();
            txtUsuario.Clear();
            txtClave.Clear();
            cboRol.SelectedIndex = -1;
            chkActivo.Checked = true;
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            try
            {
                using (var context = new BancoContext(new DbContextOptions<BancoContext>()))
                {
                    string busqueda = txtBuscar.Text.Trim().ToLower();

                    var empleados = context.Empleados
                        .Include(e => e.Rol)
                        .Where(e => e.Nombres.ToLower().Contains(busqueda) ||
                                   e.Apellidos.ToLower().Contains(busqueda) ||
                                   e.Usuario.ToLower().Contains(busqueda) ||
                                   e.Email.ToLower().Contains(busqueda))
                        .Select(e => new
                        {
                            e.IdEmpleado,
                            e.Nombres,
                            e.Apellidos,
                            NombreCompleto = e.Nombres + " " + e.Apellidos,
                            e.Telefono,
                            e.Email,
                            e.Usuario,
                            Rol = e.Rol.NombreRol,
                            Estado = e.IsActive ? "Activo" : "Inactivo",
                            e.IsActive
                        })
                        .OrderBy(e => e.Nombres)
                        .ToList();

                    dgvEmpleados.DataSource = empleados;
                    lblTotalEmpleados.Text = $"Total de empleados: {empleados.Count}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al buscar:\n{ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
