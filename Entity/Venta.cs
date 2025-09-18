using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity
{
    public class Venta
    {
        public int IdVenta { get; set; }
        public string Cliente { get; set; }
        public float Subtotal { get; set; }
        public float Descuento { get; set; }
        public float Total { get; set; }

    }
}
