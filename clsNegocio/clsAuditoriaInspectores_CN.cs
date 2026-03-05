using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using clsDatos;
using clsEntidad;

namespace clsNegocio
{
    public class clsAuditoriaInspectores_CN
    {
        private clsAuditoriaInspectores_DB datos = new clsAuditoriaInspectores_DB();

        public void mtdAgregarAuditoria(clsAuditoriaInspectores_CE auditoria)
        {
            datos.mtdInsertarAuditoria(auditoria);
        }

        public DataTable mtdObtenerAuditoria()
        {
            return datos.mtdListarAuditoria();
        }

    }
}
