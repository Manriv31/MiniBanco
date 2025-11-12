using System;
using System.Linq;
using System.Windows.Forms;
using MiniBanco.Data;
using MiniBanco.Models;
using Microsoft.EntityFrameworkCore;

namespace MiniBanco.Forms
{
    public partial class ClientesForm : Form
    {
        private int? _clienteIdSeleccionado = null;
        private bool _modoEdicion = false;

        public ClientesForm()
        {
            InitializeComponent();
            ConfigurarFormulario();
        }

        // CONFIGURAR EL FORMULARIO
        private void ConfigurarFormulario()
        {
            // Cargar clientes al abrir el formulario
            CargarClientes();

            // Deshabilitar campos al inicio
            HabilitarCampos(false);

            // Configurar botones iniciales
            btnGuardar.Enabled = false;
            btnCancelar.Enabled = false;
            btnEditar.Enabled = false;
            btnEliminar.Enabled = false;
        }

        // CARGAR CLIENTES
        private void CargarClientes()
        {
            try
            {
                using (var context = new BancoContext(new DbContextOptions<BancoContext>()))
                {
                    var clientes = context.Clientes.ToList();

                    dgvClientes.DataSource = clientes;

                    // Configurar columnas de forma segura
                    if (dgvClientes.Columns.Count > 0)
                    {
                        // Configurar cada columna verificando que existe
                        ConfigurarColumna("IdCliente", "ID");
                        ConfigurarColumna("Primer_Nombre", "Primer Nombre");
                        ConfigurarColumna("Segundo_Nombre", "Segundo Nombre");
                        ConfigurarColumna("Apellidos", "Apellidos");
                        ConfigurarColumna("Dui", "DUI");
                        ConfigurarColumna("Telefono", "Teléfono");
                        ConfigurarColumna("Email", "Email");
                        ConfigurarColumna("Direccion", "Dirección");

                        // Ocultar la columna de relación Cuentas si existe
                        OcultarColumna("Cuentas");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar clientes:\n{ex.Message}\n\nStack Trace:\n{ex.StackTrace}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Método auxiliar para configurar columnas de forma segura
        private void ConfigurarColumna(string nombreColumna, string textoEncabezado)
        {
            if (dgvClientes.Columns[nombreColumna] != null)
            {
                dgvClientes.Columns[nombreColumna].HeaderText = textoEncabezado;
            }
        }

        // Método auxiliar para ocultar columnas de forma segura
        private void OcultarColumna(string nombreColumna)
        {
            if (dgvClientes.Columns[nombreColumna] != null)
            {
                dgvClientes.Columns[nombreColumna].Visible = false;
            }
        }

        private void HabilitarCampos(bool habilitar)
        {
            txtPrimerNombre.Enabled = habilitar;
            txtSegundoNombre.Enabled = habilitar;
            txtApellidos.Enabled = habilitar;
            txtDui.Enabled = habilitar;
            txtTelefono.Enabled = habilitar;
            txtEmail.Enabled = habilitar;
            txtDireccion.Enabled = habilitar;
        }

        private void LimpiarCampos()
        {
            txtPrimerNombre.Clear();
            txtSegundoNombre.Clear();
            txtApellidos.Clear();
            txtDui.Clear();
            txtTelefono.Clear();
            txtEmail.Clear();
            txtDireccion.Clear();
            _clienteIdSeleccionado = null;
            _modoEdicion = false;
        }

        private bool ValidarCampos()
        {
            // Validar Primer Nombre
            if (string.IsNullOrWhiteSpace(txtPrimerNombre.Text))
            {
                MessageBox.Show("El Primer Nombre es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrimerNombre.Focus();
                return false;
            }

            // Validar Apellidos
            if (string.IsNullOrWhiteSpace(txtApellidos.Text))
            {
                MessageBox.Show("Los Apellidos son obligatorios.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtApellidos.Focus();
                return false;
            }

            // Validar DUI - Obligatorio, solo números, longitud exacta de 9
            if (string.IsNullOrWhiteSpace(txtDui.Text))
            {
                MessageBox.Show("El DUI es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDui.Focus();
                return false;
            }

            if (txtDui.Text.Length != 9)
            {
                MessageBox.Show("El DUI debe tener exactamente 9 dígitos.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDui.Focus();
                return false;
            }

            if (!txtDui.Text.All(char.IsDigit))
            {
                MessageBox.Show("El DUI solo debe contener números.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDui.Focus();
                return false;
            }

            // Validar Teléfono - Opcional, pero si se ingresa debe ser válido
            if (!string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                if (txtTelefono.Text.Length > 10)
                {
                    MessageBox.Show("El Teléfono no debe tener más de 10 dígitos.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTelefono.Focus();
                    return false;
                }

                if (!txtTelefono.Text.All(char.IsDigit))
                {
                    MessageBox.Show("El Teléfono solo debe contener números.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTelefono.Focus();
                    return false;
                }
            }

            // Validar Email - Opcional, pero si se ingresa debe ser válido
            if (!string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                if (!EsEmailValido(txtEmail.Text))
                {
                    MessageBox.Show("El formato del Email no es válido.\nEjemplo: usuario@dominio.com", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtEmail.Focus();
                    return false;
                }
            }

            return true;
        }

        // Método auxiliar para validar formato de email
        private bool EsEmailValido(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }




        // EVENTOS DE BOTONES
        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            HabilitarCampos(true);
            btnGuardar.Enabled = true;
            btnCancelar.Enabled = true;
            btnNuevo.Enabled = false;
            btnEditar.Enabled = false;
            btnEliminar.Enabled = false;
            txtPrimerNombre.Focus();
            _modoEdicion = false;

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;

            try
            {
                using (var context = new BancoContext(new DbContextOptions<BancoContext>()))
                {
                    if (_modoEdicion && _clienteIdSeleccionado.HasValue)
                    {
                        // Editar cliente existente
                        var cliente = context.Clientes.Find(_clienteIdSeleccionado.Value);
                        if (cliente != null)
                        {
                            cliente.Primer_Nombre = txtPrimerNombre.Text;
                            cliente.Segundo_Nombre = txtSegundoNombre.Text;
                            cliente.Apellidos = txtApellidos.Text;
                            cliente.Dui = int.Parse(txtDui.Text);  // ✅ CORREGIDO - Agregué .Text
                            cliente.Telefono = txtTelefono.Text;
                            cliente.Email = txtEmail.Text;
                            cliente.Direccion = txtDireccion.Text;

                            context.SaveChanges();
                            MessageBox.Show("Cliente actualizado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    else
                    {
                        // Crear nuevo cliente
                        var nuevoCliente = new Cliente
                        {
                            Primer_Nombre = txtPrimerNombre.Text,
                            Segundo_Nombre = txtSegundoNombre.Text,
                            Apellidos = txtApellidos.Text,
                            Dui = int.Parse(txtDui.Text),
                            Telefono = txtTelefono.Text,
                            Email = txtEmail.Text,
                            Direccion = txtDireccion.Text
                        };

                        context.Clientes.Add(nuevoCliente);
                        context.SaveChanges();
                        MessageBox.Show("Cliente registrado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    CargarClientes();
                    LimpiarCampos();
                    HabilitarCampos(false);
                    btnGuardar.Enabled = false;
                    btnCancelar.Enabled = false;
                    btnNuevo.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar el cliente:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (_clienteIdSeleccionado.HasValue)
            {
                HabilitarCampos(true);
                btnGuardar.Enabled = true;
                btnCancelar.Enabled = true;
                btnNuevo.Enabled = false;
                btnEditar.Enabled = false;
                btnEliminar.Enabled = false;
                _modoEdicion = true;
                txtPrimerNombre.Focus();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (!_clienteIdSeleccionado.HasValue) return;

            DialogResult resultado = MessageBox.Show(
                "¿Está seguro que desea eliminar este cliente?",
                "Confirmar Eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                try
                {
                    using (var context = new BancoContext(new DbContextOptions<BancoContext>()))
                    {
                        var cliente = context.Clientes.Find(_clienteIdSeleccionado.Value);
                        if (cliente != null)
                        {
                            context.Clientes.Remove(cliente);
                            context.SaveChanges();
                            MessageBox.Show("Cliente eliminado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            CargarClientes();
                            LimpiarCampos();
                            btnEditar.Enabled = false;
                            btnEliminar.Enabled = false;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al eliminar el cliente:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            HabilitarCampos(false);
            btnGuardar.Enabled = false;
            btnCancelar.Enabled = false;
            btnNuevo.Enabled = true;
            btnEditar.Enabled = false;
            btnEliminar.Enabled = false;
        }

        private void dgvClientes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvClientes.Rows[e.RowIndex];

                _clienteIdSeleccionado = Convert.ToInt32(row.Cells["IdCliente"].Value);
                txtPrimerNombre.Text = row.Cells["Primer_Nombre"].Value?.ToString();
                txtSegundoNombre.Text = row.Cells["Segundo_Nombre"].Value?.ToString();
                txtApellidos.Text = row.Cells["Apellidos"].Value?.ToString();
                txtDui.Text = row.Cells["Dui"].Value?.ToString();
                txtTelefono.Text = row.Cells["Telefono"].Value?.ToString();
                txtEmail.Text = row.Cells["Email"].Value?.ToString();
                txtDireccion.Text = row.Cells["Direccion"].Value?.ToString();

                btnEditar.Enabled = true;
                btnEliminar.Enabled = true;
            }
        }
    }
}
