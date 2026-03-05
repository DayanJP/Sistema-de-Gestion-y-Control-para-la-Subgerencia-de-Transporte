using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clsEntidad
{
    public class clsAuditoriaInspectores_CE
    {
        public int IdAuditoria { get; set; }
        public int IdUsuario { get; set; }
        public int IdInspector { get; set; }
        public string Accion { get; set; }
        public DateTime FechaModificado { get; set; }
        public string Descripcion { get; set; }
        public string UsuarioResponsable { get; set; } // Solo para mostrar en la vista
        //public string InspectorModificado { get; set; } // Solo para mostrar en la vista
        public clsAuditoriaInspectores_CE() { }
    }
}
