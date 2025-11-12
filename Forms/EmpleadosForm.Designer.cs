namespace MiniBanco.Forms
{
    partial class EmpleadosForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            panelSuperior = new Panel();
            lblTitulo = new Label();
            panelIzquierdo = new Panel();
            groupBoxDatos = new GroupBox();
            chkActivo = new CheckBox();
            cboRol = new ComboBox();
            lblRol = new Label();
            txtClave = new TextBox();
            lblClave = new Label();
            txtUsuario = new TextBox();
            lblUsuario = new Label();
            txtEmail = new TextBox();
            lblEmail = new Label();
            txtTelefono = new TextBox();
            lblTelefono = new Label();
            txtApellidos = new TextBox();
            lblApellidos = new Label();
            txtNombres = new TextBox();
            lblNombres = new Label();
            panelBotones = new Panel();
            btnCerrar = new Button();
            btnEliminar = new Button();
            btnCancelar = new Button();
            btnGuardar = new Button();
            btnEditar = new Button();
            btnNuevo = new Button();
            panelDerecho = new Panel();
            dgvEmpleados = new DataGridView();
            panelBusqueda = new Panel();
            lblTotalEmpleados = new Label();
            txtBuscar = new TextBox();
            lblBuscar = new Label();
            label1 = new Label();
            panelSuperior.SuspendLayout();
            panelIzquierdo.SuspendLayout();
            groupBoxDatos.SuspendLayout();
            panelBotones.SuspendLayout();
            panelDerecho.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEmpleados).BeginInit();
            panelBusqueda.SuspendLayout();
            SuspendLayout();
            // 
            // panelSuperior
            // 
            panelSuperior.BackColor = Color.FromArgb(0, 122, 204);
            panelSuperior.Controls.Add(lblTitulo);
            panelSuperior.Dock = DockStyle.Top;
            panelSuperior.Location = new Point(0, 0);
            panelSuperior.Name = "panelSuperior";
            panelSuperior.Size = new Size(1200, 60);
            panelSuperior.TabIndex = 0;
            // 
            // lblTitulo
            // 
            lblTitulo.Dock = DockStyle.Fill;
            lblTitulo.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(0, 0);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(1200, 60);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "GESTIÓN DE EMPLEADOS";
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelIzquierdo
            // 
            panelIzquierdo.Controls.Add(groupBoxDatos);
            panelIzquierdo.Controls.Add(panelBotones);
            panelIzquierdo.Dock = DockStyle.Left;
            panelIzquierdo.Location = new Point(0, 60);
            panelIzquierdo.Name = "panelIzquierdo";
            panelIzquierdo.Padding = new Padding(10);
            panelIzquierdo.Size = new Size(400, 622);
            panelIzquierdo.TabIndex = 1;
            // 
            // groupBoxDatos
            // 
            groupBoxDatos.Controls.Add(label1);
            groupBoxDatos.Controls.Add(chkActivo);
            groupBoxDatos.Controls.Add(cboRol);
            groupBoxDatos.Controls.Add(lblRol);
            groupBoxDatos.Controls.Add(txtClave);
            groupBoxDatos.Controls.Add(lblClave);
            groupBoxDatos.Controls.Add(txtUsuario);
            groupBoxDatos.Controls.Add(lblUsuario);
            groupBoxDatos.Controls.Add(txtEmail);
            groupBoxDatos.Controls.Add(lblEmail);
            groupBoxDatos.Controls.Add(txtTelefono);
            groupBoxDatos.Controls.Add(lblTelefono);
            groupBoxDatos.Controls.Add(txtApellidos);
            groupBoxDatos.Controls.Add(lblApellidos);
            groupBoxDatos.Controls.Add(txtNombres);
            groupBoxDatos.Controls.Add(lblNombres);
            groupBoxDatos.Dock = DockStyle.Fill;
            groupBoxDatos.Font = new Font("Segoe UI", 10F);
            groupBoxDatos.Location = new Point(10, 10);
            groupBoxDatos.Name = "groupBoxDatos";
            groupBoxDatos.Size = new Size(380, 532);
            groupBoxDatos.TabIndex = 0;
            groupBoxDatos.TabStop = false;
            groupBoxDatos.Text = "Datos del Empleado";
            // 
            // chkActivo
            // 
            chkActivo.AutoSize = true;
            chkActivo.Location = new Point(20, 471);
            chkActivo.Name = "chkActivo";
            chkActivo.Size = new Size(79, 27);
            chkActivo.TabIndex = 14;
            chkActivo.Text = "Activo";
            chkActivo.UseVisualStyleBackColor = true;
            // 
            // cboRol
            // 
            cboRol.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRol.FormattingEnabled = true;
            cboRol.Location = new Point(20, 431);
            cboRol.Name = "cboRol";
            cboRol.Size = new Size(350, 31);
            cboRol.TabIndex = 13;
            // 
            // lblRol
            // 
            lblRol.AutoSize = true;
            lblRol.Location = new Point(20, 406);
            lblRol.Name = "lblRol";
            lblRol.Size = new Size(34, 23);
            lblRol.TabIndex = 12;
            lblRol.Text = "Rol";
            // 
            // txtClave
            // 
            txtClave.Location = new Point(20, 371);
            txtClave.Name = "txtClave";
            txtClave.PasswordChar = '●';
            txtClave.Size = new Size(350, 30);
            txtClave.TabIndex = 11;
            // 
            // lblClave
            // 
            lblClave.AutoSize = true;
            lblClave.Location = new Point(20, 346);
            lblClave.Name = "lblClave";
            lblClave.Size = new Size(51, 23);
            lblClave.TabIndex = 10;
            lblClave.Text = "Clave";
            // 
            // txtUsuario
            // 
            txtUsuario.Location = new Point(20, 311);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(350, 30);
            txtUsuario.TabIndex = 9;
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Location = new Point(20, 286);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(68, 23);
            lblUsuario.TabIndex = 8;
            lblUsuario.Text = "Usuario";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(20, 251);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(350, 30);
            txtEmail.TabIndex = 7;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(20, 226);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(51, 23);
            lblEmail.TabIndex = 6;
            lblEmail.Text = "Email";
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(20, 191);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(350, 30);
            txtTelefono.TabIndex = 5;
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Location = new Point(20, 166);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(74, 23);
            lblTelefono.TabIndex = 4;
            lblTelefono.Text = "Teléfono";
            // 
            // txtApellidos
            // 
            txtApellidos.Location = new Point(20, 131);
            txtApellidos.Name = "txtApellidos";
            txtApellidos.Size = new Size(350, 30);
            txtApellidos.TabIndex = 3;
            // 
            // lblApellidos
            // 
            lblApellidos.AutoSize = true;
            lblApellidos.Location = new Point(20, 106);
            lblApellidos.Name = "lblApellidos";
            lblApellidos.Size = new Size(79, 23);
            lblApellidos.TabIndex = 2;
            lblApellidos.Text = "Apellidos";
            // 
            // txtNombres
            // 
            txtNombres.Location = new Point(20, 72);
            txtNombres.Name = "txtNombres";
            txtNombres.Size = new Size(350, 30);
            txtNombres.TabIndex = 1;
            // 
            // lblNombres
            // 
            lblNombres.AutoSize = true;
            lblNombres.Location = new Point(15, -20);
            lblNombres.Name = "lblNombres";
            lblNombres.Size = new Size(80, 23);
            lblNombres.TabIndex = 0;
            lblNombres.Text = "Nombres";
            // 
            // panelBotones
            // 
            panelBotones.Controls.Add(btnCerrar);
            panelBotones.Controls.Add(btnEliminar);
            panelBotones.Controls.Add(btnCancelar);
            panelBotones.Controls.Add(btnGuardar);
            panelBotones.Controls.Add(btnEditar);
            panelBotones.Controls.Add(btnNuevo);
            panelBotones.Dock = DockStyle.Bottom;
            panelBotones.Location = new Point(10, 542);
            panelBotones.Name = "panelBotones";
            panelBotones.Size = new Size(380, 70);
            panelBotones.TabIndex = 1;
            // 
            // btnCerrar
            // 
            btnCerrar.BackColor = Color.Gray;
            btnCerrar.FlatStyle = FlatStyle.Flat;
            btnCerrar.ForeColor = Color.White;
            btnCerrar.Location = new Point(314, 10);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(56, 50);
            btnCerrar.TabIndex = 5;
            btnCerrar.Text = "✕";
            btnCerrar.UseVisualStyleBackColor = false;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.FromArgb(220, 53, 69);
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.ForeColor = Color.White;
            btnEliminar.Location = new Point(252, 10);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(56, 50);
            btnEliminar.TabIndex = 4;
            btnEliminar.Text = "🗑";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.FromArgb(108, 117, 125);
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.ForeColor = Color.White;
            btnCancelar.Location = new Point(190, 10);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(56, 50);
            btnCancelar.TabIndex = 3;
            btnCancelar.Text = "↶";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(40, 167, 69);
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(128, 10);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(56, 50);
            btnGuardar.TabIndex = 2;
            btnGuardar.Text = "💾";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnEditar
            // 
            btnEditar.BackColor = Color.FromArgb(255, 193, 7);
            btnEditar.FlatStyle = FlatStyle.Flat;
            btnEditar.ForeColor = Color.Black;
            btnEditar.Location = new Point(66, 10);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(56, 50);
            btnEditar.TabIndex = 1;
            btnEditar.Text = "✏";
            btnEditar.UseVisualStyleBackColor = false;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnNuevo
            // 
            btnNuevo.BackColor = Color.FromArgb(0, 123, 255);
            btnNuevo.FlatStyle = FlatStyle.Flat;
            btnNuevo.ForeColor = Color.White;
            btnNuevo.Location = new Point(4, 10);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(56, 50);
            btnNuevo.TabIndex = 0;
            btnNuevo.Text = "+";
            btnNuevo.UseVisualStyleBackColor = false;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // panelDerecho
            // 
            panelDerecho.Controls.Add(dgvEmpleados);
            panelDerecho.Controls.Add(panelBusqueda);
            panelDerecho.Dock = DockStyle.Fill;
            panelDerecho.Location = new Point(400, 60);
            panelDerecho.Name = "panelDerecho";
            panelDerecho.Padding = new Padding(10);
            panelDerecho.Size = new Size(800, 622);
            panelDerecho.TabIndex = 2;
            // 
            // dgvEmpleados
            // 
            dgvEmpleados.AllowUserToAddRows = false;
            dgvEmpleados.AllowUserToDeleteRows = false;
            dgvEmpleados.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEmpleados.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEmpleados.Dock = DockStyle.Fill;
            dgvEmpleados.Location = new Point(10, 70);
            dgvEmpleados.MultiSelect = false;
            dgvEmpleados.Name = "dgvEmpleados";
            dgvEmpleados.ReadOnly = true;
            dgvEmpleados.RowHeadersWidth = 51;
            dgvEmpleados.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEmpleados.Size = new Size(780, 542);
            dgvEmpleados.TabIndex = 0;
            dgvEmpleados.SelectionChanged += dgvEmpleados_SelectionChanged;
            // 
            // panelBusqueda
            // 
            panelBusqueda.Controls.Add(lblTotalEmpleados);
            panelBusqueda.Controls.Add(txtBuscar);
            panelBusqueda.Controls.Add(lblBuscar);
            panelBusqueda.Dock = DockStyle.Top;
            panelBusqueda.Location = new Point(10, 10);
            panelBusqueda.Name = "panelBusqueda";
            panelBusqueda.Size = new Size(780, 60);
            panelBusqueda.TabIndex = 1;
            // 
            // lblTotalEmpleados
            // 
            lblTotalEmpleados.AutoSize = true;
            lblTotalEmpleados.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotalEmpleados.Location = new Point(10, 35);
            lblTotalEmpleados.Name = "lblTotalEmpleados";
            lblTotalEmpleados.Size = new Size(186, 23);
            lblTotalEmpleados.TabIndex = 2;
            lblTotalEmpleados.Text = "Total de empleados: 0";
            // 
            // txtBuscar
            // 
            txtBuscar.Font = new Font("Segoe UI", 10F);
            txtBuscar.Location = new Point(85, 5);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(300, 30);
            txtBuscar.TabIndex = 1;
            txtBuscar.TextChanged += txtBuscar_TextChanged;
            // 
            // lblBuscar
            // 
            lblBuscar.AutoSize = true;
            lblBuscar.Font = new Font("Segoe UI", 10F);
            lblBuscar.Location = new Point(10, 8);
            lblBuscar.Name = "lblBuscar";
            lblBuscar.Size = new Size(64, 23);
            lblBuscar.TabIndex = 0;
            lblBuscar.Text = "Buscar:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(20, 46);
            label1.Name = "label1";
            label1.Size = new Size(80, 23);
            label1.TabIndex = 15;
            label1.Text = "Nombres";
            // 
            // EmpleadosForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1200, 682);
            Controls.Add(panelDerecho);
            Controls.Add(panelIzquierdo);
            Controls.Add(panelSuperior);
            Name = "EmpleadosForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestión de Empleados - MiniBanco";
            panelSuperior.ResumeLayout(false);
            panelIzquierdo.ResumeLayout(false);
            groupBoxDatos.ResumeLayout(false);
            groupBoxDatos.PerformLayout();
            panelBotones.ResumeLayout(false);
            panelDerecho.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvEmpleados).EndInit();
            panelBusqueda.ResumeLayout(false);
            panelBusqueda.PerformLayout();
            ResumeLayout(false);
        }

        private Panel panelSuperior;
        private Label lblTitulo;
        private Panel panelIzquierdo;
        private GroupBox groupBoxDatos;
        private TextBox txtNombres;
        private Label lblNombres;
        private TextBox txtApellidos;
        private Label lblApellidos;
        private TextBox txtTelefono;
        private Label lblTelefono;
        private TextBox txtEmail;
        private Label lblEmail;
        private TextBox txtUsuario;
        private Label lblUsuario;
        private TextBox txtClave;
        private Label lblClave;
        private ComboBox cboRol;
        private Label lblRol;
        private CheckBox chkActivo;
        private Panel panelBotones;
        private Button btnNuevo;
        private Button btnEditar;
        private Button btnGuardar;
        private Button btnCancelar;
        private Button btnEliminar;
        private Button btnCerrar;
        private Panel panelDerecho;
        private DataGridView dgvEmpleados;
        private Panel panelBusqueda;
        private Label lblBuscar;
        private TextBox txtBuscar;
        private Label lblTotalEmpleados;
        private Label label1;
    }
}