using System.Collections.Generic;
using System.Linq;
using Microsoft.Maui.Controls;
using HpMobileApp.Models; //  IMPORTANTE

namespace HpMobileApp
{
    public partial class PacientePage : ContentPage
    {
        //  YA USA EL MODELO GLOBAL
        List<Paciente> pacientes => App.Pacientes;

        public PacientePage()
        {
            InitializeComponent();

            ListaPacientes.ItemsSource = pacientes;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            //  refresca lista
            ListaPacientes.ItemsSource = null;
            ListaPacientes.ItemsSource = pacientes;
        }

        private async void OnPacienteSeleccionado(object sender, SelectionChangedEventArgs e)
        {
            var paciente = e.CurrentSelection.FirstOrDefault() as Paciente;

            if (paciente == null)
                return;

            //  guardar paciente seleccionado global
            App.PacienteActual = paciente;

            //  limpiar selección (IMPORTANTE)
            ((CollectionView)sender).SelectedItem = null;

            await Shell.Current.GoToAsync("//HomePage");
        }

        private async void OnNuevoPaciente(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("RegistroPage");
        }
    }
}