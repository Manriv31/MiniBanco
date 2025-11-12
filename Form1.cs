using MiniBanco.Data;

namespace MiniBanco
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // Probar conexión con la base de datos
            ProbarConexion();
        }

        private void ProbarConexion()
        {
            try
            {
                using (var context = new BancoContext(new Microsoft.EntityFrameworkCore.DbContextOptions<BancoContext>()))
                {
                    // Intenta conectarse y obtener los roles
                    var roles = context.Roles.ToList();
                    MessageBox.Show($"Conexión exitosa! Se encontraron {roles.Count} roles en la base de datos.",
                                    "Éxito",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al conectar con la base de datos:\n{ex.Message}",
                                "Error de Conexión",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }
    }
}