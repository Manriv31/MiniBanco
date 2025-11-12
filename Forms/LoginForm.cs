using System;
using System.Linq;
using System.Windows.Forms;
using MiniBanco.Data;
using Microsoft.EntityFrameworkCore;

namespace MiniBanco.Forms
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            // Validar que los campos no estén vacíos
            if (string.IsNullOrWhiteSpace(txtUsuario.Text))
            {
                MessageBox.Show("Por favor ingrese su usuario.",
                    "Campo Requerido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtUsuario.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Por favor ingrese su contraseña.",
                    "Campo Requerido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            // Intentar autenticar al usuario
            try
            {
                using (var context = new BancoContext(new DbContextOptions<BancoContext>()))
                {
                    var empleado = context.Empleados
                        .Include(e => e.Rol)
                        .FirstOrDefault(e => e.Usuario == txtUsuario.Text
                                          && e.Clave == txtPassword.Text
                                          && e.IsActive == true);

                    if (empleado != null)
                    {
                        // Limpiar los campos
                        txtUsuario.Clear();
                        txtPassword.Clear();

                        // Ocultar el formulario de login
                        this.Hide();

                        // Abrir el formulario principal
                        MainForm mainForm = new MainForm(empleado);
                        mainForm.ShowDialog();

                        // Cuando se cierre el MainForm, mostrar login nuevamente
                        this.Show();
                        txtUsuario.Focus();
                    }
                    else
                    {
                        MessageBox.Show("Usuario o contraseña incorrectos, o la cuenta está inactiva.",
                            "Error de Autenticación",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                        txtPassword.Clear();
                        txtUsuario.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al intentar iniciar sesión:\n{ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}