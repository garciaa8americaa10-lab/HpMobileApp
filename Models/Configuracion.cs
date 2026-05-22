using SQLite;

namespace HpMobileApp.Models
{
    public class Configuracion
    {
        [PrimaryKey]
        public int Id { get; set; } = 1;

        // 🔥 Número de lecturas
        public int NumeroLecturas { get; set; } = 5;

        // 🔥 Tiempo entre lecturas
        public int TiempoEntreLecturas { get; set; } = 100;

        // 🔥 Tiempo LED
        public int TiempoLed { get; set; } = 50;

        // 🔥 Umbral
        public float UmbralDelta { get; set; } = 0.5f;
    }
}