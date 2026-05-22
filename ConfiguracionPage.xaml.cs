using HpMobileApp.Models;

namespace HpMobileApp
{
    public partial class ConfiguracionPage : ContentPage
    {
        public ConfiguracionPage()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            var config =
                await App.Database
                .ObtenerConfiguracion();

            // SI NO EXISTE
            if (config == null)
            {
                config = new Configuracion();

                await App.Database
                    .GuardarConfiguracion(
                    config);
            }

            App.ConfiguracionActual =
                config;

            EntryLecturas.Text =
                config.NumeroLecturas
                .ToString();

            EntryTiempo.Text =
                config.TiempoEntreLecturas
                .ToString();

            EntryLed.Text =
                config.TiempoLed
                .ToString();

            EntryUmbral.Text =
                config.UmbralDelta
                .ToString();
        }

        private async void OnGuardarConfiguracion(
     object sender,
     EventArgs e)
        {
            // VALIDAR
            if (!int.TryParse(
                EntryLecturas.Text,
                out int lecturas))
            {
                await DisplayAlert(
                    "Error",
                    "Número de lecturas inválido",
                    "OK");

                return;
            }

            if (!int.TryParse(
                EntryTiempo.Text,
                out int tiempo))
            {
                await DisplayAlert(
                    "Error",
                    "Tiempo inválido",
                    "OK");

                return;
            }

            if (!int.TryParse(
                EntryLed.Text,
                out int led))
            {
                await DisplayAlert(
                    "Error",
                    "Tiempo LED inválido",
                    "OK");

                return;
            }

            if (!float.TryParse(
                EntryUmbral.Text,
                out float umbral))
            {
                await DisplayAlert(
                    "Error",
                    "Umbral inválido",
                    "OK");

                return;
            }

            // CREAR CONFIGURACION
            var config =
                new Configuracion
                {
                    Id = 1,

                    NumeroLecturas =
                        lecturas,

                    TiempoEntreLecturas =
                        tiempo,

                    TiempoLed =
                        led,

                    UmbralDelta =
                        umbral
                };

            // GUARDAR SQLITE
            await App.Database
                .GuardarConfiguracion(
                config);

            // ACTUALIZAR MEMORIA
            App.ConfiguracionActual =
                config;

            await DisplayAlert(
                "Configuración",
                "Parámetros guardados correctamente",
                "OK");
        }
    }
}