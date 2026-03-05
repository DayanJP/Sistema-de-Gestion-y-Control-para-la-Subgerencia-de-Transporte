using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using clsDatos;
using clsEntidad;

namespace clsNegocio
{
    public class clsConductor_CN
    {
        private clsConductor_DB datos = new clsConductor_DB();

        public DataTable mtdObtenerConductores()
        {
            return datos.mtdListarConductores();
        }

        public void mtdAgregarConductor(clsConductor_CE conductor)
        {
            datos.mtdInsertarConductor(conductor);
        }

        public void mtdActualizarConductor(clsConductor_CE conductor)
        {
            datos.mtdActualizarConductor(conductor);
        }


        public clsConductor_CE mtdBuscarConductorPorDNI(string dni)
        {
            return datos.mtdBuscarConductorPorDNI(dni);
        }

        public DataTable ObtenerConductorPorDNI(string dni)
        {
            return datos.ObtenerConductorPorDNI(dni);
        }


        public DataTable ObtenerConductorPorID(int idConductor)
        {
            return datos.ObtenerConductorPorID(idConductor);
        }
    }


}
