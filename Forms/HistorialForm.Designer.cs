namespace MiniBanco.Forms
{
    partial class HistorialForm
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
            grpFiltros = new GroupBox();
            btnLimpiarFiltros = new Button();
            btnBuscar = new Button();
            dtpHasta = new DateTimePicker();
            dtpDesde = new DateTimePicker();
            label4 = new Label();
            cboTipoFiltro = new ComboBox();
            cboCuenta = new ComboBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            dgvHistorial = new DataGridView();
            lblTotal = new Label();
            lblTotalDepositos = new Label();
            lblTotalRetiros = new Label();
            lblBalance = new Label();
            btnCerrar = new Button();
            grpFiltros.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHistorial).BeginInit();
            SuspendLayout();
            // 
            // grpFiltros
            // 
            grpFiltros.Controls.Add(btnLimpiarFiltros);
            grpFiltros.Controls.Add(btnBuscar);
            grpFiltros.Controls.Add(dtpHasta);
            grpFiltros.Controls.Add(dtpDesde);
            grpFiltros.Controls.Add(label4);
            grpFiltros.Controls.Add(cboTipoFiltro);
            grpFiltros.Controls.Add(cboCuenta);
            grpFiltros.Controls.Add(label3);
            grpFiltros.Controls.Add(label2);
            grpFiltros.Controls.Add(label1);
            grpFiltros.Location = new Point(12, 12);
            grpFiltros.Name = "grpFiltros";
            grpFiltros.Size = new Size(998, 180);
            grpFiltros.TabIndex = 0;
            grpFiltros.TabStop = false;
            grpFiltros.Text = "Filtros";
            // 
            // btnLimpiarFiltros
            // 
            btnLimpiarFiltros.Location = new Point(527, 134);
            btnLimpiarFiltros.Name = "btnLimpiarFiltros";
            btnLimpiarFiltros.Size = new Size(94, 29);
            btnLimpiarFiltros.TabIndex = 9;
            btnLimpiarFiltros.Text = "Limpiar";
            btnLimpiarFiltros.UseVisualStyleBackColor = true;
            btnLimpiarFiltros.Click += btnLimpiarFiltros_Click;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(377, 134);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(94, 29);
            btnBuscar.TabIndex = 8;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // dtpHasta
            // 
            dtpHasta.Format = DateTimePickerFormat.Short;
            dtpHasta.Location = new Point(690, 77);
            dtpHasta.Name = "dtpHasta";
            dtpHasta.Size = new Size(151, 27);
            dtpHasta.TabIndex = 7;
            // 
            // dtpDesde
            // 
            dtpDesde.Format = DateTimePickerFormat.Short;
            dtpDesde.Location = new Point(690, 29);
            dtpDesde.Name = "dtpDesde";
            dtpDesde.Size = new Size(151, 27);
            dtpDesde.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(613, 77);
            label4.Name = "label4";
            label4.Size = new Size(50, 20);
            label4.TabIndex = 5;
            label4.Text = "Hasta:";
            // 
            // cboTipoFiltro
            // 
            cboTipoFiltro.FormattingEnabled = true;
            cboTipoFiltro.Location = new Point(227, 78);
            cboTipoFiltro.Name = "cboTipoFiltro";
            cboTipoFiltro.Size = new Size(340, 28);
            cboTipoFiltro.TabIndex = 4;
            // 
            // cboCuenta
            // 
            cboCuenta.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCuenta.FormattingEnabled = true;
            cboCuenta.Location = new Point(227, 32);
            cboCuenta.Name = "cboCuenta";
            cboCuenta.Size = new Size(340, 28);
            cboCuenta.TabIndex = 3;
            cboCuenta.SelectedIndexChanged += cboCuenta_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(613, 28);
            label3.Name = "label3";
            label3.Size = new Size(54, 20);
            label3.TabIndex = 2;
            label3.Text = "Desde:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(116, 78);
            label2.Name = "label2";
            label2.Size = new Size(92, 20);
            label2.TabIndex = 1;
            label2.Text = "Tipo Cuenta:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(150, 29);
            label1.Name = "label1";
            label1.Size = new Size(58, 20);
            label1.TabIndex = 0;
            label1.Text = "Cuenta:";
            // 
            // dgvHistorial
            // 
            dgvHistorial.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvHistorial.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHistorial.Location = new Point(12, 251);
            dgvHistorial.MultiSelect = false;
            dgvHistorial.Name = "dgvHistorial";
            dgvHistorial.ReadOnly = true;
            dgvHistorial.RowHeadersWidth = 51;
            dgvHistorial.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHistorial.Size = new Size(998, 354);
            dgvHistorial.TabIndex = 10;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(12, 213);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(152, 20);
            lblTotal.TabIndex = 11;
            lblTotal.Text = "Total Transacciones: 0";
            // 
            // lblTotalDepositos
            // 
            lblTotalDepositos.AutoSize = true;
            lblTotalDepositos.Location = new Point(12, 631);
            lblTotalDepositos.Name = "lblTotalDepositos";
            lblTotalDepositos.Size = new Size(155, 20);
            lblTotalDepositos.TabIndex = 12;
            lblTotalDepositos.Text = "Total Depositos: $0.00";
            // 
            // lblTotalRetiros
            // 
            lblTotalRetiros.AutoSize = true;
            lblTotalRetiros.Location = new Point(202, 631);
            lblTotalRetiros.Name = "lblTotalRetiros";
            lblTotalRetiros.Size = new Size(134, 20);
            lblTotalRetiros.TabIndex = 13;
            lblTotalRetiros.Text = "Total Retiros: $0.00";
            // 
            // lblBalance
            // 
            lblBalance.AutoSize = true;
            lblBalance.Location = new Point(371, 631);
            lblBalance.Name = "lblBalance";
            lblBalance.Size = new Size(103, 20);
            lblBalance.TabIndex = 14;
            lblBalance.Text = "Balance: $0.00";
            // 
            // btnCerrar
            // 
            btnCerrar.Location = new Point(895, 627);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(115, 29);
            btnCerrar.TabIndex = 15;
            btnCerrar.Text = "Cerrar";
            btnCerrar.UseVisualStyleBackColor = true;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // HistorialForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1022, 678);
            Controls.Add(btnCerrar);
            Controls.Add(lblBalance);
            Controls.Add(lblTotalRetiros);
            Controls.Add(lblTotalDepositos);
            Controls.Add(lblTotal);
            Controls.Add(dgvHistorial);
            Controls.Add(grpFiltros);
            Name = "HistorialForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Historial de Transacciones";
            grpFiltros.ResumeLayout(false);
            grpFiltros.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHistorial).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grpFiltros;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button btnLimpiarFiltros;
        private Button btnBuscar;
        private DateTimePicker dtpHasta;
        private DateTimePicker dtpDesde;
        private Label label4;
        private ComboBox cboTipoFiltro;
        private ComboBox cboCuenta;
        private DataGridView dgvHistorial;
        private Label lblTotal;
        private Label lblTotalDepositos;
        private Label lblTotalRetiros;
        private Label lblBalance;
        private Button btnCerrar;
    }
}