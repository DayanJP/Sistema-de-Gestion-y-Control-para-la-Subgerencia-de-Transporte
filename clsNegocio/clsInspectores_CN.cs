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
    public class clsInspectores_CN
    {
        private clsInspectores_DB db = new clsInspectores_DB();

        public DataTable mtdObtenerInspectores()
        {
            return db.mtdListarInspectores();
        }

        public void mtdAgregarInspector(clsInspectores_CE inspectores)
        {
            db.mtdAgregarInspectoresSQL(inspectores);
        }

        public void mtdModificarInspectores(clsInspectores_CE inspectores)
        {
            db.mtdModificarInspectoresSQl(inspectores);
        }
        //Auditoria
        public int ObtenerUltimoIdInspector()
        {
            return db.ObtenerUltimoIdInspector();
        }

        public DataTable mtdBuscarInspectoresPorIdONombre(string filtro)
        {
            return db.mtdBuscarInspectoresPorIdONombre(filtro);
        }
        public bool ExisteRUC(string ruc)
        {
            clsInspectores_DB datos = new clsInspectores_DB();
            return datos.ExisteRUC(ruc);
        }
        public bool ExisteDNI(string dni)
        {
            clsInspectores_DB datos = new clsInspectores_DB();
            return datos.ExisteDNI(dni);
        }

        public bool ExisteRUCParaOtroInspector(string ruc, int idInspector)
        {
            clsInspectores_DB datos = new clsInspectores_DB();
            return datos.ExisteRUCParaOtroInspector(ruc, idInspector);
        }

        public bool ExisteDNIParaOtroInspector(string dni, int idInspector)
        {
            clsInspectores_DB datos = new clsInspectores_DB();
            return datos.ExisteDNIParaOtroInspector(dni, idInspector);
        }

        public DataTable ObtenerInspectorPorDNI(string dni)
        {
            return db.ObtenerInspectorPorDNI(dni);
        }

        public DataTable ObtenerInspectorPorID(int id)
        {
            return db.ObtenerInspectorPorID(id);
        }
    }
}
