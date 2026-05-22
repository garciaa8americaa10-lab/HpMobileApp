using System.Collections.Generic;
using System.Linq;
using Microsoft.Maui.Controls;
using HpMobileApp.Models;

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

        private async void OnPacienteSeleccionado(
            object sender,
            SelectionChangedEventArgs e)
        {
            var paciente =
                e.CurrentSelection
                .FirstOrDefault()
                as Paciente;

            if (paciente == null)
                return;

            // PACIENTE ACTUAL
            App.PacienteActual =
                paciente;

            // LIMPIAR SELECCIÓN
            ((CollectionView)sender)
                .SelectedItem = null;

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
    }
}