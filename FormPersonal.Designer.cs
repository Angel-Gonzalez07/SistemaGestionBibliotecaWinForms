namespace SistemaGestionBibliotecaWinForms
{
    partial class FormPersonal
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
            txtNombre = new TextBox();
            txtUsuario = new TextBox();
            txtPassword = new TextBox();
            cmbRol = new ComboBox();
            cmbTurno = new ComboBox();
            txtHoraEntrada = new TextBox();
            txtHoraSalida = new TextBox();
            txtArea = new TextBox();
            btnAgregar = new Button();
            btnActualizar = new Button();
            btnEliminar = new Button();
            dgvPersonal = new DataGridView();
            btnCargar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvPersonal).BeginInit();
            SuspendLayout();
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(284, 28);
            txtNombre.Name = "txtNombre";
            txtNombre.PlaceholderText = "Nombre Del Empleado";
            txtNombre.Size = new Size(150, 31);
            txtNombre.TabIndex = 0;
            // 
            // txtUsuario
            // 
            txtUsuario.Location = new Point(284, 115);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.PlaceholderText = "Nombre Del Usuario";
            txtUsuario.Size = new Size(150, 31);
            txtUsuario.TabIndex = 1;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(284, 216);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "Contraseña";
            txtPassword.Size = new Size(150, 31);
            txtPassword.TabIndex = 2;
            // 
            // cmbRol
            // 
            cmbRol.FormattingEnabled = true;
            cmbRol.Location = new Point(581, 30);
            cmbRol.Name = "cmbRol";
            cmbRol.Size = new Size(182, 33);
            cmbRol.TabIndex = 3;
            cmbRol.Text = "Roles";
            // 
            // cmbTurno
            // 
            cmbTurno.FormattingEnabled = true;
            cmbTurno.Location = new Point(581, 113);
            cmbTurno.Name = "cmbTurno";
            cmbTurno.Size = new Size(182, 33);
            cmbTurno.TabIndex = 4;
            cmbTurno.Text = "Turnos";
            // 
            // txtHoraEntrada
            // 
            txtHoraEntrada.Location = new Point(581, 192);
            txtHoraEntrada.Name = "txtHoraEntrada";
            txtHoraEntrada.PlaceholderText = "HoraEntrada";
            txtHoraEntrada.Size = new Size(150, 31);
            txtHoraEntrada.TabIndex = 5;
            // 
            // txtHoraSalida
            // 
            txtHoraSalida.Location = new Point(581, 277);
            txtHoraSalida.Name = "txtHoraSalida";
            txtHoraSalida.PlaceholderText = "Hora Salida";
            txtHoraSalida.Size = new Size(150, 31);
            txtHoraSalida.TabIndex = 6;
            // 
            // txtArea
            // 
            txtArea.Location = new Point(581, 339);
            txtArea.Name = "txtArea";
            txtArea.PlaceholderText = "Area De Trabajo";
            txtArea.Size = new Size(150, 31);
            txtArea.TabIndex = 7;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(311, 297);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(112, 34);
            btnAgregar.TabIndex = 8;
            btnAgregar.Text = "Insertar Empleado";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.Location = new Point(346, 352);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(112, 34);
            btnActualizar.TabIndex = 9;
            btnActualizar.Text = "Modificar Empleado";
            btnActualizar.UseVisualStyleBackColor = true;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(372, 407);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(112, 34);
            btnEliminar.TabIndex = 10;
            btnEliminar.Text = "Borrar Empleado";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // dgvPersonal
            // 
            dgvPersonal.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPersonal.Location = new Point(1018, 30);
            dgvPersonal.Name = "dgvPersonal";
            dgvPersonal.RowHeadersWidth = 62;
            dgvPersonal.Size = new Size(734, 225);
            dgvPersonal.TabIndex = 11;
            dgvPersonal.CellContentClick += dgvPersonal_CellContentClick;
            // 
            // btnCargar
            // 
            btnCargar.Location = new Point(359, 459);
            btnCargar.Name = "btnCargar";
            btnCargar.Size = new Size(112, 34);
            btnCargar.TabIndex = 12;
            btnCargar.Text = "Cargar Lista";
            btnCargar.UseVisualStyleBackColor = true;
            btnCargar.Click += btnCargar_Click;
            // 
            // FormPersonal
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1821, 702);
            Controls.Add(btnCargar);
            Controls.Add(dgvPersonal);
            Controls.Add(btnEliminar);
            Controls.Add(btnActualizar);
            Controls.Add(btnAgregar);
            Controls.Add(txtArea);
            Controls.Add(txtHoraSalida);
            Controls.Add(txtHoraEntrada);
            Controls.Add(cmbTurno);
            Controls.Add(cmbRol);
            Controls.Add(txtPassword);
            Controls.Add(txtUsuario);
            Controls.Add(txtNombre);
            Name = "FormPersonal";
            Text = "FormPersonal";
            Load += FormPersonal_Load;
            ((System.ComponentModel.ISupportInitialize)dgvPersonal).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNombre;
        private TextBox txtUsuario;
        private TextBox txtPassword;
        private ComboBox cmbRol;
        private ComboBox cmbTurno;
        private TextBox txtHoraEntrada;
        private TextBox txtHoraSalida;
        private TextBox txtArea;
        private Button btnAgregar;
        private Button btnActualizar;
        private Button btnEliminar;
        private DataGridView dgvPersonal;
        private Button btnCargar;
    }
}