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
        RaspberryService raspberry = new RaspberryService();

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

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            // ESTADO RASPBERRY
            var estado =
                await raspberry
                .ObtenerEstado();

            if (estado == "Sin conexión")
            {
                LabelConexion.Text =
                    "🔴 Raspberry desconectada";
            }
            else
            {
                LabelConexion.Text =
                    "🟢 Raspberry conectada";
            }

            MainThread.BeginInvokeOnMainThread(() =>
            {
                // LIMPIAR VARIABLES SIEMPRE
                promedioBasal = 0;

                promedioEnriquecido = 0;

                basalDatos.Clear();

                enriquecidoDatos.Clear();

                DibujarGrafica();

                // SIN PACIENTE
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

                    LabelEstado.Text =
                        "Sin paciente";

                    return;
                }

                // DATOS PACIENTE
                LabelNombre.Text =
                    App.PacienteActual
                    .Nombre;

                LabelPacienteID.Text =
                    App.PacienteActual
                    .Id;

                LabelEdad.Text =
                    App.PacienteActual
                    .Edad
                    + " años";

                LabelGenero.Text =
                    App.PacienteActual
                    .Genero;

                // LIMPIAR RESULTADOS
                LabelR.Text = "---";

                LabelDelta.Text = "---";

                LabelSNR.Text = "---";

                LabelBasal.Text = "---";

                LabelEnriquecido.Text = "---";

                LabelResultado.Text = "---";

                LabelUmbral.Text = "---";

                LabelEstado.Text =
                    "Pendiente";
            });
        }


        void ActualizarEstado(string mensaje) { }

        private async void OnCalibrar(object sender, EventArgs e)
        {
            await DisplayAlert("Calibración", "Proceso iniciado", "OK");
        }



        private async void OnBasal(
      object sender,
      EventArgs e)
        {
            if (App.PacienteActual == null)
            {
                await DisplayAlert(
                    "Paciente requerido",
                    "Seleccione un paciente antes de iniciar el análisis",
                    "OK");

                return;
            }

            // OBTENER CONFIGURACION SQLITE
            var config =
                await App.Database.ObtenerConfiguracion();

            if (config == null)
            {
                config = new Configuracion();
            }

            basalDatos.Clear();

            Random random = new Random();

            for (
                int i = 0;
                i < config.NumeroLecturas; i++)
            {
                float valor =
                    1.40f +
                    (float)(
                    random.NextDouble()
                    * 0.05);

                basalDatos.Add( valor);
            }

            DibujarGrafica();

            promedioBasal =
                AnalisisService
                .CalcularPromedio(
                basalDatos);

            float snr =
                AnalisisService
                .CalcularSNR(
                basalDatos);

            LabelSNR.Text =
                snr.ToString(
                "F2");

            LabelBasal.Text =
                promedioBasal
                .ToString(
                "F4")
                + " V";
        }

        private async void OnEnriquecido(
     object sender,
     EventArgs e)
        {
            if (App.PacienteActual == null)
            {
                await DisplayAlert(
                    "Paciente requerido",
                    "Seleccione un paciente antes de iniciar el análisis",
                    "OK");

                return;
            }

            // OBTENER CONFIGURACION SQLITE
            var config =
                await App.Database
                .ObtenerConfiguracion();

            if (config == null)
            {
                config =
                    new Configuracion();
            }

            enriquecidoDatos.Clear();

            Random random =
                new Random();

            // GENERAR MUESTRAS
            for (
                int i = 0;
                i < config.NumeroLecturas;
                i++
                )
            {
                float valor =
                    1.80f +
                    (float)(
                    random.NextDouble()
                    * 0.30);

                enriquecidoDatos.Add(
                    valor);
            }

            DibujarGrafica();

            // PROMEDIOS
            promedioEnriquecido =
                AnalisisService
                .CalcularPromedio(
                enriquecidoDatos);

            // MÉTRICAS
            float r =
                AnalisisService
                .CalcularR(
                promedioBasal,
                promedioEnriquecido);

            float delta =
                AnalisisService
                .CalcularDelta(
                promedioBasal,
                promedioEnriquecido);

            float snr =
                AnalisisService
                .CalcularSNR(
                enriquecidoDatos);

            // EVALUACIÓN
            string estado =
                AnalisisService
                .EvaluarAptitud(
                    delta,
                    config.UmbralDelta);

            // INTERFAZ
            LabelR.Text =
                r.ToString("F2");

            LabelDelta.Text =
                delta.ToString("F2")
                + "%";

            LabelSNR.Text =
                snr.ToString("F2");

            LabelEnriquecido.Text =
                promedioEnriquecido
                .ToString("F4")
                + " V";

            LabelEstado.Text =
                estado;

            LabelResultado.Text =
                estado;

            LabelUmbral.Text =
                "≥ "
                + config
                .UmbralDelta
                .ToString("F2")
                + "%";
        }

        private async void OnDetener(object sender, EventArgs e)
        {
            await DisplayAlert("Detenido", "Ensayo cancelado", "OK");
        }

        private async void OnGuardarPDF(
     object sender,
     EventArgs e)
        {
            // VALIDAR PACIENTE
            if (App.PacienteActual == null)
            {
                await DisplayAlert(
                    "Error",
                    "No hay paciente seleccionado",
                    "OK");

                return;
            }

            // VALIDAR RESULTADOS
            if (
                LabelR.Text == "---"
                ||
                LabelDelta.Text == "---"
                ||
                LabelBasal.Text == "---"
                ||
                LabelEnriquecido.Text == "---"
               )
            {
                await DisplayAlert(
                    "Error",
                    "No existen resultados para guardar",
                    "OK");

                return;
            }

            // CONVERSIONES
            float r = 0;
            float delta = 0;
            float snr = 0;

            float.TryParse(
                LabelR.Text,
                out r);

            float.TryParse(
                LabelDelta.Text
                .Replace("%", ""),
                out delta);

            float.TryParse(
                LabelSNR.Text
                .Replace("---", "0"),
                out snr);

            // CONFIGURACION
            var config =
                await App.Database
                .ObtenerConfiguracion();

            if (config == null)
            {
                config =
                    new Configuracion();
            }

            // REGISTRO
            var registro =
                new Analisis
                {
                    PacienteId =
                        App.PacienteActual.Id,

                    NombrePaciente =
                        App.PacienteActual.Nombre,

                    Fecha =
                        DateTime.Now
                        .ToString(
                        "dd/MM/yyyy HH:mm"),

                    TipoEnsayo =
                        "NDIR",

                    Estado =
                        LabelEstado.Text,

                    Basal =
                        promedioBasal,

                    Enriquecido =
                        promedioEnriquecido,

                    R =
                        r,

                    Delta =
                        delta,

                    SNR =
                        snr,

                    Resultado =
                        LabelResultado.Text,

                    Umbral =
                        config
                        .UmbralDelta,

                    NumeroLecturas =
                        config
                        .NumeroLecturas
                };

            // GUARDAR SQLITE
            await App.Database
                .GuardarAnalisis(
                registro);

           

            // OPCIONES
            string accion =
                await DisplayActionSheet(
                "Reporte guardado correctamente",
                "Cancelar",
                null,

                "Nueva prueba",

                "Otro paciente",

                "Historial del paciente");

            // NUEVA PRUEBA
            if (
                accion ==
                "Nueva prueba")
            {
                promedioBasal = 0;

                promedioEnriquecido = 0;

                basalDatos.Clear();

                enriquecidoDatos.Clear();

                LabelR.Text = "---";

                LabelDelta.Text = "---";

                LabelSNR.Text = "---";

                LabelBasal.Text = "---";

                LabelEnriquecido.Text = "---";

                LabelResultado.Text = "---";

                LabelEstado.Text =
                    "Pendiente";

                LabelUmbral.Text =
                    "---";

                DibujarGrafica();
            }

            // OTRO PACIENTE
            else if (
                accion ==
                "Otro paciente")
            {
                await Shell.Current
                    .GoToAsync(
                    "//PacientePage");
            }

            // HISTORIAL
            else if (
                accion ==
                "Historial del paciente")
            {
                await Shell.Current
                    .GoToAsync(
                    "//HistorialPage");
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