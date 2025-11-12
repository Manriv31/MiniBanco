using System;
using System.Linq;
using System.Windows.Forms;
using MiniBanco.Data;
using MiniBanco.Models;
using Microsoft.EntityFrameworkCore;

namespace MiniBanco.Forms
{
    public partial class CuentasForm : Form
    {
        private int? _cuentaIdSeleccionada = null;
        private bool _modoEdicion = false;

        public CuentasForm()
        {
            InitializeComponent();
            ConfigurarFormulario();
        }

        // CONFIGURAR EL FORMULARIO
        private void ConfigurarFormulario()
        {
            // Cargar tipos de cuenta en el ComboBox
            CargarTiposCuenta();

            // Cargar clientes en el ComboBox
            CargarClientes();

            // Cargar cuentas al abrir el formulario
            CargarCuentas();

            // Deshabilitar campos al inicio
            HabilitarCampos(false);

            // Configurar botones iniciales
            btnGuardar.Enabled = false;
            btnCancelar.Enabled = false;
            btnEditar.Enabled = false;
            btnEliminar.Enabled = false;
        }

        // CARGAR TIPOS DE CUENTA EN EL COMBOBOX
        private void CargarTiposCuenta()
        {
            cboTipoCuenta.Items.Clear();
            cboTipoCuenta.Items.Add("Ahorro");
            cboTipoCuenta.Items.Add("Corriente");
            cboTipoCuenta.Items.Add("Plazo Fijo");
        }

