using System;
using System.Collections.Generic;
using System.Text;

namespace TallerMecanicoCrud.Clases
{
    internal class clsRefacciones
    {
        public string codigoRefaccion { get; set; }
        public string nombre { get; set; }
        public string marca { get; set; }
        public decimal precioUnitario { get; set; }
        public int stockActual { get; set; }
        public int stockMinimo { get; set; }
        public string proveedor { get; set; }
    }
}
