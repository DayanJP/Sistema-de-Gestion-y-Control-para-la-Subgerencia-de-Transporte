using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using clsDatos;

namespace clsNegocio
{
    public class clsEstadistica_CN
    {
        private clsEstadistica_DB datos = new clsEstadistica_DB();

        public DataTable ObtenerObservaciones(string tipoReporte)
        {
            return datos.ObtenerObservaciones(tipoReporte);
        }

        public DataTable ObtenerCodigosMulta(string tipoReporte, int? mes = null, int? anio = null)
        {
            return datos.ObtenerCodigosMulta(tipoReporte, mes, anio);
        }

        public DataTable ObtenerMultasPorInspector(string tipoReporte, int? mes = null, int? anio = null)
        {
            return datos.ObtenerMultasPorInspector(tipoReporte, mes, anio);
        }

        public DataTable ObtenerMultasPorEstado(string tipoReporte, int? mes = null, int? anio = null)
        {
            return datos.ObtenerMultasPorEstado(tipoReporte, mes, anio);
        }

        public DataTable ObtenerMultasPorEstadoYDeposito(string tipoReporte, int? mes = null, int? anio = null)
        {
            return datos.ObtenerMultasPorEstadoYDeposito(tipoReporte, mes, anio);
        }


        //OPERATIVO

        public DataTable ObtenerDuracionPromedioOperativos(string tipoReporte, int? mes = null, int? anio = null)
        {
            return datos.ObtenerDuracionPromedioOperativos(tipoReporte, mes, anio);
        }

        public DataTable ObtenerCantidadPoliciasOperativos(string tipoReporte, int? mes = null, int? anio = null)
        {
            return datos.ObtenerCantidadPoliciasOperativos(tipoReporte, mes, anio);
        }

        public DataTable ObtenerOperativosPorMotivo(string tipoReporte, int? mes = null, int? anio = null)
        {
            return datos.ObtenerOperativosPorMotivo(tipoReporte, mes, anio);
        }

        public DataTable ObtenerOperativosPorInspector(string tipoReporte, int? mes = null, int? anio = null)
        {
            return datos.ObtenerOperativosPorInspector(tipoReporte, mes, anio);
        }

        //REPORTE
        public DataTable ObtenerUbicacionesMasUsadas(string tipoReporte, int? mes = null, int? anio = null)
        {
            return datos.ObtenerUbicacionesMasUsadas(tipoReporte, mes, anio);
        }

        public DataTable ObtenerCantidadReportesPorInspector(string tipoReporte, int? mes = null, int? anio = null)
        {
            return datos.ObtenerCantidadReportesPorInspector(tipoReporte, mes, anio);
        }

        public DataTable ObtenerCantidadReportesPorEstadoRevision(string tipoReporte, int? mes = null, int? anio = null)
        {
            return datos.ObtenerCantidadReportesPorEstadoRevision(tipoReporte, mes, anio);
        }

    }
}
