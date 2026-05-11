using HpMobileApp.Models; 
using System.Collections.Generic;

namespace HpMobileApp
{
    public partial class App : Application
    {
        // 🔥 LISTA GLOBAL DE PACIENTES
        public static List<Paciente> Pacientes = new List<Paciente>();

        // 🔥 PACIENTE SELECCIONADO
        public static Paciente PacienteActual;

        // 🔥 HISTORIAL GLOBAL
        public static List<Historial> Historiales = new List<Historial>();

        // 🔥 CONFIGURACIÓN GLOBAL
        public static Configuracion ConfiguracionActual = new Configuracion();

        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}