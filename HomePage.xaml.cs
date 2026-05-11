using System;
using Microsoft.Maui.Graphics;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Dispatching;
using HpMobileApp.Services;
using HpMobileApp.Models;

namespace HpMobileApp
{
    public partial class HomePage : ContentPage
    {
        List<float> basalDatos = new List<float>();
        List<float> enriquecidoDatos = new List<float>();
        float promedioBasal = 0;
        float promedioEnriquecido = 0;

        // CORREGIDO A
        public HomePage()
        {
            InitializeComponent();

            basalDatos.AddRange(new List<float>
        {
            1.40f, 1.41f, 1.39f, 1.42f, 1.40f
        });

            this.Loaded += (s, e) =>
            {
                DibujarGrafica();
            };
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            MainThread.BeginInvokeOnMainThread(() =>
            {
                // 🔥 SI NO HAY PACIENTE
                if (App.PacienteActual == null)
                {
                    LabelNombre.Text = "---";
                    LabelPacienteID.Text = "---";
                    LabelEdad.Text = "---";
                    LabelGenero.Text = "---";

                    LabelR.Text = "---";
                    LabelDelta.Text = "---";
                    LabelSNR.Text = "---";

                    LabelBasal.Text = "---";

                    LabelEnriquecido.Text = "---";

                    LabelResultado.Text = "---";

                    LabelUmbral.Text = "---";

                    LabelEstado.Text = "Sin paciente";

                    basalDatos.Clear();
                    enriquecidoDatos.Clear();

                    DibujarGrafica();

                    return;
                }

                // 🔥 SI HAY PACIENTE
                LabelNombre.Text = App.PacienteActual.Nombre;

                LabelPacienteID.Text = App.PacienteActual.Id;

                LabelEdad.Text = App.PacienteActual.Edad + " años";

                LabelGenero.Text = App.PacienteActual.Genero;

                // 🔥 LIMPIAR RESULTADOS
                LabelR.Text = "---";

                LabelDelta.Text = "---";

                LabelSNR.Text = "---";

                LabelEstado.Text = "Pendiente";

                basalDatos.Clear();
                enriquecidoDatos.Clear();

                DibujarGrafica();
            });
        }

        void ActualizarEstado(string mensaje) { }

        private async void OnCalibrar(object sender, EventArgs e)
        {
            await DisplayAlert("Calibración", "Proceso iniciado", "OK");
        }

        private void OnBasal(object sender, EventArgs e)
        {
            basalDatos.Clear();

            Random random = new Random();

            for (int i = 0; i < App.ConfiguracionActual.NumeroLecturas; i++)
            {
                float valor =
                    1.40f + (float)(random.NextDouble() * 0.05);

                basalDatos.Add(valor);
            }

            DibujarGrafica();

            promedioBasal =   AnalisisService.CalcularPromedio(basalDatos);

            float snr = AnalisisService.CalcularSNR(basalDatos);

            LabelSNR.Text = snr.ToString("F2");
            LabelBasal.Text =  promedioBasal.ToString("F4") + " V";
        }

        private void OnEnriquecido(object sender, EventArgs e)
        {
            enriquecidoDatos.Clear();

            Random random = new Random();

            for (int i = 0; i < App.ConfiguracionActual.NumeroLecturas; i++)
            {
                float valor =
                    1.80f + (float)(random.NextDouble() * 0.30);

                enriquecidoDatos.Add(valor);
            }

            DibujarGrafica();

            promedioEnriquecido =
                AnalisisService.CalcularPromedio(enriquecidoDatos);

            float r =
                AnalisisService.CalcularR(
                    promedioBasal,
                    promedioEnriquecido);

            float delta =
                AnalisisService.CalcularDelta(
                    promedioBasal,
                    promedioEnriquecido);

            
            string estado =
                AnalisisService.EvaluarAptitud(delta);

            float snr =
                AnalisisService.CalcularSNR(enriquecidoDatos);

            LabelR.Text = r.ToString("F2");

            LabelDelta.Text =
                delta.ToString("F2") + "%";

            LabelSNR.Text =
                snr.ToString("F2");

            LabelEnriquecido.Text =  promedioEnriquecido.ToString("F4") + " V";

            LabelEstado.Text = estado;

            LabelResultado.Text = estado;

            LabelUmbral.Text =   "≥ " +    App.ConfiguracionActual.UmbralDelta.ToString("F2") +"%";
        }

        private async void OnDetener(object sender, EventArgs e)
        {
            await DisplayAlert("Detenido", "Ensayo cancelado", "OK");
        }

