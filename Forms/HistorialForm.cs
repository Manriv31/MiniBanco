using System;
using System.Linq;
using System.Windows.Forms;
using MiniBanco.Data;
using MiniBanco.Models;
using Microsoft.EntityFrameworkCore;

namespace MiniBanco.Forms
{
    public partial class HistorialForm : Form
    {
        public HistorialForm()
        {
            InitializeComponent();
            ConfigurarFormulario();
        }

        // CONFIGURAR EL FORMULARIO
        private void ConfigurarFormulario()
        {
            CargarCuentas();
            CargarTiposFiltro();
            ConfigurarFechas();
            CargarHistorialCompleto();
        }

        // CARGAR CUENTAS EN EL COMBOBOX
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
                            Descripcion = c.NumeroCuenta + " - " +
                                         (c.Cliente != null ? c.Cliente.Primer_Nombre + " " + c.Cliente.Apellidos : "Sin cliente")
                        })
                        .ToList();

                    // Agregar opción "Todas"
                    cuentas.Insert(0, new { IdCuenta = 0, Descripcion = "Todas las cuentas" });

                    cboCuenta.DataSource = cuentas;
                    cboCuenta.DisplayMember = "Descripcion";
                    cboCuenta.ValueMember = "IdCuenta";
                    cboCuenta.SelectedIndex = 0;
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

        // CARGAR TIPOS DE TRANSACCIÓN PARA FILTRO
        private void CargarTiposFiltro()
        {
            cboTipoFiltro.Items.Clear();
            cboTipoFiltro.Items.Add("Todos");
            cboTipoFiltro.Items.Add("Depósito");
            cboTipoFiltro.Items.Add("Retiro");
            cboTipoFiltro.SelectedIndex = 0;
        }

        // CONFIGURAR FECHAS POR DEFECTO
        private void ConfigurarFechas()
        {
            dtpHasta.Value = DateTime.Now;
            dtpDesde.Value = DateTime.Now.AddMonths(-1); // Último mes por defecto
        }

        // CARGAR HISTORIAL COMPLETO
        private void CargarHistorialCompleto()
        {
            try
            {
                using (var context = new BancoContext(new DbContextOptions<BancoContext>()))
                {
                    var transacciones = context.Transacciones
                        .Include(t => t.Cuenta)
                        .ThenInclude(c => c.Cliente)
                        .OrderByDescending(t => t.Fecha)
                        .Select(t => new
                        {
                            t.IdTransaccion,
                            NumeroCuenta = t.Cuenta.NumeroCuenta,
                            Cliente = t.Cuenta.Cliente != null ?
                                     t.Cuenta.Cliente.Primer_Nombre + " " + t.Cuenta.Cliente.Apellidos :
                                     "Sin cliente",
                            t.Tipo,
                            t.Monto,
                            t.Fecha,
                            t.Descripcion
                        })
                        .ToList();

                    dgvHistorial.DataSource = transacciones;
                    ConfigurarColumnas();
                    ActualizarResumen(transacciones.Select(t => new { t.Tipo, t.Monto }).ToList());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar historial:\n{ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // CONFIGURAR COLUMNAS DEL DATAGRIDVIEW
        private void ConfigurarColumnas()
        {
            if (dgvHistorial.Columns.Count > 0)
            {
                // Ocultar ID
                if (dgvHistorial.Columns["IdTransaccion"] != null)
                    dgvHistorial.Columns["IdTransaccion"].Visible = false;

                // Configurar encabezados
                if (dgvHistorial.Columns["NumeroCuenta"] != null)
                    dgvHistorial.Columns["NumeroCuenta"].HeaderText = "Número de Cuenta";

                if (dgvHistorial.Columns["Cliente"] != null)
                    dgvHistorial.Columns["Cliente"].HeaderText = "Cliente";

                if (dgvHistorial.Columns["Tipo"] != null)
                {
                    dgvHistorial.Columns["Tipo"].HeaderText = "Tipo";
                    dgvHistorial.Columns["Tipo"].Width = 100;
                }

                if (dgvHistorial.Columns["Monto"] != null)
                {
                    dgvHistorial.Columns["Monto"].HeaderText = "Monto";
                    dgvHistorial.Columns["Monto"].DefaultCellStyle.Format = "C2";
                    dgvHistorial.Columns["Monto"].Width = 120;
                }

                if (dgvHistorial.Columns["Fecha"] != null)
                {
                    dgvHistorial.Columns["Fecha"].HeaderText = "Fecha";
                    dgvHistorial.Columns["Fecha"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                    dgvHistorial.Columns["Fecha"].Width = 150;
                }

                if (dgvHistorial.Columns["Descripcion"] != null)
                {
                    dgvHistorial.Columns["Descripcion"].HeaderText = "Descripción";
                    dgvHistorial.Columns["Descripcion"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                }
            }
        }

        // ACTUALIZAR RESUMEN (TOTALES)
        private void ActualizarResumen(dynamic transacciones)
        {
            decimal totalDepositos = 0;
            decimal totalRetiros = 0;

            foreach (var t in transacciones)
            {
                if (t.Tipo == "Depósito")
                    totalDepositos += t.Monto;
                else if (t.Tipo == "Retiro")
                    totalRetiros += t.Monto;
            }

            decimal balance = totalDepositos - totalRetiros;

            lblTotalDepositos.Text = $"Total Depósitos: ${totalDepositos:N2}";
            lblTotalRetiros.Text = $"Total Retiros: ${totalRetiros:N2}";
            lblBalance.Text = $"Balance: ${balance:N2}";
            lblBalance.ForeColor = balance >= 0 ? System.Drawing.Color.Green : System.Drawing.Color.Red;

            lblTotal.Text = $"Total de transacciones: {((System.Collections.IList)transacciones).Count}";
        }

        private void cboCuenta_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                using (var context = new BancoContext(new DbContextOptions<BancoContext>()))
                {
                    var query = context.Transacciones
                        .Include(t => t.Cuenta)
                        .ThenInclude(c => c.Cliente)
                        .AsQueryable();

                    // Filtro por cuenta
                    if (cboCuenta.SelectedValue != null && (int)cboCuenta.SelectedValue > 0)
                    {
                        int cuentaId = (int)cboCuenta.SelectedValue;
                        query = query.Where(t => t.IdCuenta == cuentaId);
                    }

                    // Filtro por tipo
                    string tipoFiltro = cboTipoFiltro.SelectedItem?.ToString() ?? "Todos";
                    if (tipoFiltro != "Todos")
                    {
                        query = query.Where(t => t.Tipo == tipoFiltro);
                    }

                    // Filtro por fechas
                    DateTime fechaDesde = dtpDesde.Value.Date;
                    DateTime fechaHasta = dtpHasta.Value.Date.AddDays(1).AddSeconds(-1);
                    query = query.Where(t => t.Fecha >= fechaDesde && t.Fecha <= fechaHasta);

                    var transacciones = query
                        .OrderByDescending(t => t.Fecha)
                        .Select(t => new
                        {
                            t.IdTransaccion,
                            NumeroCuenta = t.Cuenta.NumeroCuenta,
                            Cliente = t.Cuenta.Cliente != null ?
                                     t.Cuenta.Cliente.Primer_Nombre + " " + t.Cuenta.Cliente.Apellidos :
                                     "Sin cliente",
                            t.Tipo,
                            t.Monto,
                            t.Fecha,
                            t.Descripcion
                        })
                        .ToList();

                    dgvHistorial.DataSource = transacciones;
                    ConfigurarColumnas();
                    ActualizarResumen(transacciones.Select(t => new { t.Tipo, t.Monto }).ToList());

                    if (transacciones.Count == 0)
                    {
                        MessageBox.Show("No se encontraron transacciones con los filtros aplicados.",
                            "Sin resultados",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al buscar transacciones:\n{ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnLimpiarFiltros_Click(object sender, EventArgs e)
        {
            cboCuenta.SelectedIndex = 0;
            cboTipoFiltro.SelectedIndex = 0;
            ConfigurarFechas();
            CargarHistorialCompleto();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
