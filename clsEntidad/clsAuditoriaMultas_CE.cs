using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clsEntidad
{
    public class clsAuditoriaMultas_CE
    {
        public int IdAuditoria { get; set; }
        public int IdUsuario { get; set; }
        public int IdMulta { get; set; }
        public string Accion { get; set; }
        public string Descripcion { get; set; }
        public DateTime FechaModificado { get; set; }
    }
}