        private async void OnGuardarPDF(object sender, EventArgs e)
        {
            if (App.PacienteActual == null)
            {
                await DisplayAlert(
                    "Error",
                    "No hay paciente seleccionado",
                    "OK");

                return;
            }

            // 🔥 Crear historial
            var registro = new Historial
            {
                PacienteId = App.PacienteActual.Id,

                NombrePaciente = App.PacienteActual.Nombre,

                Fecha = DateTime.Now.ToString("dd/MM/yyyy HH:mm"),

                TipoEnsayo = "Análisis Completo",

                Estado = LabelEstado.Text,

                R = LabelR.Text,

                Delta = LabelDelta.Text,

                SNR = LabelSNR.Text
            };

            // 🔥 Guardar historial
            App.Historiales.Add(registro);

            // 🔥 OPCIONES DESPUÉS DE GUARDAR
            string opcion = await DisplayActionSheet(
                "Análisis guardado correctamente",
                "OK",
                null,
                "Nueva prueba",
                "Otro paciente");

            // 🔥 NUEVA PRUEBA
            if (opcion == "Nueva prueba")
            {
                basalDatos.Clear();
                enriquecidoDatos.Clear();

                DibujarGrafica();

                LabelR.Text = "---";

                LabelDelta.Text = "---";

                LabelSNR.Text = "---";

                LabelBasal.Text = "---";

                LabelEnriquecido.Text = "---";

                LabelResultado.Text = "---";

                LabelUmbral.Text = "---";

                LabelEstado.Text = "Pendiente";
            }

            // 🔥 OTRO PACIENTE
            else if (opcion == "Otro paciente")
            {
                basalDatos.Clear();
                enriquecidoDatos.Clear();

                DibujarGrafica();

                LabelR.Text = "---";

                LabelDelta.Text = "---";

                LabelSNR.Text = "---";

                LabelBasal.Text = "---";

                LabelEnriquecido.Text = "---";

                LabelResultado.Text = "---";

                LabelUmbral.Text = "---";

                LabelEstado.Text = "Pendiente";

                await Shell.Current.GoToAsync("//PacientePage");
            }
        }

        void DibujarGrafica()
        {
            GraficaLinea.Drawable = new LineChartDrawable
            {
                Basal = basalDatos,
                Enriquecido = enriquecidoDatos
            };

            MainThread.BeginInvokeOnMainThread(() =>
            {
                GraficaLinea.Invalidate();
            });
        }
    }

    // 🔥 GRÁFICA CON EJES
    public class LineChartDrawable : IDrawable
    {
        public List<float> Basal { get; set; } = new();
        public List<float> Enriquecido { get; set; } = new();

        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            var todos = Basal.Concat(Enriquecido).ToList();

            if (todos.Count < 2) return;

            float max = todos.Max();
            float min = todos.Min();
            if (max == min) return;

            float width = dirtyRect.Width;
            float height = dirtyRect.Height;

            float marginLeft = 40;
            float marginBottom = 30;

            float graphWidth = width - marginLeft;
            float graphHeight = height - marginBottom;

            // 🔹 Ejes
            canvas.StrokeColor = Colors.Gray;
            canvas.StrokeSize = 1;

            // Eje Y
            canvas.DrawLine(marginLeft, 0, marginLeft, graphHeight);
            // 🔥 TEXTO EJE Y (Voltaje) VERTICAL CORRECTO
            canvas.SaveState();

            canvas.FontSize = 12;
            canvas.FontColor = Colors.Black;

            // Punto central del eje Y
            float centerX = 15;
            float centerY = graphHeight / 2;

            // Rotar alrededor del centro
            canvas.Rotate(-90, centerX, centerY);

            // Dibujar centrado
            canvas.DrawString("Voltaje (V)",
                centerX - 50,
                centerY - 10,
                100,
                20,
                HorizontalAlignment.Center,
                VerticalAlignment.Center);

            canvas.RestoreState();

            // Eje X
            canvas.DrawLine(marginLeft, graphHeight, width, graphHeight);
            // 🔹 TÍTULO EJE X
            canvas.FontSize = 12;

            canvas.DrawString("Tiempo / Muestras",
                marginLeft,
                graphHeight + 20,
                graphWidth,
                20,
                HorizontalAlignment.Center,
                VerticalAlignment.Top);

            // 🔹 Etiquetas Voltaje
            canvas.FontSize = 10;
            canvas.FontColor = Colors.Black;

            canvas.DrawString($"{max:F2}", 0, 0, marginLeft - 5, 20,
                HorizontalAlignment.Right, VerticalAlignment.Top);

            canvas.DrawString($"{min:F2}", 0, graphHeight - 10, marginLeft - 5, 20,
                HorizontalAlignment.Right, VerticalAlignment.Top);

            // 🔹 Tiempo (índice)
            int total = todos.Count;

            for (int i = 0; i < total; i++)
            {
                float x = marginLeft + (i * graphWidth / (total - 1));

                canvas.DrawString(i.ToString(),
                    x - 10,
                    graphHeight + 2,
                    20,
                    20,
                    HorizontalAlignment.Center,
                    VerticalAlignment.Top);
            }

            // 🔹 Dibujar líneas
            DibujarLinea(canvas, Basal, min, max, marginLeft, graphWidth, graphHeight, Colors.Green);
            DibujarLinea(canvas, Enriquecido, min, max, marginLeft, graphWidth, graphHeight, Colors.Orange);
        }

        void DibujarLinea(ICanvas canvas, List<float> datos,
                          float min, float max,
                          float marginLeft,
                          float graphWidth,
                          float graphHeight,
                          Color color)
        {
            if (datos == null || datos.Count < 2) return;

            float stepX = graphWidth / (datos.Count - 1);

            canvas.StrokeColor = color;
            canvas.StrokeSize = 4;

            for (int i = 0; i < datos.Count - 1; i++)
            {
                float x1 = marginLeft + i * stepX;
                float y1 = graphHeight - ((datos[i] - min) / (max - min)) * graphHeight;

                float x2 = marginLeft + (i + 1) * stepX;
                float y2 = graphHeight - ((datos[i + 1] - min) / (max - min)) * graphHeight;

                canvas.DrawLine(x1, y1, x2, y2);
            }
        }
    }
}