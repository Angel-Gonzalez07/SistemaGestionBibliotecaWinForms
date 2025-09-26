using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SQLite;
using System.IO;

namespace SistemaGestionBibliotecaWinForms
{
    internal class InicializadorBD
    {
        private static string nombreBD = "biblioteca.db";

        public static void CrearBaseDeDatos()
        {
            string ruta = Conexion.RutaBD;

            // Si no esxiste el archivo lo crea
            if (!File.Exists(nombreBD))
            {
                SQLiteConnection.CreateFile(nombreBD);
                using (var conexion = new SQLiteConnection($"Data Source={nombreBD};Version=3;"))
                {
                    conexion.Open();
                    string script = @"
                    Create Table Empleados (
                        IdEmpleado INTEGER PRIMARY KEY AUTOINCREMENT,
                        Nombre TEXT NOT NULL,
                        Usuario TEXT UNIQUE NOT NULL,
                        Password TEXT NOT NULL,
                        Turno TEXT,
                        Rol TEXT NOT NULL,
                        HoraEntrada TEXT,
                        HoraSalida TEXT,
                        Area Text
                    );
       
                    Create TABLE Libros (
                        IdLibro INTEGER PRIMARY KEY AUTOINCREMENT,
                        Titulo TEXT NOT NULL,
                        Autor TEXT,
                        Estado TEXT DEFAULT ´Disponible´
                    );
                  
                    Create TABLE Prestamos (
                        IdPrestamo INTEGER PRIMARY KEY AUTOINCREMENT,
                        IdLibro INTEGER NOT NULL,
                        NombrePersona TEXT NOT NULL,
                        Domicilio TEXT,
                        Telefono TEXT,
                        FechaPrestamo TEXT,
                        FechaEntrega TEXT,
                        Estado TEXT DEFAULT 'Acrivo',
                        FOREIGN KEY (IdLibro) REFERENCES Libros(IdLibro)
                    );

                    Create TABLE Accesos (
                        IdAcceso INTEGER PRIMARY KEY AUTOINCREMENT,
                        IdEmpleado,
                        FechaHoraEntrada TEXT,
                        HoraHoraSalida TEXT,
                        FOREIGN KEY (IdEmpleado) REFERENCES Empleados(IdEmpleado)
                    );
            
                    INSERT INTO Empleados (Nombre, Usuario, Password, Rol ,Turno, HoraEntrada, HoraSalida, Area)
                    VALUES ('Administrador General', 'admin','1234','Admin', 'M', '08:00', '16:00', 'Direccion');
                    ";

                    SQLiteCommand cmd = new SQLiteCommand(script, conexion);
                    cmd.ExecuteNonQuery();
                }
                
                Console.WriteLine("Base de datos creada exitosamente.");
            }
        }
    }
}
