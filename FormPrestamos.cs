using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaGestionBibliotecaWinForms
{
    public partial class FormPrestamos : Form
    {
        public FormPrestamos()
        {
            InitializeComponent();
        }

        // Cargar los libros en el ComboBox al iniciar el formulario
        private void CargarLibros()
        {
            cmbLibros.Items.Clear();
            using (var conexion = Conexion.ObtenerConexion())
            {
                string query = "SELECT IdLibro, Titulo FROM Libros WHERE Estado = 'Disponible'";
                using (var cmd = new SQLiteCommand(query, conexion))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        cmbLibros.Items.Add($"{reader["IdLibro"]} - {reader["Titulo"]}");
                    }
                }
            }
        }

        // Cargar los préstamos en el DataGridView
        private void CargarPrestamos()
        {
            using (var conexion = Conexion.ObtenerConexion())
            {
                string query = @"SELECT p.IdPrestamo, l.Titulo, p.NombrePersona, p.Domicilio,
                               p.Telefono, p.FechaPrestamo, p.FechaEntrega, p.Estado
                FROM Prestamos p
                JOIN Libros l ON p.IdLibro = l.IdLibro";
                SQLiteDataAdapter da = new SQLiteDataAdapter(query, conexion);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvPrestamos.DataSource = dt;

            }
        }

        private void cmbLibros_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        //Boton Que Registra El Prestamo
        private void btnPrestar_Click(object sender, EventArgs e)
        {
            if (cmbLibros.SelectedItem == null)
            {
                MessageBox.Show("Seleccione un libro.");
                return;
            }

            string? selleccionado = cmbLibros.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(selleccionado))
            {
                MessageBox.Show("Seleccione un libro.");
                return;
            }

            int idLibro = int.Parse(selleccionado.Split('-')[0].Trim());

            using (var conexion = Conexion.ObtenerConexion())
            {
                string query = @"INSERT INTO Prestamos
                                 (IdLibro, NombrePersona, Domicilio, Telefono, FechaPrestamo, FechaEntrega, Estado)
                                 VALUES (@IdLibro, @nombre, @domicilio, @telefono, @fechaP, @fechaE, 'Activo');";

                using (var cmd = new SQLiteCommand(query, conexion))
                {
                    cmd.Parameters.AddWithValue("@IdLibro", idLibro);
                    cmd.Parameters.AddWithValue("@nombre", txtNombrePersona.Text.Trim());
                    cmd.Parameters.AddWithValue("@domicilio", txtDomicilio.Text.Trim());
                    cmd.Parameters.AddWithValue("@telefono", txtTelefono.Text.Trim());
                    cmd.Parameters.AddWithValue("@fechaP", dtpPrestamo.Value.Date);
                    cmd.Parameters.AddWithValue("@fechaE", dtpEntrega.Value.Date);

                    cmd.ExecuteNonQuery();
                }

                //Cambiar el estado del libro a no disponible
                string update = "UPDATE Libros SET Estado='Ocupado' WHERE IdLibro=@IdLibro";
                using (var cmd2 = new SQLiteCommand(update, conexion))
                {
                    cmd2.Parameters.AddWithValue("@IdLibro", idLibro);
                    cmd2.ExecuteNonQuery();
                }

            }
            CargarLibros();
            CargarPrestamos();
        }

        //Boton Que Registra La Devolucion
        private void btnDevolver_Click(object sender, EventArgs e)
        {
            if (dgvPrestamos.CurrentRow != null)
            {
                int idPrestamo = Convert.ToInt32(dgvPrestamos.CurrentRow.Cells["IdPrestamo"].Value);
                string? titulo = dgvPrestamos.CurrentRow.Cells["Titulo"].Value.ToString();

                using (var conexion = Conexion.ObtenerConexion())
                {
                    //Cambiar el estado del prestamo a devuelto
                    string query = "UPDATE Prestamos SET Estado='Devuelto' WHERE IdPrestamo=@Id";
                    using (var cmd = new SQLiteCommand(query, conexion))
                    {
                        cmd.Parameters.AddWithValue("@Id", idPrestamo);
                        cmd.ExecuteNonQuery();
                    }

                    //Cambiar el estado del libro a disponible
                    string update = "UPDATE Libros SET Estado='Disponible' WHERE Titulo=@titulo";
                    using (var cmd2 = new SQLiteCommand(update, conexion))
                    {
                        cmd2.Parameters.AddWithValue("@titulo", titulo);
                        cmd2.ExecuteNonQuery();
                    }
                }
                CargarLibros();
                CargarPrestamos();
            }
        }

        private void FormPrestamos_Load(object sender, EventArgs e)
        {
            CargarLibros();
            CargarPrestamos();
        }
    }
}
