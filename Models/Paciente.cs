using SQLite;

namespace HpMobileApp.Models
{
    public class Paciente
    {
        [PrimaryKey]
        public string Id { get; set; }

        public string Nombre { get; set; }

        public int Edad { get; set; }

        public string Genero { get; set; }

        public string FechaRegistro { get; set; }
    }
}