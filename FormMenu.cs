using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaGestionBibliotecaWinForms
{
    public partial class FormMenu : Form
    {
        public string? rolUsuario;
        public FormMenu()
        {
            InitializeComponent();
        }
        //Constructor que recibe el rol 
        public FormMenu(string rol) : this()
        {
            InitializeComponent();
            rolUsuario = rol;
        }

        private void Configuracion()
        {
            string rol = rolUsuario ?? "invitado";
            //Ajustar opciones del menu segun el rol

            if (rolUsuario == "Admin")
            {
                btnLibros.Enabled = true;
                btnPersonal.Enabled = true;
                btnPrestamos.Enabled = true;
                btnAccesos.Enabled = true;
            }
            else if (rolUsuario == "Bibliotecario")
            {

                btnLibros.Enabled = true;
                btnPrestamos.Enabled = true;
                btnPersonal.Enabled = false;
                btnAccesos.Enabled = false;
            }
            else if (rolUsuario == "Seguridad")
            {
                btnLibros.Enabled = false;
                btnPrestamos.Enabled = false;
                btnPersonal.Enabled = false;
                btnAccesos.Enabled = true;
            }
            else
            {
                btnLibros.Enabled = false;
                btnPrestamos.Enabled = false;
                btnPersonal.Enabled = false;
                btnAccesos.Enabled = false;
            }
        }

        //Botones para abrir los formularios 

        private void btnLibros_Click(object sender, EventArgs e)
        {
            FormLibros f = new FormLibros();
            f.ShowDialog();
        }

        private void btnPrestamos_Click(object sender, EventArgs e)
        {
            FormPrestamos f = new FormPrestamos();
            f.ShowDialog();
        }

        private void btnPersonal_Click(object sender, EventArgs e)
        {
            FormPersonal f = new FormPersonal();
            f.ShowDialog();
        }

        private void btnAccesos_Click(object sender, EventArgs e)
        {
            FormAccesos f = new FormAccesos();
            f.ShowDialog();
        }

        private void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            this.Hide();
            FormLogin login = new FormLogin();
            login.Show();
        }

        private void FormMenu_Load(object sender, EventArgs e)
        {

        }
    }
}
