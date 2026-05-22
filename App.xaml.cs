using HpMobileApp.Models;
using HpMobileApp.Services;

namespace HpMobileApp
{
    public partial class App : Application
    {
        // SQLITE
        public static DatabaseService Database
        {
            get;
            private set;
        }

   

        // PACIENTE ACTIVO
        public static Paciente
            PacienteActual;

        // CONFIGURACIÓN EN MEMORIA
        public static Configuracion?
        ConfiguracionActual;

        public App()
        {
            InitializeComponent();

            string dbPath =
                Path.Combine(
                FileSystem
                .AppDataDirectory,

                "hpmobile.db3");

            Database =
                new DatabaseService(
                    dbPath);
        }

        protected override Window
            CreateWindow(
            IActivationState?
            activationState)
        {
            return new Window(
                new AppShell());
        }
    }
}