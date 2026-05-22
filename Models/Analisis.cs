using SQLite;

namespace HpMobileApp.Models
{
    public class Analisis
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        // PACIENTE
        public string PacienteId { get; set; }

        public string NombrePaciente { get; set; }

        // FECHA
        public string Fecha { get; set; }

        // ENSAYO
        public string TipoEnsayo { get; set; }

        public string Estado { get; set; }

        // MEDICIONES
        public float Basal { get; set; }

        public float Enriquecido { get; set; }

        // RESULTADOS
        public float R { get; set; }

        public float Delta { get; set; }

        public float SNR { get; set; }

        public string Resultado { get; set; }

        // CONFIGURACIÓN
        public float Umbral { get; set; }

        public int NumeroLecturas { get; set; }
    }
}