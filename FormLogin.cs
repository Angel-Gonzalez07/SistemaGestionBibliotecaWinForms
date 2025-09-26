using System;
using System.Data.SQLite;
using System.Windows.Forms;

namespace SistemaGestionBibliotecaWinForms
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string contrasena = txtContraseña.Text.Trim();

            if (usuario == "" || contrasena == "")
            {
                MessageBox.Show("Por favor, complete todos los campos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (var conexion = Conexion.ObtenerConexion())
                {
                    string query = "SELECT Rol FROM Empleados WHERE Usuario=@usuario AND Password=@pass";

                    using (var cmd= new SQLiteCommand(query, conexion))
                    {
                        cmd.Parameters.AddWithValue("@usuario", usuario);
                        cmd.Parameters.AddWithValue("@pass", contrasena);

                        var resultado = cmd.ExecuteScalar();

                        if (resultado != null && resultado != DBNull.Value)
                        {
                            string rolusuario = resultado.ToString() ?? "invitado";
                            MessageBox.Show($"Bienvenido {usuario} - Rol: {rolusuario}");

                            //Abrir Menu
                            FormMenu menu = new FormMenu(rolusuario);
                            menu.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Usuario o contraseña incorreta",
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); return;
                        }
                    }

                }
            }
            catch(Exception ex)
            {
                MessageBox.Show("Error al conectar con ka BD" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
