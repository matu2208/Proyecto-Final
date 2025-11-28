using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca_de_Documentos
{
    public class Boleta
    {
        public string NumeroBoleta { get; set; }
        public Cliente Cliente { get; set; }
        public Vendedor Vendedor { get; set; }
        public List<Producto> Productos { get; set; } = new List<Producto>();
        public decimal Total { get; set; }
    }
}
