using System.Net.Http;
using System.Text.Json;

namespace HpMobileApp.Services
{
    public class RaspberryService
    {
        private readonly HttpClient _http;

        private readonly string servidor =
            "http://ras.local:8000";

        public RaspberryService()
        {
            _http =
                new HttpClient();

            _http.Timeout =
                TimeSpan
                .FromSeconds(
                3);
        }

        // ==========================
        // ESTADO
        // ==========================
        public async Task<string>
ObtenerEstado()
        {
            try
            {
                var respuesta =
                    await _http.GetStringAsync(
                        $"{servidor}/estado");

                using var json =
                    JsonDocument.Parse(respuesta);

                return "🟢 Estado: Conectado";
            }
            catch
            {
                return "🔴 Estado: Desconectado";
            }
        }

        // ==========================
        // BASAL
        // ==========================
        public async Task<double>
        ObtenerBasal()
        {
            try
            {
                var respuesta = await _http.GetStringAsync($"{servidor}/basal");

                using var json =  JsonDocument   .Parse(respuesta);

                return json.RootElement .GetProperty( "valor") .GetDouble();
            }
            catch
            {
                return 0;
            }
        }

        // ==========================
        // ENRIQUECIDO
        // ==========================
        public async Task<double>
        ObtenerEnriquecido()
        {
            try
            {
                var respuesta = await _http  .GetStringAsync( $"{servidor}/enriquecido");

                using var json =  JsonDocument .Parse(respuesta);

                return json .RootElement  .GetProperty( "valor")  .GetDouble();
            }
            catch
            {
                return 0;
            }
        }
    }
}