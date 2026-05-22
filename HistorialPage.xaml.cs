using HpMobileApp.Models;
using HpMobileApp.Services;

namespace HpMobileApp
{
    public partial class HistorialPage : ContentPage
    {
        public HistorialPage()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            // SIN PACIENTE
            if (App.PacienteActual == null)
            {
                ListaHistorial.ItemsSource = null;

                EmptyState.IsVisible = true;

                ListaHistorial.IsVisible = false;

                return;
            }

            // LEER ANALISIS SQLITE
            var lista =
                await App.Database
                .ObtenerAnalisis();

            // FILTRAR PACIENTE
            lista = lista
                .Where(
                x =>
                x.PacienteId ==
                App.PacienteActual.Id)
                .OrderByDescending(
                x => x.Fecha)
                .ToList();

            // MOSTRAR
            ListaHistorial.ItemsSource =
                lista;

            EmptyState.IsVisible =
                lista.Count == 0;

            ListaHistorial.IsVisible =
                lista.Count > 0;
        }

        // EXPORTAR PDF
        private async void OnExportarPDF(
       object sender,
       EventArgs e)
        {
            if (App.PacienteActual == null)
            {
                await DisplayAlert(
                    "Error",
                    "No hay paciente seleccionado",
                    "OK");

                return;
            }

            // OBTENER ANALISIS
            var lista =
                await App.Database
                .ObtenerAnalisisPaciente(
                App.PacienteActual.Id);

            if (lista.Count == 0)
            {
                await DisplayAlert(
                    "Error",
                    "No existen análisis",
                    "OK");

                return;
            }

            // ULTIMO ANALISIS
            var ultimo =
                lista
                .OrderByDescending(
                x => x.Fecha)
                .First();

            try
            {
                var pdf =
                    new PdfService();

                string ruta =
                    await pdf
                    .GenerarReporte(
                    ultimo);

                // PREGUNTAR SI ABRIR
                bool abrir =
                    await DisplayAlert(
                        "PDF generado",

                        $"Reporte creado\n\n{ruta}",

                        "Ver",

                        "Cerrar");

                if (abrir)
                {
                    await Launcher
                        .OpenAsync(
                        new OpenFileRequest
                        {
                            File =
                                new ReadOnlyFile(
                                ruta)
                        });
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert(
                    "PDF ERROR",
                    ex.ToString(),
                    "OK");
            }
        }
    }
}