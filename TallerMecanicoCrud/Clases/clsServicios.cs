using System;
using System.Collections.Generic;
using System.Text;

namespace TallerMecanicoCrud.Clases
{
    internal class clsServicios
    {
        public string claveServicio { get; set; }
        public string nombreServicio { get; set; }
        public string descripcion { get; set; }
        public decimal costoBase { get; set; }
        public int tiempoEstimadoHoras { get; set; }
    }
}
