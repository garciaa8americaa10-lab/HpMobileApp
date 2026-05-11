using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HpMobileApp.Models
{
    public class Resultado
    {
        public DateTime Fecha { get; set; }

        public float R { get; set; }
        public float Delta { get; set; }
        public float SNR { get; set; }

        public string Estado { get; set; }
    }
}
