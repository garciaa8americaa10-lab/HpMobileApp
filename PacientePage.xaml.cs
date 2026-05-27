using System.Collections.Generic;
using System.Linq;
using Microsoft.Maui.Controls;
using HpMobileApp.Models;
using HpMobileApp.Services;

namespace HpMobileApp
{
    public partial class PacientePage : ContentPage
    {
        // LISTA LOCAL
        List<Paciente> pacientes =
            new();

        public PacientePage()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            // LEER SQLITE
            pacientes =
                await App.Database
                .ObtenerPacientes();

            // REFRESCAR
            ListaPacientes.ItemsSource =
                null;

            ListaPacientes.ItemsSource =
                pacientes;
        }

        private async void OnPacienteTap(
     object sender,
     TappedEventArgs e)
        {
            var frame =
                sender as Frame;

            var paciente =
                frame?.
                BindingContext
                as Paciente;

            if (paciente == null)
                return;

            App.PacienteActual =
                paciente;

            await Shell.Current
                .GoToAsync(
                "//HomePage");
        }

        private async void OnNuevoPaciente(
            object sender,
            EventArgs e)
        {
            await Shell.Current
                .GoToAsync(
                nameof(
                RegistroPage));
        }

        private async void OnEliminarPaciente(
      object sender,
      EventArgs e)
        {
            var swipe =
                sender as SwipeItem;

            var paciente =
                swipe?.
                CommandParameter
                as Paciente;

            if (paciente == null)
                return;

            bool confirmar =
                await DisplayAlert(
                    "Eliminar paciente",

                    $"¿Está seguro de eliminar a:\n\n{paciente.Nombre}?",

                    "Sí",

                    "No");

            if (!confirmar)
                return;

            await App.Database
                .EliminarPaciente(
                paciente);

            pacientes =
                await App.Database
                .ObtenerPacientes();

            ListaPacientes.ItemsSource =
                null;

            ListaPacientes.ItemsSource =
                pacientes;

            await DisplayAlert(
                "Éxito",
                "Paciente eliminado",
                "OK");
        }




    }
}