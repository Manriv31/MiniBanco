using System;
using System.Linq;
using System.Windows.Forms;
using MiniBanco.Data;
using MiniBanco.Models;
using Microsoft.EntityFrameworkCore;

namespace MiniBanco.Forms
{
    public partial class TransaccionesForm : Form
    {
        private int? _cuentaIdSeleccionada = null;
        private decimal _saldoActual = 0;

        public TransaccionesForm()
        {
            InitializeComponent();
            ConfigurarFormulario();
        }

        // CONFIGURAR EL FORMULARIO
        private void ConfigurarFormulario()
        {
            CargarTiposTransaccion();
            CargarCuentasActivas();
        }

        // CARGAR TIPOS DE TRANSACCIÓN
        private void CargarTiposTransaccion()
        {
            cboTipoTransaccion.Items.Clear();
            cboTipoTransaccion.Items.Add("Depósito");
            cboTipoTransaccion.Items.Add("Retiro");
            cboTipoTransaccion.SelectedIndex = 0;
        }

        // CARGAR CUENTAS ACTIVAS
        private void CargarCuentasActivas()
        {
            try
            {
                using (var context = new BancoContext(new DbContextOptions<BancoContext>()))
                {
                    var cuentasActivas = context.Cuentas
                        .Include(c => c.Cliente)
                        .Where(c => c.Estado == true)
                        .Select(c => new
                        {
                            c.IdCuenta,
                            Descripcion = c.NumeroCuenta + " - " +
                                         (c.Cliente != null ? c.Cliente.Primer_Nombre + " " + c.Cliente.Apellidos : "Sin cliente") +
                                         " - Saldo: $" + c.Saldo.ToString("N2")
                        })
                        .ToList();

                    cboCuenta.DataSource = cuentasActivas;
                    cboCuenta.DisplayMember = "Descripcion";
                    cboCuenta.ValueMember = "IdCuenta";
                    cboCuenta.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar cuentas:\n{ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // ACTUALIZAR SALDO MOSTRADO
        private void ActualizarSaldoMostrado()
        {
            if (_cuentaIdSeleccionada.HasValue)
            {
                try
                {
                    using (var context = new BancoContext(new DbContextOptions<BancoContext>()))
                    {
                        var cuenta = context.Cuentas.Find(_cuentaIdSeleccionada.Value);
                        if (cuenta != null)
                        {
                            _saldoActual = cuenta.Saldo;
                            lblSaldoActual.Text = $"Saldo Actual: ${_saldoActual:N2}";
                            lblSaldoActual.ForeColor = _saldoActual >= 0 ? System.Drawing.Color.Green : System.Drawing.Color.Red;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al obtener saldo:\n{ex.Message}",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            else
            {
                lblSaldoActual.Text = "Saldo Actual: $0.00";
                lblSaldoActual.ForeColor = System.Drawing.Color.Gray;
            }
        }

        // VALIDAR CAMPOS
        private bool ValidarCampos()
        {
            if (cboCuenta.SelectedIndex == -1)
            {
                MessageBox.Show("Debe seleccionar una cuenta.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboCuenta.Focus();
                return false;
            }

            if (cboTipoTransaccion.SelectedIndex == -1)
            {
                MessageBox.Show("Debe seleccionar un tipo de transacción.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboTipoTransaccion.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtMonto.Text))
            {
                MessageBox.Show("El monto es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMonto.Focus();
                return false;
            }

            if (!decimal.TryParse(txtMonto.Text, out decimal monto))
            {
                MessageBox.Show("El monto debe ser un número válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMonto.Focus();
                return false;
            }

            if (monto <= 0)
            {
                MessageBox.Show("El monto debe ser mayor a cero.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMonto.Focus();
                return false;
            }

            // Validar saldo suficiente para retiros
            if (cboTipoTransaccion.SelectedItem?.ToString() == "Retiro")
            {
                if (monto > _saldoActual)
                {
                    MessageBox.Show($"Saldo insuficiente.\nSaldo actual: ${_saldoActual:N2}\nMonto solicitado: ${monto:N2}",
                        "Validación",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    txtMonto.Focus();
                    return false;
                }
            }

            return true;
        }

        // LIMPIAR CAMPOS
        private void LimpiarCampos()
        {
            txtMonto.Clear();
            txtDescripcion.Clear();
            cboTipoTransaccion.SelectedIndex = 0;
            txtMonto.Focus();
        }

        private void cboCuenta_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboCuenta.SelectedValue != null && cboCuenta.SelectedValue is int)
            {
                _cuentaIdSeleccionada = (int)cboCuenta.SelectedValue;
                ActualizarSaldoMostrado();
            }
            else
            {
                _cuentaIdSeleccionada = null;
                ActualizarSaldoMostrado();
            }
        }

        private void btnRealizarTransaccion_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;

            try
            {
                decimal monto = decimal.Parse(txtMonto.Text);
                string tipoTransaccion = cboTipoTransaccion.SelectedItem?.ToString() ?? string.Empty;

                using (var context = new BancoContext(new DbContextOptions<BancoContext>()))
                {
                    var cuenta = context.Cuentas.Find(_cuentaIdSeleccionada!.Value);
                    if (cuenta != null)
                    {
                        // Actualizar saldo según el tipo de transacción
                        if (tipoTransaccion == "Depósito")
                        {
                            cuenta.Saldo += monto;
                        }
                        else if (tipoTransaccion == "Retiro")
                        {
                            cuenta.Saldo -= monto;
                        }

                        // Registrar la transacción
                        var nuevaTransaccion = new Transaccion
                        {
                            IdCuenta = _cuentaIdSeleccionada.Value,
                            Tipo = tipoTransaccion,
                            Monto = monto,
                            Fecha = DateTime.Now,
                            Descripcion = string.IsNullOrWhiteSpace(txtDescripcion.Text)
                                ? $"{tipoTransaccion} realizado"
                                : txtDescripcion.Text
                        };

                        context.Transacciones.Add(nuevaTransaccion);

                        try
                        {
                            context.SaveChanges();

                            MessageBox.Show(
                                $"Transacción realizada exitosamente.\n\n" +
                                $"Tipo: {tipoTransaccion}\n" +
                                $"Monto: ${monto:N2}\n" +
                                $"Nuevo Saldo: ${cuenta.Saldo:N2}",
                                "Éxito",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

                            // Actualizar la información en pantalla
                            ActualizarSaldoMostrado();
                            CargarCuentasActivas();
                            LimpiarCampos();
                        }
                        catch (DbUpdateException dbEx)
                        {
                            // Mostrar la excepción interna con más detalle
                            string errorMessage = "Error al guardar en la base de datos:\n\n";
                            errorMessage += $"Mensaje: {dbEx.Message}\n\n";

                            if (dbEx.InnerException != null)
                            {
                                errorMessage += $"Detalle: {dbEx.InnerException.Message}\n\n";

                                if (dbEx.InnerException.InnerException != null)
                                {
                                    errorMessage += $"Detalle adicional: {dbEx.InnerException.InnerException.Message}";
                                }
                            }

                            MessageBox.Show(errorMessage,
                                "Error de Base de Datos",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al realizar la transacción:\n{ex.Message}\n\nStack Trace:\n{ex.StackTrace}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
