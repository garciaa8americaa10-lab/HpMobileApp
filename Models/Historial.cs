 using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HpMobileApp.Models
{
    public class Historial
    {
        public string PacienteId { get; set; }
        public string NombrePaciente { get; set; }

        public string Fecha { get; set; }

        public string TipoEnsayo { get; set; }
        public string Estado { get; set; }

        public string R { get; set; }
        public string Delta { get; set; }
        public string SNR { get; set; }
    }
}
