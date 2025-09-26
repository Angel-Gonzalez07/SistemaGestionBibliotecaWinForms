namespace SistemaGestionBibliotecaWinForms
{
    partial class FormAccesos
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
            dtpFecha = new DateTimePicker();
            cmbEmpleados = new ComboBox();
            cmbTipoAcceso = new ComboBox();
            btnRegistrar = new Button();
            dgvAccesos = new DataGridView();
            btnCargar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvAccesos).BeginInit();
            SuspendLayout();
            // 
            // dtpFecha
            // 
            dtpFecha.Location = new Point(600, 23);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(300, 31);
            dtpFecha.TabIndex = 0;
            // 
            // cmbEmpleados
            // 
            cmbEmpleados.FormattingEnabled = true;
            cmbEmpleados.Location = new Point(174, 78);
            cmbEmpleados.Name = "cmbEmpleados";
            cmbEmpleados.Size = new Size(182, 33);
            cmbEmpleados.TabIndex = 1;
            cmbEmpleados.Text = "Empleado";
            // 
            // cmbTipoAcceso
            // 
            cmbTipoAcceso.FormattingEnabled = true;
            cmbTipoAcceso.Location = new Point(174, 164);
            cmbTipoAcceso.Name = "cmbTipoAcceso";
            cmbTipoAcceso.Size = new Size(182, 33);
            cmbTipoAcceso.TabIndex = 2;
            cmbTipoAcceso.Text = "Tipo";
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(174, 267);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(182, 34);
            btnRegistrar.TabIndex = 3;
            btnRegistrar.Text = "Guardar Acceso";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // dgvAccesos
            // 
            dgvAccesos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAccesos.Location = new Point(424, 129);
            dgvAccesos.Name = "dgvAccesos";
            dgvAccesos.RowHeadersWidth = 62;
            dgvAccesos.Size = new Size(800, 255);
            dgvAccesos.TabIndex = 5;
            // 
            // btnCargar
            // 
            btnCargar.Location = new Point(174, 327);
            btnCargar.Name = "btnCargar";
            btnCargar.Size = new Size(182, 34);
            btnCargar.TabIndex = 6;
            btnCargar.Text = "Refrescar Lista";
            btnCargar.UseVisualStyleBackColor = true;
            btnCargar.Click += btnCargar_Click;
            // 
            // FormAccesos
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1254, 641);
            Controls.Add(btnCargar);
            Controls.Add(dgvAccesos);
            Controls.Add(btnRegistrar);
            Controls.Add(cmbTipoAcceso);
            Controls.Add(cmbEmpleados);
            Controls.Add(dtpFecha);
            Name = "FormAccesos";
            Text = "FormAccesos";
            Load += FormAccesos_Load;
            ((System.ComponentModel.ISupportInitialize)dgvAccesos).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DateTimePicker dtpFecha;
        private ComboBox cmbEmpleados;
        private ComboBox cmbTipoAcceso;
        private Button btnRegistrar;
        private DataGridView dgvAccesos;
        private Button btnCargar;
    }
}