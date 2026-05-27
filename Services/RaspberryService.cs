using System.Net.Http;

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

            // ESPERA MÁXIMO 3 SEGUNDOS
            _http.Timeout =
                TimeSpan.FromSeconds(3);
        }

        public async Task<string>
        ObtenerEstado()
        {
            try
            {
                var respuesta =
                    await _http
                    .GetStringAsync(
                    $"{servidor}/estado");

                respuesta =
                    respuesta
                    .Trim()
                    .ToLower();

                // VALIDAR RESPUESTA REAL
                if (
                    respuesta.Contains("ok")
                    ||
                    respuesta.Contains("estado")
                   )
                {
                    return
                        "Conectado";
                }

                return
                    "Sin conexión";
            }
            catch
            {
                return
                    "Sin conexión";
            }
        }
    }
}