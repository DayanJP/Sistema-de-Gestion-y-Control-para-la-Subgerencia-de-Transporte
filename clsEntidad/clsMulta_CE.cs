using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clsEntidad
{
    public class clsMulta_CE
    {
        public int IdMultas { get; set; }
        public int IdConductor { get; set; }
        public string CodigoMulta { get; set; }
        public DateTime FechaMulta { get; set; }

        public string ValorUIT { get; set; }
        public string VehiDeposito { get; set; }
        public string EstadoMulta { get; set; }
        public string Observaciones { get; set; }
        public int id_inspector { get; set; }


        public string Codigo { get; set; }
        public string Descripcion { get; set; }
        public string Gravedad { get; set; }
        public string Uit { get; set; }
    }
}
