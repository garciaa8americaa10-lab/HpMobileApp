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

        private async void OnGuardar(object sender, EventArgs e)
        {
            string nombre = NombreEntry.Text;
            string edad = EdadEntry.Text;
            string genero = GeneroPicker.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(nombre) || string.IsNullOrEmpty(edad) || string.IsNullOrEmpty(genero))
            {
                await DisplayAlert("Error", "Completa todos los campos", "OK");
                return;
            }

            // 🔥 Generar ID automático
            string id = (App.Pacientes.Count + 1).ToString("D4");

            // ✅ USAR MODELO GLOBAL
            var nuevoPaciente = new Paciente
            {
                Id = id,
                Nombre = nombre,
                Edad = edad,
                Genero = genero
            };

            // 🔥 Guardar
            App.Pacientes.Add(nuevoPaciente);

            // 🔥 Seleccionarlo automáticamente
            App.PacienteActual = nuevoPaciente;

            await DisplayAlert("Éxito", "Paciente guardado", "OK");

            // 🔥 REGRESAR A LISTA (no a registro)
            await Shell.Current.GoToAsync("//PacientePage");
        }
    }
}