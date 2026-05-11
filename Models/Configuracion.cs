using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HpMobileApp.Models
{
    public class Configuracion
    {
        // 🔥 Número de lecturas por captura
        public int NumeroLecturas { get; set; } = 5;

        // 🔥 Tiempo entre lecturas (ms)
        public int TiempoEntreLecturas { get; set; } = 100;

        // 🔥 Tiempo LED encendido (ms)
        public int TiempoLed { get; set; } = 50;

        // 🔥 Umbral de aptitud
        public float UmbralDelta { get; set; } = 0.5f;
    }
}