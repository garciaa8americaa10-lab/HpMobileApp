using HpMobileApp.Models;
using Microsoft.Maui.Controls;

namespace HpMobileApp
{
    public partial class RegistroPage : ContentPage
    {
        public RegistroPage()
        {
            InitializeComponent();
        }

        private async void OnGuardar(
            object sender,
            EventArgs e)
        {
            // DATOS
            string nombre =
                NombreEntry.Text;

            string edadTexto =
                EdadEntry.Text;

            string genero =
                GeneroPicker
                .SelectedItem?
                .ToString();

            // VALIDAR CAMPOS
            if (
                string.IsNullOrWhiteSpace(
                    nombre)
                ||
                string.IsNullOrWhiteSpace(
                    edadTexto)
                ||
                string.IsNullOrWhiteSpace(
                    genero)
               )
            {
                await DisplayAlert(
                    "Error",
                    "Completa todos los campos",
                    "OK");

                return;
            }

            // VALIDAR EDAD
            bool valida =
                int.TryParse(
                    edadTexto,
                    out int edad);

            if (!valida)
            {
                await DisplayAlert(
                    "Error",
                    "Edad inválida",
                    "OK");

                return;
            }

            // OBTENER PACIENTES
            var pacientes =
                await App.Database
                .ObtenerPacientes();

            // GENERAR ID
            string nuevoId =
                (
                    pacientes.Count + 1
                )
                .ToString("D4");

            // CREAR PACIENTE
            var nuevoPaciente =
                new Paciente
                {
                    Id =
                        nuevoId,

                    Nombre =
                        nombre,

                    Edad =
                        edad,

                    Genero =
                        genero,

                    FechaRegistro =
                        DateTime.Now
                        .ToString(
                        "dd/MM/yyyy HH:mm")
                };

            // GUARDAR SQLITE
            await App.Database
                .GuardarPaciente(
                nuevoPaciente);

            // PACIENTE ACTIVO
            App.PacienteActual =
                nuevoPaciente;

            await DisplayAlert(
                "Paciente",
                "Paciente guardado correctamente",
                "OK");

            // REGRESAR
            await Shell.Current
                .GoToAsync(
                "//PacientePage");
        }
    }
}