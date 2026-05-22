using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;




namespace HpMobileApp.Services
{
    public static class AnalisisService
    {
        // 🔥 PROMEDIO
        public static float CalcularPromedio(List<float> datos)
        {
            if (datos == null || datos.Count == 0)
                return 0;

            return datos.Average();
        }

        // 🔥 DELTA %
        public static float CalcularDelta(float basal, float enriquecido)
        {
            if (basal == 0)
                return 0;

            return ((enriquecido - basal) / basal) * 100;
        }

        // EVALUAR APTITUD
        public static string EvaluarAptitud(
            float delta,
            float umbral)
        {
            if (
                Math.Abs(delta)
                >=
                umbral
               )
            {
                return "APTO";
            }

            return "NO APTO";
        }

        // 🔥 RELACIÓN R
        public static float CalcularR(float basal, float enriquecido)
        {
            if (basal == 0)
                return 0;

            return enriquecido / basal;
        }

        // 🔥 SNR SIMPLE
        public static float CalcularSNR(List<float> datos)
        {
            if (datos == null || datos.Count == 0)
                return 0;

            float promedio = datos.Average();

            float ruido = (float)Math.Sqrt(
                datos.Sum(x => Math.Pow(x - promedio, 2))
                / datos.Count);

            if (ruido == 0)
                return 0;

            return promedio / ruido;
        }
    }
}