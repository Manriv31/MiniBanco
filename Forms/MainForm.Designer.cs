namespace MiniBanco.Forms
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuPrincipal = new MenuStrip();
            clientesToolStripMenuItem = new ToolStripMenuItem();
            gestionDeClientesToolStripMenuItem = new ToolStripMenuItem();
            cuentasToolStripMenuItem = new ToolStripMenuItem();
            gestionarCuentasToolStripMenuItem = new ToolStripMenuItem();
            transaccionesToolStripMenuItem = new ToolStripMenuItem();
            realizarTransaccionesToolStripMenuItem = new ToolStripMenuItem();
            historialDeTransaccionesToolStripMenuItem = new ToolStripMenuItem();
            sistemaToolStripMenuItem = new ToolStripMenuItem();
            cerrarSesionToolStripMenuItem = new ToolStripMenuItem();
            salirToolStripMenuItem = new ToolStripMenuItem();
            empleadosToolStripMenuItem = new ToolStripMenuItem();
            gestionarEmpleadosToolStripMenuItem = new ToolStripMenuItem();
            menuPrincipal.SuspendLayout();
            SuspendLayout();
            // 
            // menuPrincipal
            // 
            menuPrincipal.ImageScalingSize = new Size(20, 20);
            menuPrincipal.Items.AddRange(new ToolStripItem[] { clientesToolStripMenuItem, cuentasToolStripMenuItem, transaccionesToolStripMenuItem, empleadosToolStripMenuItem, sistemaToolStripMenuItem });
            menuPrincipal.Location = new Point(0, 0);
            menuPrincipal.Name = "menuPrincipal";
            menuPrincipal.Size = new Size(800, 28);
            menuPrincipal.TabIndex = 0;
            menuPrincipal.Text = "menuStrip1";
            // 
            // clientesToolStripMenuItem
            // 
            clientesToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { gestionDeClientesToolStripMenuItem });
            clientesToolStripMenuItem.Name = "clientesToolStripMenuItem";
            clientesToolStripMenuItem.Size = new Size(75, 24);
            clientesToolStripMenuItem.Text = "Clientes";
            // 
            // gestionDeClientesToolStripMenuItem
            // 
            gestionDeClientesToolStripMenuItem.Name = "gestionDeClientesToolStripMenuItem";
            gestionDeClientesToolStripMenuItem.Size = new Size(224, 26);
            gestionDeClientesToolStripMenuItem.Text = "Gestion de Clientes";
            // 
            // cuentasToolStripMenuItem
            // 
            cuentasToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { gestionarCuentasToolStripMenuItem });
            cuentasToolStripMenuItem.Name = "cuentasToolStripMenuItem";
            cuentasToolStripMenuItem.Size = new Size(75, 24);
            cuentasToolStripMenuItem.Text = "Cuentas";
            // 
            // gestionarCuentasToolStripMenuItem
            // 
            gestionarCuentasToolStripMenuItem.Name = "gestionarCuentasToolStripMenuItem";
            gestionarCuentasToolStripMenuItem.Size = new Size(224, 26);
            gestionarCuentasToolStripMenuItem.Text = "Gestionar Cuentas";
            // 
            // transaccionesToolStripMenuItem
            // 
            transaccionesToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { realizarTransaccionesToolStripMenuItem, historialDeTransaccionesToolStripMenuItem });
            transaccionesToolStripMenuItem.Name = "transaccionesToolStripMenuItem";
            transaccionesToolStripMenuItem.Size = new Size(114, 24);
            transaccionesToolStripMenuItem.Text = "Transacciones";
            // 
            // realizarTransaccionesToolStripMenuItem
            // 
            realizarTransaccionesToolStripMenuItem.Name = "realizarTransaccionesToolStripMenuItem";
            realizarTransaccionesToolStripMenuItem.Size = new Size(264, 26);
            realizarTransaccionesToolStripMenuItem.Text = "Realizar Transacciones";
            // 
            // historialDeTransaccionesToolStripMenuItem
            // 
            historialDeTransaccionesToolStripMenuItem.Name = "historialDeTransaccionesToolStripMenuItem";
            historialDeTransaccionesToolStripMenuItem.Size = new Size(264, 26);
            historialDeTransaccionesToolStripMenuItem.Text = "Historial de Transacciones";
            // 
            // sistemaToolStripMenuItem
            // 
            sistemaToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { cerrarSesionToolStripMenuItem, salirToolStripMenuItem });
            sistemaToolStripMenuItem.Name = "sistemaToolStripMenuItem";
            sistemaToolStripMenuItem.Size = new Size(75, 24);
            sistemaToolStripMenuItem.Text = "Sistema";
            // 
            // cerrarSesionToolStripMenuItem
            // 
            cerrarSesionToolStripMenuItem.Name = "cerrarSesionToolStripMenuItem";
            cerrarSesionToolStripMenuItem.Size = new Size(224, 26);
            cerrarSesionToolStripMenuItem.Text = "Cerrar Sesion";
            cerrarSesionToolStripMenuItem.Click += cerrarSesionToolStripMenuItem_Click;
            // 
            // salirToolStripMenuItem
            // 
            salirToolStripMenuItem.Name = "salirToolStripMenuItem";
            salirToolStripMenuItem.Size = new Size(224, 26);
            salirToolStripMenuItem.Text = "Salir";
            salirToolStripMenuItem.Click += salirToolStripMenuItem_Click;
            // 
            // empleadosToolStripMenuItem
            // 
            empleadosToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { gestionarEmpleadosToolStripMenuItem });
            empleadosToolStripMenuItem.Name = "empleadosToolStripMenuItem";
            empleadosToolStripMenuItem.Size = new Size(92, 24);
            empleadosToolStripMenuItem.Text = "Empleados";
            // 
            // gestionarEmpleadosToolStripMenuItem
            // 
            gestionarEmpleadosToolStripMenuItem.Name = "gestionarEmpleadosToolStripMenuItem";
            gestionarEmpleadosToolStripMenuItem.Size = new Size(224, 26);
            gestionarEmpleadosToolStripMenuItem.Text = "Gestionar Empleados";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(menuPrincipal);
            MainMenuStrip = menuPrincipal;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MiniBanco - Sistema de Gestión";
            WindowState = FormWindowState.Maximized;
            menuPrincipal.ResumeLayout(false);
            menuPrincipal.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuPrincipal;
        private ToolStripMenuItem clientesToolStripMenuItem;
        private ToolStripMenuItem gestionDeClientesToolStripMenuItem;
        private ToolStripMenuItem cuentasToolStripMenuItem;
        private ToolStripMenuItem gestionarCuentasToolStripMenuItem;
        private ToolStripMenuItem transaccionesToolStripMenuItem;
        private ToolStripMenuItem realizarTransaccionesToolStripMenuItem;
        private ToolStripMenuItem historialDeTransaccionesToolStripMenuItem;
        private ToolStripMenuItem sistemaToolStripMenuItem;
        private ToolStripMenuItem cerrarSesionToolStripMenuItem;
        private ToolStripMenuItem salirToolStripMenuItem;
        private ToolStripMenuItem empleadosToolStripMenuItem;
        private ToolStripMenuItem gestionarEmpleadosToolStripMenuItem;
    }
}