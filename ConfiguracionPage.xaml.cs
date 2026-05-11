using HpMobileApp.Models;

namespace HpMobileApp
{
    public partial class ConfiguracionPage : ContentPage
    {
        public ConfiguracionPage()
        {
            InitializeComponent();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            // 🔥 CARGAR CONFIGURACIÓN ACTUAL
            EntryLecturas.Text =
                App.ConfiguracionActual.NumeroLecturas.ToString();

            EntryTiempo.Text =
                App.ConfiguracionActual.TiempoEntreLecturas.ToString();

            EntryLed.Text =
                App.ConfiguracionActual.TiempoLed.ToString();

            EntryUmbral.Text =
                App.ConfiguracionActual.UmbralDelta.ToString();
        }

        private async void OnGuardarConfiguracion(object sender, EventArgs e)
        {
            // 🔥 VALIDAR
            if (!int.TryParse(EntryLecturas.Text, out int lecturas))
            {
                await DisplayAlert("Error", "Número de lecturas inválido", "OK");
                return;
            }

            if (!int.TryParse(EntryTiempo.Text, out int tiempo))
            {
                await DisplayAlert("Error", "Tiempo inválido", "OK");
                return;
            }

            if (!int.TryParse(EntryLed.Text, out int led))
            {
                await DisplayAlert("Error", "Tiempo LED inválido", "OK");
                return;
            }

            if (!float.TryParse(EntryUmbral.Text, out float umbral))
            {
                await DisplayAlert("Error", "Umbral inválido", "OK");
                return;
            }

            // 🔥 GUARDAR CONFIGURACIÓN
            App.ConfiguracionActual.NumeroLecturas = lecturas;

            App.ConfiguracionActual.TiempoEntreLecturas = tiempo;

            App.ConfiguracionActual.TiempoLed = led;

            App.ConfiguracionActual.UmbralDelta = umbral;

            await DisplayAlert(
                "Configuración",
                "Parámetros guardados correctamente",
                "OK");
        }
    }
}