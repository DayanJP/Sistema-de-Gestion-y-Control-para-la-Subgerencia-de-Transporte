using clsDatos;
using clsEntidad;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clsNegocio
{
    public class clsAuditoriaMultas_CN
    {
        private clsAuditoriaMultas_DB datos = new clsAuditoriaMultas_DB();

        public void mtdAgregarAuditoria(clsAuditoriaMultas_CE auditoria)
        {
            datos.mtdInsertarAuditoria(auditoria);
        }

        public DataTable mtdListarAuditoria()
        {
            return datos.mtdListarAuditoria();
        }
    }
}
