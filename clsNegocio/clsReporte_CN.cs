using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using clsDatos;
using clsDatos.clsDatos;
using clsEntidad;
using clsEntidad.clsEntidad;

namespace clsNegocio
{
    public class clsReporte_CN
    {
        private clsReporte_DB objReporteDB = new clsReporte_DB();

        public DataTable mtdListarReportes()
        {
            try
            {
                // Asegurarse que no se pasan parámetros
                return objReporteDB.mtdListarReporte();
            }
            catch (SqlException sqlEx)
            {
                if (sqlEx.Message.Contains("has no parameters"))
                {
                    // Registrar el error con todos los detalles
                    Debug.WriteLine("ERROR: Se intentó pasar parámetros a ups_S_ListarReportes");
                    Debug.WriteLine("Stack Trace: " + sqlEx.StackTrace);
                    throw new Exception("Error de configuración en la consulta de reportes", sqlEx);
                }
                throw;
            }
        }

        public void mtdAgregarReporte(clsReporte_CE reporte)
        {
            objReporteDB.mtdAgregarReporteSQL(reporte);
        }

        public void mtdModificarReporte(clsReporte_CE reporte)
        {
            objReporteDB.mtdModificarReporteSQl(reporte);
        }


    }
}

