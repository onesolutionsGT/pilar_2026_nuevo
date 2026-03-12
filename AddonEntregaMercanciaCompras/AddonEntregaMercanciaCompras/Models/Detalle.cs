using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AddonEntregaMercanciaCompras.Models
{
   public class Detalle
    {
        public string CodigoArticulo { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public double Cantidad { get; set; }
        public double CantidadXLote { get; set; }
        public string Descripcion { get; set; }
        public string CodigoBarra { get; set; }
        public string Lote { get; set; }
        public string Almacen { get; set; }
        public string Ubicacion { get; set; }
        public double Precio { get; set; }
        public string Atributo { get; set; }
        public string Proveedor { get; set; }
    }
}
