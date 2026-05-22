using System.Net.Http;
using System.Text.Json;

namespace HpMobileApp.Services
{
    public class RaspberryService
    {
        private readonly HttpClient _http =
            new HttpClient();

        private string urlBase =
    "http://192.168.137.71:8000";

        public async Task<string>
            ObtenerEstado()
        {
            try
            {
                var respuesta =
                    await _http.GetStringAsync(
                        $"{urlBase}/estado");

                return respuesta;
            }
            catch
            {
                return
                    "Sin conexión";
            }
        }
    }
}