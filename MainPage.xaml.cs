using System;

using Microsoft.Maui.Controls;

namespace HpMobileApp
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        void ActualizarEstado(string mensaje)
        {
          
        }

        private async void OnCalibrar(object sender, EventArgs e)
        {
            ActualizarEstado("Calibrando...");
            await DisplayAlert("Calibración", "Proceso iniciado", "OK");
        }

        private async void OnBasal(object sender, EventArgs e)
        {
            ActualizarEstado("Capturando basal...");
            await DisplayAlert("Basal", "Captura en progreso", "OK");

            // Simulación
            LabelR.Text = "1.20";
            LabelDelta.Text = "5%";
            LabelSNR.Text = "2.5";

        
        }

        private async void OnEnriquecido(object sender, EventArgs e)
        {
            ActualizarEstado("Capturando enriquecido...");
            await DisplayAlert("Enriquecido", "Captura en progreso", "OK");

            LabelR.Text = "1.95";
            LabelDelta.Text = "9%";
            LabelSNR.Text = "3.06";

         
        }

        private async void OnDetener(object sender, EventArgs e)
        {
            ActualizarEstado("Proceso detenido");
            await DisplayAlert("Detenido", "Ensayo cancelado", "OK");
        }

        private async void OnGuardarPDF(object sender, EventArgs e)
        {
            ActualizarEstado("Generando PDF...");
            await DisplayAlert("PDF", "Reporte guardado correctamente", "OK");
        }
    }
}