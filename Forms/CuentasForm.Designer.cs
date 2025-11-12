namespace MiniBanco.Forms
{
    partial class CuentasForm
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
            dgvCuentas = new DataGridView();
            grpDatos = new GroupBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtNumeroCuenta = new TextBox();
            cboCliente = new ComboBox();
            cboTipoCuenta = new ComboBox();
            txtSaldo = new TextBox();
            dtpFechaApertura = new DateTimePicker();
            chkEstado = new CheckBox();
            btnNuevo = new Button();
            btnGuardar = new Button();
            btnEditar = new Button();
            btnEliminar = new Button();
            btnCancelar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvCuentas).BeginInit();
            grpDatos.SuspendLayout();
            SuspendLayout();
            // 
            // dgvCuentas
            // 
            dgvCuentas.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvCuentas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCuentas.Location = new Point(12, 312);
            dgvCuentas.MultiSelect = false;
            dgvCuentas.Name = "dgvCuentas";
            dgvCuentas.ReadOnly = true;
            dgvCuentas.RowHeadersWidth = 51;
            dgvCuentas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCuentas.Size = new Size(1038, 301);
            dgvCuentas.TabIndex = 0;
            dgvCuentas.CellContentClick += dgvCuentas_CellContentClick;
            // 
            // grpDatos
            // 
            grpDatos.Controls.Add(btnCancelar);
            grpDatos.Controls.Add(btnEliminar);
            grpDatos.Controls.Add(btnEditar);
            grpDatos.Controls.Add(btnGuardar);
            grpDatos.Controls.Add(btnNuevo);
            grpDatos.Controls.Add(chkEstado);
            grpDatos.Controls.Add(dtpFechaApertura);
            grpDatos.Controls.Add(txtSaldo);
            grpDatos.Controls.Add(cboTipoCuenta);
            grpDatos.Controls.Add(cboCliente);
            grpDatos.Controls.Add(txtNumeroCuenta);
            grpDatos.Controls.Add(label5);
            grpDatos.Controls.Add(label4);
            grpDatos.Controls.Add(label3);
            grpDatos.Controls.Add(label2);
            grpDatos.Controls.Add(label1);
            grpDatos.Location = new Point(12, 12);
            grpDatos.Name = "grpDatos";
            grpDatos.Size = new Size(1038, 294);
            grpDatos.TabIndex = 1;
            grpDatos.TabStop = false;
            grpDatos.Text = "Formulario de Cuentas";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(23, 43);
            label1.Name = "label1";
            label1.Size = new Size(137, 20);
            label1.TabIndex = 0;
            label1.Text = "Numero de Cuenta:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(23, 95);
            label2.Name = "label2";
            label2.Size = new Size(60, 20);
            label2.TabIndex = 1;
            label2.Text = "Cientes:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(23, 145);
            label3.Name = "label3";
            label3.Size = new Size(113, 20);
            label3.TabIndex = 2;
            label3.Text = "Tipo de Cuenta:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(23, 198);
            label4.Name = "label4";
            label4.Size = new Size(93, 20);
            label4.TabIndex = 3;
            label4.Text = "Saldo Inicial:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(452, 43);
            label5.Name = "label5";
            label5.Size = new Size(133, 20);
            label5.TabIndex = 4;
            label5.Text = "Fecha de Apertura:";
            // 
            // txtNumeroCuenta
            // 
            txtNumeroCuenta.BorderStyle = BorderStyle.FixedSingle;
            txtNumeroCuenta.Location = new Point(176, 43);
            txtNumeroCuenta.Name = "txtNumeroCuenta";
            txtNumeroCuenta.ReadOnly = true;
            txtNumeroCuenta.Size = new Size(213, 27);
            txtNumeroCuenta.TabIndex = 5;
            // 
            // cboCliente
            // 
            cboCliente.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCliente.FormattingEnabled = true;
            cboCliente.Location = new Point(176, 95);
            cboCliente.Name = "cboCliente";
            cboCliente.Size = new Size(213, 28);
            cboCliente.TabIndex = 6;
            // 
            // cboTipoCuenta
            // 
            cboTipoCuenta.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTipoCuenta.FormattingEnabled = true;
            cboTipoCuenta.Location = new Point(176, 145);
            cboTipoCuenta.Name = "cboTipoCuenta";
            cboTipoCuenta.Size = new Size(213, 28);
            cboTipoCuenta.TabIndex = 7;
            // 
            // txtSaldo
            // 
            txtSaldo.BorderStyle = BorderStyle.FixedSingle;
            txtSaldo.Location = new Point(176, 198);
            txtSaldo.Name = "txtSaldo";
            txtSaldo.Size = new Size(213, 27);
            txtSaldo.TabIndex = 8;
            // 
            // dtpFechaApertura
            // 
            dtpFechaApertura.Format = DateTimePickerFormat.Short;
            dtpFechaApertura.Location = new Point(610, 43);
            dtpFechaApertura.Name = "dtpFechaApertura";
            dtpFechaApertura.Size = new Size(139, 27);
            dtpFechaApertura.TabIndex = 9;
            // 
            // chkEstado
            // 
            chkEstado.AutoSize = true;
            chkEstado.Checked = true;
            chkEstado.CheckState = CheckState.Checked;
            chkEstado.Location = new Point(452, 99);
            chkEstado.Name = "chkEstado";
            chkEstado.Size = new Size(297, 24);
            chkEstado.TabIndex = 10;
            chkEstado.Text = "Estado de Cuenta (Activa - Desactivada)";
            chkEstado.UseVisualStyleBackColor = true;
            // 
            // btnNuevo
            // 
            btnNuevo.Location = new Point(855, 42);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(161, 29);
            btnNuevo.TabIndex = 11;
            btnNuevo.Text = "Nueva Cuenta";
            btnNuevo.UseVisualStyleBackColor = true;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(855, 77);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(161, 29);
            btnGuardar.TabIndex = 12;
            btnGuardar.Text = "Guardar Cuenta";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnEditar
            // 
            btnEditar.Location = new Point(855, 114);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(161, 29);
            btnEditar.TabIndex = 13;
            btnEditar.Text = "Editar Cuenta";
            btnEditar.UseVisualStyleBackColor = true;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(855, 149);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(161, 29);
            btnEliminar.TabIndex = 14;
            btnEliminar.Text = "Eliminar Cuenta";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(855, 184);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(161, 29);
            btnCancelar.TabIndex = 15;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // CuentasForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1062, 625);
            Controls.Add(grpDatos);
            Controls.Add(dgvCuentas);
            Name = "CuentasForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestion de Cuentas";
            ((System.ComponentModel.ISupportInitialize)dgvCuentas).EndInit();
            grpDatos.ResumeLayout(false);
            grpDatos.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvCuentas;
        private GroupBox grpDatos;
        private DateTimePicker dtpFechaApertura;
        private TextBox txtSaldo;
        private ComboBox cboTipoCuenta;
        private ComboBox cboCliente;
        private TextBox txtNumeroCuenta;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private CheckBox chkEstado;
        private Button btnCancelar;
        private Button btnEliminar;
        private Button btnEditar;
        private Button btnGuardar;
        private Button btnNuevo;
    }
}