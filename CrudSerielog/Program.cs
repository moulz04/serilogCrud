using CrudSerielog.models;
using Serilog;
using System;
using System.IO;
using System.Windows.Forms;

namespace CrudSerielog
{
    /// <summary>
    /// Point d'entrée de l'application WinForms.
    /// Configure Serilog (console + fichier journalisé)
    /// et lance le formulaire principal FormProduit.
    /// </summary>
    static class Program
    {
        [STAThread]
        static void Main()
        {
            // Configuration de Serilog : logs en console et dans un fichier
            // avec rotation quotidienne et conservation de 14 jours
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .WriteTo.Console()
                .WriteTo.File(
                    path: Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs", "app-.log"),
                    rollingInterval: RollingInterval.Day,
                    retainedFileCountLimit: 14,
                    outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff} [{Level:u3}] {Message:lj}{NewLine}{Exception}")
                .CreateLogger();

            Log.Information("=== Démarrage de l'application ===");

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Capture des exceptions non gérées sur le thread UI
            Application.ThreadException += (s, e) =>
            {
                Log.Fatal(e.Exception, "Exception non gérée sur le thread UI");
            };

            try
            {
                Application.Run(new FormProduit());
            }
            finally
            {
                Log.Information("=== Fermeture de l'application ===");
                Log.CloseAndFlush();
            }
        }
    }
}