        // CARGAR CLIENTES EN EL COMBOBOX
        private void CargarClientes()
        {
            try
            {
                using (var context = new BancoContext(new DbContextOptions<BancoContext>()))
                {
                    var clientes = context.Clientes
                        .Select(c => new
                        {
                            c.IdCliente,
                            NombreCompleto = c.Primer_Nombre + " " + c.Segundo_Nombre + " " + c.Apellidos
                        })
                        .ToList();

                    cboCliente.DataSource = clientes;
                    cboCliente.DisplayMember = "NombreCompleto";
                    cboCliente.ValueMember = "IdCliente";
                    cboCliente.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar clientes:\n{ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // CARGAR CUENTAS
        private void CargarCuentas()
        {
            try
            {
                using (var context = new BancoContext(new DbContextOptions<BancoContext>()))
                {
                    var cuentas = context.Cuentas
                        .Include(c => c.Cliente)
                        .Select(c => new
                        {
                            c.IdCuenta,
                            c.NumeroCuenta,
                            NombreCliente = c.Cliente != null ? c.Cliente.Primer_Nombre + " " + c.Cliente.Apellidos : "Sin cliente",
                            c.TipoCuenta,
                            c.Saldo,
                            c.FechaApertura,
                            Estado = c.Estado ? "Activa" : "Inactiva"
                        })
                        .ToList();

                    dgvCuentas.DataSource = cuentas;

                    // Configurar columnas
                    if (dgvCuentas.Columns.Count > 0)
                    {
                        ConfigurarColumna("IdCuenta", "ID");
                        ConfigurarColumna("NumeroCuenta", "Número de Cuenta");
                        ConfigurarColumna("NombreCliente", "Cliente");
                        ConfigurarColumna("TipoCuenta", "Tipo de Cuenta");
                        ConfigurarColumna("Saldo", "Saldo");
                        ConfigurarColumna("FechaApertura", "Fecha Apertura");
                        ConfigurarColumna("Estado", "Estado");

                        // Formatear columna de Saldo como moneda
                        if (dgvCuentas.Columns["Saldo"] != null)
                        {
                            dgvCuentas.Columns["Saldo"].DefaultCellStyle.Format = "C2";
                        }

                        // Formatear columna de Fecha
                        if (dgvCuentas.Columns["FechaApertura"] != null)
                        {
                            dgvCuentas.Columns["FechaApertura"].DefaultCellStyle.Format = "dd/MM/yyyy";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar cuentas:\n{ex.Message}\n\nStack Trace:\n{ex.StackTrace}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Método auxiliar para configurar columnas de forma segura
        private void ConfigurarColumna(string nombreColumna, string textoEncabezado)
        {
            if (dgvCuentas.Columns[nombreColumna] != null)
            {
                dgvCuentas.Columns[nombreColumna].HeaderText = textoEncabezado;
            }
        }

        // GENERAR NÚMERO DE CUENTA ÚNICO
        private string GenerarNumeroCuenta()
        {
            try
            {
                using (var context = new BancoContext(new DbContextOptions<BancoContext>()))
                {
                    // Formato: YYYYMMDD-####
                    string fechaParte = DateTime.Now.ToString("yyyyMMdd");
                    int contador = context.Cuentas.Count(c => c.NumeroCuenta.StartsWith(fechaParte)) + 1;
                    return $"{fechaParte}-{contador:D4}";
                }
            }
            catch
            {
                return DateTime.Now.ToString("yyyyMMddHHmmss");
            }
        }

        private void HabilitarCampos(bool habilitar)
        {
            cboCliente.Enabled = habilitar;
            cboTipoCuenta.Enabled = habilitar;
            txtSaldo.Enabled = habilitar;
            dtpFechaApertura.Enabled = habilitar;
            chkEstado.Enabled = habilitar;
        }

        private void LimpiarCampos()
        {
            txtNumeroCuenta.Clear();
            cboCliente.SelectedIndex = -1;
            cboTipoCuenta.SelectedIndex = -1;
            txtSaldo.Clear();
            dtpFechaApertura.Value = DateTime.Now;
            chkEstado.Checked = true;
            _cuentaIdSeleccionada = null;
            _modoEdicion = false;
        }

        private bool ValidarCampos()
        {
            // Validar Cliente
            if (cboCliente.SelectedIndex == -1)
            {
                MessageBox.Show("Debe seleccionar un cliente.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboCliente.Focus();
                return false;
            }

            // Validar Tipo de Cuenta
            if (cboTipoCuenta.SelectedIndex == -1)
            {
                MessageBox.Show("Debe seleccionar un tipo de cuenta.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboTipoCuenta.Focus();
                return false;
            }

            // Validar Saldo
            if (string.IsNullOrWhiteSpace(txtSaldo.Text))
            {
                MessageBox.Show("El saldo inicial es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSaldo.Focus();
                return false;
            }

            if (!decimal.TryParse(txtSaldo.Text, out decimal saldo))
            {
                MessageBox.Show("El saldo debe ser un número válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSaldo.Focus();
                return false;
            }

            if (saldo < 0)
            {
                MessageBox.Show("El saldo no puede ser negativo.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSaldo.Focus();
                return false;
            }

            return true;
        }

        // EVENTOS DE BOTONES
        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            HabilitarCampos(true);

            // Generar número de cuenta automáticamente
            txtNumeroCuenta.Text = GenerarNumeroCuenta();

            btnGuardar.Enabled = true;
            btnCancelar.Enabled = true;
            btnNuevo.Enabled = false;
            btnEditar.Enabled = false;
            btnEliminar.Enabled = false;
            cboCliente.Focus();
            _modoEdicion = false;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;

            try
            {
                using (var context = new BancoContext(new DbContextOptions<BancoContext>()))
                {
                    if (_modoEdicion && _cuentaIdSeleccionada.HasValue)
                    {
                        var cuenta = context.Cuentas.Find(_cuentaIdSeleccionada.Value);
                        if (cuenta != null && cboCliente.SelectedValue != null && cboTipoCuenta.SelectedItem != null)  // ✅ Validación de null
                        {
                            cuenta.IdCliente = (int)cboCliente.SelectedValue;
                            cuenta.TipoCuenta = cboTipoCuenta.SelectedItem.ToString() ?? string.Empty;  // ✅ Manejo de null
                            cuenta.Saldo = decimal.Parse(txtSaldo.Text);
                            cuenta.FechaApertura = dtpFechaApertura.Value;
                            cuenta.Estado = chkEstado.Checked;

                            context.SaveChanges();
                            MessageBox.Show("Cuenta actualizada exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    else
                    {
                        if (cboCliente.SelectedValue != null && cboTipoCuenta.SelectedItem != null)  // ✅ Validación de null
                        {
                            var nuevaCuenta = new Cuenta
                            {
                                NumeroCuenta = txtNumeroCuenta.Text,
                                IdCliente = (int)cboCliente.SelectedValue,
                                TipoCuenta = cboTipoCuenta.SelectedItem.ToString() ?? string.Empty,  // ✅ Manejo de null
                                Saldo = decimal.Parse(txtSaldo.Text),
                                FechaApertura = dtpFechaApertura.Value,
                                Estado = chkEstado.Checked
                            };

                            context.Cuentas.Add(nuevaCuenta);
                            context.SaveChanges();
                            MessageBox.Show("Cuenta registrada exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }

                    CargarCuentas();
                    LimpiarCampos();
                    HabilitarCampos(false);
                    btnGuardar.Enabled = false;
                    btnCancelar.Enabled = false;
                    btnNuevo.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar la cuenta:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (_cuentaIdSeleccionada.HasValue)
            {
                HabilitarCampos(true);
                txtNumeroCuenta.Enabled = false; // El número de cuenta no se puede editar
                btnGuardar.Enabled = true;
                btnCancelar.Enabled = true;
                btnNuevo.Enabled = false;
                btnEditar.Enabled = false;
                btnEliminar.Enabled = false;
                _modoEdicion = true;
                cboCliente.Focus();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (!_cuentaIdSeleccionada.HasValue) return;

            DialogResult resultado = MessageBox.Show(
                "¿Está seguro que desea eliminar esta cuenta?",
                "Confirmar Eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                try
                {
                    using (var context = new BancoContext(new DbContextOptions<BancoContext>()))
                    {
                        var cuenta = context.Cuentas.Find(_cuentaIdSeleccionada.Value);
                        if (cuenta != null)
                        {
                            context.Cuentas.Remove(cuenta);
                            context.SaveChanges();
                            MessageBox.Show("Cuenta eliminada exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            CargarCuentas();
                            LimpiarCampos();
                            btnEditar.Enabled = false;
                            btnEliminar.Enabled = false;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al eliminar la cuenta:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        // EVENTOS DE DATAGRIDVIEW
        private void dgvCuentas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                try
                {
                    using (var context = new BancoContext(new DbContextOptions<BancoContext>()))
                    {
                        DataGridViewRow row = dgvCuentas.Rows[e.RowIndex];

                        _cuentaIdSeleccionada = Convert.ToInt32(row.Cells["IdCuenta"].Value);

                        // Cargar la cuenta completa desde la base de datos
                        var cuenta = context.Cuentas.Find(_cuentaIdSeleccionada.Value);

                        if (cuenta != null)
                        {
                            txtNumeroCuenta.Text = cuenta.NumeroCuenta;
                            cboCliente.SelectedValue = cuenta.IdCliente;
                            cboTipoCuenta.SelectedItem = cuenta.TipoCuenta;
                            txtSaldo.Text = cuenta.Saldo.ToString("F2");
                            dtpFechaApertura.Value = cuenta.FechaApertura ?? DateTime.Now;
                            chkEstado.Checked = cuenta.Estado;

                            btnEditar.Enabled = true;
                            btnEliminar.Enabled = true;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al cargar la cuenta:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
