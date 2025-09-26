using System;
using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;
namespace SistemaGestionBibliotecaWinForms
{
    public partial class FormAccesos : Form
    {
        public FormAccesos()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void FormAccesos_Load(object sender, EventArgs e)
        {
            CargarEmpleados();
            cmbTipoAcceso.Items.AddRange(new string[] { "Entrada", "Salida" });
            cmbTipoAcceso.SelectedIndex = 0;
            CargarAccesos();
        }

        private void CargarEmpleados()
        {
            using (var conexion = Conexion.ObtenerConexion())
            {
                string query = "SELECT IdEmpleado, Nombre FROM Empleados";
                SQLiteDataAdapter da = new SQLiteDataAdapter(query, conexion);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbEmpleados.DataSource = dt;
                cmbEmpleados.DisplayMember = "Nombre";
                cmbEmpleados.ValueMember = "IdEmpleado";

            }
        }

        private void CargarAccesos()
        {
            using (var conexion = Conexion.ObtenerConexion())
            {
                string query = "SELECT a.IdAcceso, e.Nombre, a.FechaHoraEntrada, a.HoraHoraSalida " +
                               "FROM Accesos a INNER JOIN Empleados e ON a.IdEmpleado = e.IdEmpleado";
                SQLiteDataAdapter da = new SQLiteDataAdapter(query, conexion);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvAccesos.DataSource = dt;
            }
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            using (var conexion = Conexion.ObtenerConexion())
            {
                string query = @"INSERT INTO Accesos (IdEmpleado, TipoAcceso, FechaHora)
                                VALUES (@idEmpleado, @tipo, @fecha)";
                using (var cmd = new SQLiteCommand(query, conexion))
                {
                    cmd.Parameters.AddWithValue("@idEmpleado", cmbEmpleados.SelectedValue);
                    cmd.Parameters.AddWithValue("@tipo", cmbTipoAcceso.Text);
                    cmd.Parameters.AddWithValue("@fecha", dtpFecha.Value);

                    cmd.ExecuteNonQuery();
                }
            }
            CargarAccesos();
        }

        private void btnCargar_Click(object sender, EventArgs e)
        {
            CargarAccesos();
        }
    }
}
