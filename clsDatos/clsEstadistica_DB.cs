using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clsDatos
{
    public class clsEstadistica_DB
    {
        private clsConexion conexion = new clsConexion();

        public DataTable ObtenerObservaciones(string tipoReporte)
        {
            DataTable dt = new DataTable();

            try
            {
                using (SqlCommand cmd = new SqlCommand("sp_ObservacionesReporteMulta", conexion.mtdAbrirConexion()))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TipoReporte", tipoReporte);

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    adapter.Fill(dt);
                }
            }
            finally
            {
                conexion.mtdCerrarConexion();
            }

            return dt;
        }

        public DataTable ObtenerCodigosMulta(string tipoReporte, int? mes = null, int? anio = null)
        {
            DataTable dt = new DataTable();

            try
            {
                using (SqlCommand cmd = new SqlCommand("sp_CodigoMultaReporte", conexion.mtdAbrirConexion()))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TipoReporte", tipoReporte);
                    cmd.Parameters.AddWithValue("@Mes", (object)mes ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Anio", (object)anio ?? DBNull.Value);

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    adapter.Fill(dt);
                }
            }
            finally
            {
                conexion.mtdCerrarConexion();
            }

            return dt;
        }

        public DataTable ObtenerMultasPorInspector(string tipoReporte, int? mes = null, int? anio = null)
        {
            DataTable dt = new DataTable();

            try
            {
                using (SqlCommand cmd = new SqlCommand("sp_ReporteMultasPorInspector", conexion.mtdAbrirConexion()))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TipoReporte", tipoReporte);
                    cmd.Parameters.AddWithValue("@Mes", (object)mes ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Anio", (object)anio ?? DBNull.Value);

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    adapter.Fill(dt);
                }
            }
            finally
            {
                conexion.mtdCerrarConexion();
            }

            return dt;
        }

        public DataTable ObtenerMultasPorEstado(string tipoReporte, int? mes = null, int? anio = null)
        {
            DataTable dt = new DataTable();

            try
            {
                using (SqlCommand cmd = new SqlCommand("sp_ReporteMultasPorEstado", conexion.mtdAbrirConexion()))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TipoReporte", tipoReporte);
                    cmd.Parameters.AddWithValue("@Mes", (object)mes ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Anio", (object)anio ?? DBNull.Value);

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    adapter.Fill(dt);
                }
            }
            finally
            {
                conexion.mtdCerrarConexion();
            }

            return dt;
        }

        public DataTable ObtenerMultasPorEstadoYDeposito(string tipoReporte, int? mes = null, int? anio = null)
        {
            DataTable dt = new DataTable();

            try
            {
                using (SqlCommand cmd = new SqlCommand("sp_ReporteMultasPorEstadoYDeposito", conexion.mtdAbrirConexion()))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TipoReporte", tipoReporte);
                    cmd.Parameters.AddWithValue("@Mes", (object)mes ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Anio", (object)anio ?? DBNull.Value);

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    adapter.Fill(dt);
                }
            }
            finally
            {
                conexion.mtdCerrarConexion();
            }

            return dt;
        }

        //  OPERATIVOS
        public DataTable ObtenerDuracionPromedioOperativos(string tipoReporte, int? mes = null, int? anio = null)
        {
            DataTable dt = new DataTable();

            try
            {
                using (SqlCommand cmd = new SqlCommand("sp_ReporteDuracionPromedioOperativos", conexion.mtdAbrirConexion()))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TipoReporte", tipoReporte);
                    cmd.Parameters.AddWithValue("@Mes", (object)mes ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Anio", (object)anio ?? DBNull.Value);

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    adapter.Fill(dt);
                }
            }
            finally
            {
                conexion.mtdCerrarConexion();
            }

            return dt;
        }

        public DataTable ObtenerCantidadPoliciasOperativos(string tipoReporte, int? mes = null, int? anio = null)
        {
            DataTable dt = new DataTable();

            try
            {
                using (SqlCommand cmd = new SqlCommand("sp_ReporteCantidadPoliciasOperativos", conexion.mtdAbrirConexion()))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TipoReporte", tipoReporte);
                    cmd.Parameters.AddWithValue("@Mes", (object)mes ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Anio", (object)anio ?? DBNull.Value);

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    adapter.Fill(dt);
                }
            }
            finally
            {
                conexion.mtdCerrarConexion();
            }

            return dt;
        }
        public DataTable ObtenerOperativosPorMotivo(string tipoReporte, int? mes = null, int? anio = null)
        {
            DataTable dt = new DataTable();

            try
            {
                using (SqlCommand cmd = new SqlCommand("sp_ReporteOperativosPorMotivo", conexion.mtdAbrirConexion()))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TipoReporte", tipoReporte);
                    cmd.Parameters.AddWithValue("@Mes", (object)mes ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Anio", (object)anio ?? DBNull.Value);

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    adapter.Fill(dt);
                }
            }
            finally
            {
                conexion.mtdCerrarConexion();
            }

            return dt;
        }
        public DataTable ObtenerOperativosPorInspector(string tipoReporte, int? mes = null, int? anio = null)
        {
            DataTable dt = new DataTable();

            try
            {
                using (SqlCommand cmd = new SqlCommand("sp_ReporteOperativosPorInspector", conexion.mtdAbrirConexion()))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TipoReporte", tipoReporte);
                    cmd.Parameters.AddWithValue("@Mes", (object)mes ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Anio", (object)anio ?? DBNull.Value);

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    adapter.Fill(dt);
                }
            }
            finally
            {
                conexion.mtdCerrarConexion();
            }

            return dt;
        }


        //REPORTE

        public DataTable ObtenerUbicacionesMasUsadas(string tipoReporte, int? mes = null, int? anio = null)
        {
            DataTable dt = new DataTable();

            try
            {
                using (SqlCommand cmd = new SqlCommand("sp_ReporteReporteUbicacionesMasUsadas", conexion.mtdAbrirConexion()))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TipoReporte", tipoReporte);
                    cmd.Parameters.AddWithValue("@Mes", (object)mes ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Anio", (object)anio ?? DBNull.Value);

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    adapter.Fill(dt);
                }
            }
            finally
            {
                conexion.mtdCerrarConexion();
            }

            return dt;
        }

        public DataTable ObtenerCantidadReportesPorInspector(string tipoReporte, int? mes = null, int? anio = null)
        {
            DataTable dt = new DataTable();

            try
            {
                using (SqlCommand cmd = new SqlCommand("sp_ReporteReporteCantidadReportesPorInspector", conexion.mtdAbrirConexion()))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TipoReporte", tipoReporte);
                    cmd.Parameters.AddWithValue("@Mes", (object)mes ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Anio", (object)anio ?? DBNull.Value);

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    adapter.Fill(dt);
                }
            }
            finally
            {
                conexion.mtdCerrarConexion();
            }

            return dt;
        }

        public DataTable ObtenerCantidadReportesPorEstadoRevision(string tipoReporte, int? mes = null, int? anio = null)
        {
            DataTable dt = new DataTable();

            try
            {
                using (SqlCommand cmd = new SqlCommand("sp_ReporteReporteCantidadReportesPorEstadoRevision", conexion.mtdAbrirConexion()))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TipoReporte", tipoReporte);
                    cmd.Parameters.AddWithValue("@Mes", (object)mes ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Anio", (object)anio ?? DBNull.Value);

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    adapter.Fill(dt);
                }
            }
            finally
            {
                conexion.mtdCerrarConexion();
            }

            return dt;
        }

    }
}