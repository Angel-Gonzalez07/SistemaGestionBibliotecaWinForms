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
    public partial class FormLibros : Form
    {
        public FormLibros()
        {
            InitializeComponent();
        }

        // Cargar Todos Los Libros En el DataGridView
        private void CargarLibros()
        {
            using (var conexion = Conexion.ObtenerConexion())
            {
                string query = "SELECT IdLibro, Titulo, Autor, Estado FROM Libros";
                SQLiteDataAdapter da = new SQLiteDataAdapter(query, conexion);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvLibros.DataSource = dt;
            }
        }

        private void btnCargar_Click(object sender, EventArgs e)
        {
            CargarLibros();
        }

        //Cuando Se selecciona un libro en la tabla - Llena los TXT
        private void dgvLibros_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvLibros.CurrentRow != null)
            {
                txtTitulo.Text = dgvLibros.CurrentRow.Cells["Titulo"].Value.ToString();
                txtAutor.Text = dgvLibros.CurrentRow.Cells["Autor"].Value.ToString();
                cmbEstado.Text = dgvLibros.CurrentRow.Cells["Estado"].Value.ToString();
            }
        }

        private void FormLibros_Load(object sender, EventArgs e)
        {
            cmbEstado.Items.Add("Disponible");
            cmbEstado.Items.Add("Ocupado");

            CargarLibros();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            using (var conexion = Conexion.ObtenerConexion())
            {
                string query = "INSERT INTO Libros (Titulo, Autor, Estado) VALUES (@titulo, @autor, @estado)";
                using (var cmd = new SQLiteCommand(query, conexion))
                {
                    cmd.Parameters.AddWithValue("@titulo", txtTitulo.Text.Trim());
                    cmd.Parameters.AddWithValue("@autor", txtAutor.Text.Trim());
                    cmd.Parameters.AddWithValue("@estado", cmbEstado.Text.Trim());

                    cmd.ExecuteNonQuery();
                }
            }
            CargarLibros();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (dgvLibros.CurrentRow != null)
            {
                int id = Convert.ToInt32(dgvLibros.CurrentRow.Cells["IdLibro"].Value);

                using (var conexion = Conexion.ObtenerConexion())
                {
                    string query = "UPDATE Libros SET Titulo = @titulo, Autor = @autor, Estado = @estado WHERE IdLibro = @id";
                    using (var cmd = new SQLiteCommand(query, conexion))
                    {
                        cmd.Parameters.AddWithValue("@titulo", txtTitulo.Text.Trim());
                        cmd.Parameters.AddWithValue("@autor", txtAutor.Text.Trim());
                        cmd.Parameters.AddWithValue("@estado", cmbEstado.Text.Trim());
                        cmd.Parameters.AddWithValue("@id", id);

                        cmd.ExecuteNonQuery();
                    }
                }
                CargarLibros();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvLibros.CurrentRow != null)
            {
                int id = Convert.ToInt32(dgvLibros.CurrentRow.Cells["IdLibro"].Value);

                using (var conexion = Conexion.ObtenerConexion())
                {
                    string query = "DELETE FROM Libros WHERE IdLibro = @id";
                    using (var cmd = new SQLiteCommand(query, conexion))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
                CargarLibros();
            }
        }
    }
}
