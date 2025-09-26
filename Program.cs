using System;
using System.Windows.Forms;

namespace SistemaGestionBibliotecaWinForms
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            //Crea la base de datos si no existe
            InicializadorBD.CrearBaseDeDatos();

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            ApplicationConfiguration.Initialize();
            Application.Run(new FormLogin());
        }
    }
}