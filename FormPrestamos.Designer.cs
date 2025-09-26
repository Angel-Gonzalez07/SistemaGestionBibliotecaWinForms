namespace SistemaGestionBibliotecaWinForms
{
    partial class FormPrestamos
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
            cmbLibros = new ComboBox();
            txtNombrePersona = new TextBox();
            txtDomicilio = new TextBox();
            txtTelefono = new TextBox();
            dtpPrestamo = new DateTimePicker();
            dtpEntrega = new DateTimePicker();
            btnPrestar = new Button();
            btnDevolver = new Button();
            btnCargar = new Button();
            dgvPrestamos = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvPrestamos).BeginInit();
            SuspendLayout();
            // 
            // cmbLibros
            // 
            cmbLibros.FormattingEnabled = true;
            cmbLibros.Location = new Point(437, 94);
            cmbLibros.Name = "cmbLibros";
            cmbLibros.Size = new Size(182, 33);
            cmbLibros.TabIndex = 0;
            cmbLibros.SelectedIndexChanged += cmbLibros_SelectedIndexChanged_1;
            // 
            // txtNombrePersona
            // 
            txtNombrePersona.Location = new Point(459, 163);
            txtNombrePersona.Name = "txtNombrePersona";
            txtNombrePersona.PlaceholderText = "Nombre Del Usuario";
            txtNombrePersona.Size = new Size(150, 31);
            txtNombrePersona.TabIndex = 1;
            // 
            // txtDomicilio
            // 
            txtDomicilio.Location = new Point(459, 246);
            txtDomicilio.Name = "txtDomicilio";
            txtDomicilio.PlaceholderText = "Direccion";
            txtDomicilio.Size = new Size(150, 31);
            txtDomicilio.TabIndex = 2;
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(459, 345);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.PlaceholderText = "Telefono";
            txtTelefono.Size = new Size(150, 31);
            txtTelefono.TabIndex = 3;
            // 
            // dtpPrestamo
            // 
            dtpPrestamo.Location = new Point(782, 83);
            dtpPrestamo.Name = "dtpPrestamo";
            dtpPrestamo.Size = new Size(300, 31);
            dtpPrestamo.TabIndex = 4;
            // 
            // dtpEntrega
            // 
            dtpEntrega.Location = new Point(875, 160);
            dtpEntrega.Name = "dtpEntrega";
            dtpEntrega.Size = new Size(300, 31);
            dtpEntrega.TabIndex = 5;
            // 
            // btnPrestar
            // 
            btnPrestar.Location = new Point(805, 297);
            btnPrestar.Name = "btnPrestar";
            btnPrestar.Size = new Size(201, 34);
            btnPrestar.TabIndex = 6;
            btnPrestar.Text = "Registrar El Prestamo";
            btnPrestar.UseVisualStyleBackColor = true;
            btnPrestar.Click += btnPrestar_Click;
            // 
            // btnDevolver
            // 
            btnDevolver.Location = new Point(805, 362);
            btnDevolver.Name = "btnDevolver";
            btnDevolver.Size = new Size(201, 34);
            btnDevolver.TabIndex = 7;
            btnDevolver.Text = "Registrar Devolucion";
            btnDevolver.UseVisualStyleBackColor = true;
            btnDevolver.Click += btnDevolver_Click;
            // 
            // btnCargar
            // 
            btnCargar.Location = new Point(805, 436);
            btnCargar.Name = "btnCargar";
            btnCargar.Size = new Size(201, 34);
            btnCargar.TabIndex = 8;
            btnCargar.Text = "Refrescar La Tabla";
            btnCargar.UseVisualStyleBackColor = true;
            // 
            // dgvPrestamos
            // 
            dgvPrestamos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPrestamos.Location = new Point(1071, 297);
            dgvPrestamos.Name = "dgvPrestamos";
            dgvPrestamos.RowHeadersWidth = 62;
            dgvPrestamos.Size = new Size(651, 261);
            dgvPrestamos.TabIndex = 9;
            // 
            // FormPrestamos
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1789, 687);
            Controls.Add(dgvPrestamos);
            Controls.Add(btnCargar);
            Controls.Add(btnDevolver);
            Controls.Add(btnPrestar);
            Controls.Add(dtpEntrega);
            Controls.Add(dtpPrestamo);
            Controls.Add(txtTelefono);
            Controls.Add(txtDomicilio);
            Controls.Add(txtNombrePersona);
            Controls.Add(cmbLibros);
            Name = "FormPrestamos";
            Text = "FormPrestamos";
            Load += FormPrestamos_Load;
            ((System.ComponentModel.ISupportInitialize)dgvPrestamos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbLibros;
        private TextBox txtNombrePersona;
        private TextBox txtDomicilio;
        private TextBox txtTelefono;
        private DateTimePicker dtpPrestamo;
        private DateTimePicker dtpEntrega;
        private Button btnPrestar;
        private Button btnDevolver;
        private Button btnCargar;
        private DataGridView dgvPrestamos;
    }
}