namespace MiniBanco.Forms
{
    partial class TransaccionesForm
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
            grpCuenta = new GroupBox();
            lblSaldoActual = new Label();
            cboCuenta = new ComboBox();
            label1 = new Label();
            grpTransaccion = new GroupBox();
            btnRealizarTransaccion = new Button();
            btnLimpiar = new Button();
            btnCerrar = new Button();
            txtDescripcion = new TextBox();
            txtMonto = new TextBox();
            cboTipoTransaccion = new ComboBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            grpCuenta.SuspendLayout();
            grpTransaccion.SuspendLayout();
            SuspendLayout();
            // 
            // grpCuenta
            // 
            grpCuenta.Controls.Add(lblSaldoActual);
            grpCuenta.Controls.Add(cboCuenta);
            grpCuenta.Controls.Add(label1);
            grpCuenta.Location = new Point(12, 12);
            grpCuenta.Name = "grpCuenta";
            grpCuenta.Size = new Size(455, 177);
            grpCuenta.TabIndex = 0;
            grpCuenta.TabStop = false;
            grpCuenta.Text = "Seleccionar Cuenta";
            // 
            // lblSaldoActual
            // 
            lblSaldoActual.AutoSize = true;
            lblSaldoActual.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSaldoActual.Location = new Point(163, 115);
            lblSaldoActual.Name = "lblSaldoActual";
            lblSaldoActual.Size = new Size(144, 20);
            lblSaldoActual.TabIndex = 2;
            lblSaldoActual.Text = "Saldo Actual: $0.00";
            // 
            // cboCuenta
            // 
            cboCuenta.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCuenta.FormattingEnabled = true;
            cboCuenta.Location = new Point(74, 37);
            cboCuenta.Name = "cboCuenta";
            cboCuenta.Size = new Size(375, 28);
            cboCuenta.TabIndex = 1;
            cboCuenta.SelectedIndexChanged += cboCuenta_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = SystemColors.Desktop;
            label1.Location = new Point(6, 40);
            label1.Name = "label1";
            label1.Size = new Size(62, 20);
            label1.TabIndex = 0;
            label1.Text = "Cuenta: ";
            // 
            // grpTransaccion
            // 
            grpTransaccion.Controls.Add(btnRealizarTransaccion);
            grpTransaccion.Controls.Add(btnLimpiar);
            grpTransaccion.Controls.Add(btnCerrar);
            grpTransaccion.Controls.Add(txtDescripcion);
            grpTransaccion.Controls.Add(txtMonto);
            grpTransaccion.Controls.Add(cboTipoTransaccion);
            grpTransaccion.Controls.Add(label4);
            grpTransaccion.Controls.Add(label3);
            grpTransaccion.Controls.Add(label2);
            grpTransaccion.Location = new Point(473, 12);
            grpTransaccion.Name = "grpTransaccion";
            grpTransaccion.Size = new Size(585, 407);
            grpTransaccion.TabIndex = 3;
            grpTransaccion.TabStop = false;
            grpTransaccion.Text = "Datos de la Transaccion";
            // 
            // btnRealizarTransaccion
            // 
            btnRealizarTransaccion.BackColor = SystemColors.Window;
            btnRealizarTransaccion.ForeColor = SystemColors.Desktop;
            btnRealizarTransaccion.Location = new Point(117, 291);
            btnRealizarTransaccion.Name = "btnRealizarTransaccion";
            btnRealizarTransaccion.Size = new Size(162, 29);
            btnRealizarTransaccion.TabIndex = 4;
            btnRealizarTransaccion.Text = "Realizar Transaccion";
            btnRealizarTransaccion.UseVisualStyleBackColor = false;
            btnRealizarTransaccion.Click += btnRealizarTransaccion_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.ForeColor = SystemColors.Desktop;
            btnLimpiar.Location = new Point(309, 291);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(94, 29);
            btnLimpiar.TabIndex = 5;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnCerrar
            // 
            btnCerrar.ForeColor = SystemColors.Desktop;
            btnCerrar.Location = new Point(441, 291);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(94, 29);
            btnCerrar.TabIndex = 6;
            btnCerrar.Text = "Cerrar";
            btnCerrar.UseVisualStyleBackColor = true;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // txtDescripcion
            // 
            txtDescripcion.BorderStyle = BorderStyle.FixedSingle;
            txtDescripcion.Location = new Point(119, 92);
            txtDescripcion.Multiline = true;
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(422, 155);
            txtDescripcion.TabIndex = 6;
            // 
            // txtMonto
            // 
            txtMonto.BorderStyle = BorderStyle.FixedSingle;
            txtMonto.Location = new Point(417, 40);
            txtMonto.Name = "txtMonto";
            txtMonto.Size = new Size(124, 27);
            txtMonto.TabIndex = 5;
            // 
            // cboTipoTransaccion
            // 
            cboTipoTransaccion.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTipoTransaccion.FormattingEnabled = true;
            cboTipoTransaccion.Location = new Point(119, 40);
            cboTipoTransaccion.Name = "cboTipoTransaccion";
            cboTipoTransaccion.Size = new Size(143, 28);
            cboTipoTransaccion.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = SystemColors.Desktop;
            label4.Location = new Point(11, 92);
            label4.Name = "label4";
            label4.Size = new Size(90, 20);
            label4.TabIndex = 2;
            label4.Text = "Descripcion:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = SystemColors.Desktop;
            label3.Location = new Point(309, 40);
            label3.Name = "label3";
            label3.Size = new Size(56, 20);
            label3.TabIndex = 1;
            label3.Text = "Monto:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = SystemColors.Desktop;
            label2.Location = new Point(11, 40);
            label2.Name = "label2";
            label2.Size = new Size(42, 20);
            label2.TabIndex = 0;
            label2.Text = "Tipo:";
            // 
            // TransaccionesForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1070, 528);
            Controls.Add(grpTransaccion);
            Controls.Add(grpCuenta);
            ForeColor = Color.Green;
            Name = "TransaccionesForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Realizar Transacciones";
            grpCuenta.ResumeLayout(false);
            grpCuenta.PerformLayout();
            grpTransaccion.ResumeLayout(false);
            grpTransaccion.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpCuenta;
        private ComboBox cboCuenta;
        private Label label1;
        private Label lblSaldoActual;
        private GroupBox grpTransaccion;
        private TextBox txtDescripcion;
        private TextBox txtMonto;
        private ComboBox cboTipoTransaccion;
        private Label label4;
        private Label label3;
        private Label label2;
        private Button btnRealizarTransaccion;
        private Button btnLimpiar;
        private Button btnCerrar;
    }
}