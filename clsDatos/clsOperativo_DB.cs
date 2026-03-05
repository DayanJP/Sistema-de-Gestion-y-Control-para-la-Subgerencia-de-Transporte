using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using clsEntidad;

namespace clsDatos
{
    public class clsOperativo_DB
    {

        private clsConexion conexion = new clsConexion();
        private SqlCommand comando = new SqlCommand();
        private SqlDataReader leer;
        private DataTable tabla = new DataTable();

        public DataTable mtdListarOperativos()
        {
            tabla = new DataTable();
            comando.Connection = conexion.mtdAbrirConexion();
            comando.CommandText = "ups_S_ListarOperativos";
            comando.CommandType = CommandType.StoredProcedure;

            comando.Parameters.Clear();

            leer = comando.ExecuteReader();
            tabla.Load(leer);

            conexion.mtdCerrarConexion();
            return tabla;
        }

        public void mtdInsertarOperativo(clsOperativo_CE o)
        {
            comando.Connection = conexion.mtdAbrirConexion();
            comando.CommandText = "ups_I_agregarOperativo";
            comando.CommandType = CommandType.StoredProcedure;

            comando.Parameters.AddWithValue("@Fecha_operativo", o.FechaOperativo);
            comando.Parameters.AddWithValue("@hora_ini", o.HoraInicio);
            comando.Parameters.AddWithValue("@hora_fin", o.HoraFin);
            comando.Parameters.AddWithValue("@cantidad_policias", o.CantidadPolicias);
            comando.Parameters.AddWithValue("@cant_inspectores", o.CantidadInspectores);
            comando.Parameters.AddWithValue("@direccion", o.Direccion);
            comando.Parameters.AddWithValue("@Motivo_Operativo", o.MotivoOperativo);
            comando.Parameters.AddWithValue("@Resultado", o.Resultado);


            comando.ExecuteNonQuery();
            comando.Parameters.Clear();
            conexion.mtdCerrarConexion();
        }

        public void mtdActualizarOperativo(clsOperativo_CE o)
        {
            comando.Connection = conexion.mtdAbrirConexion();
            comando.CommandText = "usp_U_ModificarOperativo";
            comando.CommandType = CommandType.StoredProcedure;

            comando.Parameters.AddWithValue("@id_Operativo", o.IdOperativo);
            comando.Parameters.AddWithValue("@Fecha_operativo", o.FechaOperativo);
            comando.Parameters.AddWithValue("@hora_ini", o.HoraInicio);
            comando.Parameters.AddWithValue("@hora_fin", o.HoraFin);
            comando.Parameters.AddWithValue("@cantidad_policias", o.CantidadPolicias);
            comando.Parameters.AddWithValue("@cant_inspectores", o.CantidadInspectores);
            comando.Parameters.AddWithValue("@direccion", o.Direccion);
            comando.Parameters.AddWithValue("@Motivo_Operativo", o.MotivoOperativo);
            comando.Parameters.AddWithValue("@Resultado", o.Resultado);


            comando.ExecuteNonQuery();
            comando.Parameters.Clear();
            conexion.mtdCerrarConexion();
        }

        public int ObtenerIDOperativoDisponible()
        {
            int nuevoID = 1; // Por defecto

            comando.Connection = conexion.mtdAbrirConexion();
            comando.CommandText = @"
            SELECT ISNULL(MIN(t1.id_Operativo + 1), 1) AS ID_Faltante
            FROM tbOperativos t1
            LEFT JOIN tbOperativos t2 ON t1.id_Operativo + 1 = t2.id_Operativo
            WHERE t2.id_Operativo IS NULL";
            comando.CommandType = CommandType.Text;

            var result = comando.ExecuteScalar();
            if (result != DBNull.Value && result != null)
            {
                nuevoID = Convert.ToInt32(result);
            }

            conexion.mtdCerrarConexion();

            return nuevoID;
        }

        public void mtdAgregarInspectorAOperativo(clsOperativo_CE operativoInspector)
        {
            comando.Connection = conexion.mtdAbrirConexion();
            comando.CommandText = "ups_I_agregarInspectorAOperativo";
            comando.CommandType = CommandType.StoredProcedure;

            comando.Parameters.Clear();
            comando.Parameters.AddWithValue("@id_Operativo", operativoInspector.IdOperativo);
            comando.Parameters.AddWithValue("@id_inspector", operativoInspector.IdInspector);
            comando.Parameters.AddWithValue("@Rol", operativoInspector.Rol ?? "Participante");

            if (operativoInspector.HorasTrabajadas.HasValue)
                comando.Parameters.AddWithValue("@Horas_Trabajadas", operativoInspector.HorasTrabajadas.Value);
            else
                comando.Parameters.AddWithValue("@Horas_Trabajadas", DBNull.Value);

            comando.ExecuteNonQuery();
            conexion.mtdCerrarConexion();
        }
    }
}
