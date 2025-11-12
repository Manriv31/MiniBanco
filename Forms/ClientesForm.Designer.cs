namespace MiniBanco.Forms
{
    partial class ClientesForm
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
            dgvClientes = new DataGridView();
            grpDatos = new GroupBox();
            btnCancelar = new Button();
            btnEliminar = new Button();
            btnEditar = new Button();
            btnGuardar = new Button();
            btnNuevo = new Button();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            txtTelefono = new TextBox();
            txtEmail = new TextBox();
            txtDireccion = new TextBox();
            txtDui = new TextBox();
            label2 = new Label();
            label1 = new Label();
            txtApellidos = new TextBox();
            txtSegundoNombre = new TextBox();
            txtPrimerNombre = new TextBox();
            lblSegundoNombre = new Label();
            lblPrimerNombre = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvClientes).BeginInit();
            grpDatos.SuspendLayout();
            SuspendLayout();
            // 
            // dgvClientes
            // 
            dgvClientes.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvClientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvClientes.Location = new Point(33, 311);
            dgvClientes.MultiSelect = false;
            dgvClientes.Name = "dgvClientes";
            dgvClientes.ReadOnly = true;
            dgvClientes.RowHeadersWidth = 51;
            dgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClientes.Size = new Size(1036, 304);
            dgvClientes.TabIndex = 0;
            dgvClientes.CellContentClick += dgvClientes_CellContentClick;
            // 
            // grpDatos
            // 
            grpDatos.Controls.Add(btnCancelar);
            grpDatos.Controls.Add(btnEliminar);
            grpDatos.Controls.Add(btnEditar);
            grpDatos.Controls.Add(btnGuardar);
            grpDatos.Controls.Add(btnNuevo);
            grpDatos.Controls.Add(label5);
            grpDatos.Controls.Add(label4);
            grpDatos.Controls.Add(label3);
            grpDatos.Controls.Add(txtTelefono);
            grpDatos.Controls.Add(txtEmail);
            grpDatos.Controls.Add(txtDireccion);
            grpDatos.Controls.Add(txtDui);
            grpDatos.Controls.Add(label2);
            grpDatos.Controls.Add(label1);
            grpDatos.Controls.Add(txtApellidos);
            grpDatos.Controls.Add(txtSegundoNombre);
            grpDatos.Controls.Add(txtPrimerNombre);
            grpDatos.Controls.Add(lblSegundoNombre);
            grpDatos.Controls.Add(lblPrimerNombre);
            grpDatos.Location = new Point(33, 25);
            grpDatos.Name = "grpDatos";
            grpDatos.Size = new Size(1036, 264);
            grpDatos.TabIndex = 1;
            grpDatos.TabStop = false;
            grpDatos.Text = "Formulario de Clientes";
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(882, 182);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(124, 29);
            btnCancelar.TabIndex = 18;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(882, 147);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(124, 29);
            btnEliminar.TabIndex = 17;
            btnEliminar.Text = "Eliminar Cliente";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnEditar
            // 
            btnEditar.Location = new Point(882, 107);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(124, 29);
            btnEditar.TabIndex = 16;
            btnEditar.Text = "Editar Cliente";
            btnEditar.UseVisualStyleBackColor = true;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(882, 68);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(124, 29);
            btnGuardar.TabIndex = 15;
            btnGuardar.Text = "Guardar Cliente";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnNuevo
            // 
            btnNuevo.Location = new Point(882, 30);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(124, 29);
            btnNuevo.TabIndex = 14;
            btnNuevo.Text = "Nuevo Cliente";
            btnNuevo.UseVisualStyleBackColor = true;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(451, 127);
            label5.Name = "label5";
            label5.Size = new Size(75, 20);
            label5.TabIndex = 13;
            label5.Text = "Direccion:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(451, 81);
            label4.Name = "label4";
            label4.Size = new Size(49, 20);
            label4.TabIndex = 12;
            label4.Text = "Email:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(451, 28);
            label3.Name = "label3";
            label3.Size = new Size(70, 20);
            label3.TabIndex = 11;
            label3.Text = "Telefono:";
            // 
            // txtTelefono
            // 
            txtTelefono.BorderStyle = BorderStyle.FixedSingle;
            txtTelefono.Location = new Point(578, 27);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(171, 27);
            txtTelefono.TabIndex = 10;
            // 
            // txtEmail
            // 
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Location = new Point(578, 81);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(171, 27);
            txtEmail.TabIndex = 9;
            // 
            // txtDireccion
            // 
            txtDireccion.BorderStyle = BorderStyle.FixedSingle;
            txtDireccion.Location = new Point(578, 127);
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(171, 27);
            txtDireccion.TabIndex = 8;
            // 
            // txtDui
            // 
            txtDui.BorderStyle = BorderStyle.FixedSingle;
            txtDui.Location = new Point(152, 147);
            txtDui.Name = "txtDui";
            txtDui.Size = new Size(211, 27);
            txtDui.TabIndex = 7;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(16, 147);
            label2.Name = "label2";
            label2.Size = new Size(37, 20);
            label2.TabIndex = 6;
            label2.Text = "DUI:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(16, 110);
            label1.Name = "label1";
            label1.Size = new Size(75, 20);
            label1.TabIndex = 5;
            label1.Text = "Apellidos:";
            // 
            // txtApellidos
            // 
            txtApellidos.BorderStyle = BorderStyle.FixedSingle;
            txtApellidos.Location = new Point(152, 107);
            txtApellidos.Name = "txtApellidos";
            txtApellidos.Size = new Size(211, 27);
            txtApellidos.TabIndex = 4;
            // 
            // txtSegundoNombre
            // 
            txtSegundoNombre.BorderStyle = BorderStyle.FixedSingle;
            txtSegundoNombre.Location = new Point(152, 70);
            txtSegundoNombre.Name = "txtSegundoNombre";
            txtSegundoNombre.Size = new Size(211, 27);
            txtSegundoNombre.TabIndex = 3;
            // 
            // txtPrimerNombre
            // 
            txtPrimerNombre.BorderStyle = BorderStyle.FixedSingle;
            txtPrimerNombre.Location = new Point(152, 26);
            txtPrimerNombre.Name = "txtPrimerNombre";
            txtPrimerNombre.Size = new Size(211, 27);
            txtPrimerNombre.TabIndex = 2;
            // 
            // lblSegundoNombre
            // 
            lblSegundoNombre.AutoSize = true;
            lblSegundoNombre.Location = new Point(16, 70);
            lblSegundoNombre.Name = "lblSegundoNombre";
            lblSegundoNombre.Size = new Size(130, 20);
            lblSegundoNombre.TabIndex = 1;
            lblSegundoNombre.Text = "Segundo Nombre:";
            // 
            // lblPrimerNombre
            // 
            lblPrimerNombre.AutoSize = true;
            lblPrimerNombre.Location = new Point(16, 34);
            lblPrimerNombre.Name = "lblPrimerNombre";
            lblPrimerNombre.Size = new Size(114, 20);
            lblPrimerNombre.TabIndex = 0;
            lblPrimerNombre.Text = "Primer Nombre:";
            // 
            // ClientesForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1101, 640);
            Controls.Add(grpDatos);
            Controls.Add(dgvClientes);
            Name = "ClientesForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestion de Clientes";
            ((System.ComponentModel.ISupportInitialize)dgvClientes).EndInit();
            grpDatos.ResumeLayout(false);
            grpDatos.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvClientes;
        private GroupBox grpDatos;
        private Label lblPrimerNombre;
        private TextBox txtApellidos;
        private TextBox txtSegundoNombre;
        private TextBox txtPrimerNombre;
        private Label lblSegundoNombre;
        private Label label1;
        private Label label2;
        private Label label5;
        private Label label4;
        private Label label3;
        private TextBox txtTelefono;
        private TextBox txtEmail;
        private TextBox txtDireccion;
        private TextBox txtDui;
        private Button btnCancelar;
        private Button btnEliminar;
        private Button btnEditar;
        private Button btnGuardar;
        private Button btnNuevo;
    }
}