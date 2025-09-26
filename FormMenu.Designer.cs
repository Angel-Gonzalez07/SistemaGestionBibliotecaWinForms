namespace SistemaGestionBibliotecaWinForms
{
    partial class FormMenu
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
            btnLibros = new Button();
            btnPrestamos = new Button();
            btnPersonal = new Button();
            btnAccesos = new Button();
            btnCerrarSesion = new Button();
            SuspendLayout();
            // 
            // btnLibros
            // 
            btnLibros.Location = new Point(654, 133);
            btnLibros.Name = "btnLibros";
            btnLibros.Size = new Size(215, 34);
            btnLibros.TabIndex = 0;
            btnLibros.Text = "Gestion de Libros";
            btnLibros.UseVisualStyleBackColor = true;
            btnLibros.Click += btnLibros_Click;
            // 
            // btnPrestamos
            // 
            btnPrestamos.Location = new Point(649, 206);
            btnPrestamos.Name = "btnPrestamos";
            btnPrestamos.Size = new Size(220, 34);
            btnPrestamos.TabIndex = 1;
            btnPrestamos.Text = "Gestion De Prestamos";
            btnPrestamos.UseVisualStyleBackColor = true;
            btnPrestamos.Click += btnPrestamos_Click;
            // 
            // btnPersonal
            // 
            btnPersonal.Location = new Point(649, 282);
            btnPersonal.Name = "btnPersonal";
            btnPersonal.Size = new Size(248, 34);
            btnPersonal.TabIndex = 2;
            btnPersonal.Text = "Gestion De Empleados";
            btnPersonal.UseVisualStyleBackColor = true;
            btnPersonal.Click += btnPersonal_Click;
            // 
            // btnAccesos
            // 
            btnAccesos.Location = new Point(643, 349);
            btnAccesos.Name = "btnAccesos";
            btnAccesos.Size = new Size(226, 34);
            btnAccesos.TabIndex = 3;
            btnAccesos.Text = "Resgistro de Accesos";
            btnAccesos.UseVisualStyleBackColor = true;
            btnAccesos.Click += btnAccesos_Click;
            // 
            // btnCerrarSesion
            // 
            btnCerrarSesion.Location = new Point(649, 423);
            btnCerrarSesion.Name = "btnCerrarSesion";
            btnCerrarSesion.Size = new Size(199, 34);
            btnCerrarSesion.TabIndex = 4;
            btnCerrarSesion.Text = "Cerrar Sesion";
            btnCerrarSesion.UseVisualStyleBackColor = true;
            btnCerrarSesion.Click += btnCerrarSesion_Click;
            // 
            // FormMenu
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1823, 696);
            Controls.Add(btnCerrarSesion);
            Controls.Add(btnAccesos);
            Controls.Add(btnPersonal);
            Controls.Add(btnPrestamos);
            Controls.Add(btnLibros);
            Name = "FormMenu";
            Text = "FormMenu";
            Load += FormMenu_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button btnLibros;
        private Button btnPrestamos;
        private Button btnPersonal;
        private Button btnAccesos;
        private Button btnCerrarSesion;
    }
}