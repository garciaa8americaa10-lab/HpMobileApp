using HpMobileApp.Models;
using System.Linq;

namespace HpMobileApp
{
    public partial class HistorialPage : ContentPage
    {
        public HistorialPage()
        {
            InitializeComponent();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            if (App.PacienteActual == null)
                return;

            // 🔥 SOLO HISTORIAL DEL PACIENTE ACTUAL
            var lista = App.Historiales
                .Where(h => h.PacienteId == App.PacienteActual.Id)
                .ToList();

            ListaHistorial.ItemsSource = lista;
            // 🔥 MOSTRAR MENSAJE SI NO HAY DATOS
            EmptyState.IsVisible = lista.Count == 0;
            ListaHistorial.IsVisible = lista.Count > 0;
        }

        // 🔥 BOTÓN EXPORTAR PDF
        private async void OnExportarPDF(object sender, EventArgs e)
        {
            await DisplayAlert("PDF", "Aquí exportaremos el reporte", "OK");
        }
    }
}