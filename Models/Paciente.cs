using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HpMobileApp.Models
{
    public class Paciente
    {
        public string Id { get; set; }
        public string Nombre { get; set; }
        public string Edad { get; set; }
        public string Genero { get; set; }

        // 🔥 historial individual
        public List<Resultado> Historial { get; set; } = new();
    }
}
