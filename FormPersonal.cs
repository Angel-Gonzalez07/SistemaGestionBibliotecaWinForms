using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SQLite;

namespace SistemaGestionBibliotecaWinForms
{
    public partial class FormPersonal : Form
    {
        public FormPersonal()
        {
            InitializeComponent();
        }

        private void FormPersonal_Load(object sender, EventArgs e)
        {
            cmbRol.Items.AddRange(new string[] { "Admin", "Bibliotecario", "Empleado" });
            cmbTurno.Items.AddRange(new string[] { "Mañana", "Tarde", "Noche" });

            cmbRol.SelectedIndex = 0;
            cmbTurno.SelectedIndex = 0;

            CargarEmpleados();
        }

        //Cargar Empleados
        private void CargarEmpleados()
        {
            using (var conexion = Conexion.ObtenerConexion())
            {
                string query = "SELECT IdEmpleado, Nombre, Usuario, Rol, Turno, HoraEntrada, HoraSalida, Area FROM Empleados";
                SQLiteDataAdapter da = new SQLiteDataAdapter(query, conexion);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvPersonal.DataSource = dt;

            }
        }

        private void btnCargar_Click(object sender, EventArgs e)
        {
            CargarEmpleados();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            using (var conexion = Conexion.ObtenerConexion())
            {
                string query = @"INSERT INTO Empleados
                                (Nombre, Usuario, Password, Ro,Turno, HoraEntrada, HoraSalida, Area)
                                VALUES (@nombre, @usuario, @password, @rol, @turno, @salida, @area)";
                using (var cmd = new SQLiteCommand(query, conexion))
                {
                    cmd.Parameters.AddWithValue("@nombre", txtNombre.Text.Trim());
                    cmd.Parameters.AddWithValue("@usuario", txtUsuario.Text.Trim());
                    cmd.Parameters.AddWithValue("@password", txtPassword.Text.Trim());
                    cmd.Parameters.AddWithValue("@rol", cmbRol.Text.Trim());
                    cmd.Parameters.AddWithValue("@turno", cmbTurno.Text.Trim());
                    cmd.Parameters.AddWithValue("@entrada", txtHoraEntrada.Text.Trim());
                    cmd.Parameters.AddWithValue("@salida", txtHoraSalida.Text.Trim());
                    cmd.Parameters.AddWithValue("@area", txtArea.Text.Trim());

                    cmd.ExecuteNonQuery();
                }
            }
            CargarEmpleados();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (dgvPersonal.CurrentRow != null)
            {
                int id = Convert.ToInt32(dgvPersonal.CurrentRow.Cells["IdEmpleado"].Value);

                using (var conexion = Conexion.ObtenerConexion())
                {
                    string query = @"UPDATE Empleados SET 
                                    Nombre=@nombre, Usuario=@usuario, Password=@password, Rol=@rol,
                                    Turno=@turno,HoraEntrada=@entrada, HoraSalida=@salida, Area=@area
                                    WHERE IdEmpleado=@id";
                    using (var cmd = new SQLiteCommand(query, conexion))
                    {
                        cmd.Parameters.AddWithValue("@nombre", txtNombre.Text.Trim());
                        cmd.Parameters.AddWithValue("@usuario", txtUsuario.Text.Trim());
                        cmd.Parameters.AddWithValue("@password", txtPassword.Text.Trim());
                        cmd.Parameters.AddWithValue("@rol", cmbRol.Text.Trim());
                        cmd.Parameters.AddWithValue("@turno", cmbTurno.Text.Trim());
                        cmd.Parameters.AddWithValue("@entrada", txtHoraEntrada.Text.Trim());
                        cmd.Parameters.AddWithValue("@salida", txtHoraSalida.Text.Trim());
                        cmd.Parameters.AddWithValue("@area", txtArea.Text.Trim());
                        cmd.Parameters.AddWithValue("@id", id);

                        cmd.ExecuteNonQuery();
                    }
                }
                CargarEmpleados();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvPersonal.CurrentRow != null)
            {
                int id = Convert.ToInt32(dgvPersonal.CurrentRow.Cells["IdEmpleado"].Value);

                using (var conexion = Conexion.ObtenerConexion())
                {
                    string query = "DELETE FROM Empleados WHERE IdEmpleado=@id";
                    using (var cmd = new SQLiteCommand(query, conexion))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            CargarEmpleados();
        }

        // Cuando selecciona un empleado -- llena los campos
        private void dgvPersonal_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvPersonal.CurrentRow != null)
            {
                txtNombre.Text = dgvPersonal.CurrentRow.Cells["Nombre"].Value.ToString();
                txtUsuario.Text = dgvPersonal.CurrentRow.Cells["Usuario"].Value.ToString();
                txtPassword.Text = dgvPersonal.CurrentRow.Cells["Password"].Value.ToString();
                cmbRol.Text = dgvPersonal.CurrentRow.Cells["Rol"].Value.ToString(); 
                cmbTurno.Text = dgvPersonal.CurrentRow.Cells["Turno"].Value.ToString();
                txtHoraEntrada.Text = dgvPersonal.CurrentRow.Cells["HoraEntrada"].Value.ToString();
                txtHoraSalida.Text = dgvPersonal.CurrentRow.Cells["HoraSalida"].Value.ToString();
                txtArea.Text = dgvPersonal.CurrentRow.Cells["Area"].Value.ToString();
            }
        }
    }

}
