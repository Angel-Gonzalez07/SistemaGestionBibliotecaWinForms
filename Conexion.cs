using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SQLite;
using System.IO;

namespace SistemaGestionBibliotecaWinForms
{ public static class Conexion
    {
        private static readonly string nombreBD = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "biblioteca.db");

        public static SQLiteConnection ObtenerConexion()
        {
           var cs= $"Data Source={nombreBD};Version=3;";
            var conexion = new SQLiteConnection(cs);
            conexion.Open();
            return conexion;
        }

        public static string RutaBD => nombreBD;
    }
    
}
