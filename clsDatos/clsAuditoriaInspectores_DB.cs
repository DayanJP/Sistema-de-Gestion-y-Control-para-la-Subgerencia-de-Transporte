using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using clsEntidad;

namespace clsDatos
{
    public class clsAuditoriaInspectores_DB
    {
        private clsConexion conexion = new clsConexion();
        private SqlCommand comando = new SqlCommand();
        private SqlDataReader leer;
        private DataTable tabla = new DataTable();

        public void mtdInsertarAuditoria(clsAuditoriaInspectores_CE auditoria)
        {
            using (SqlCommand comando = new SqlCommand("usp_I_AgregarAuditoriaInspectores", conexion.mtdAbrirConexion()))
            {
                comando.CommandType = CommandType.StoredProcedure;
                comando.Parameters.AddWithValue("@id_usuario", auditoria.IdUsuario);
                comando.Parameters.AddWithValue("@id_inspector", auditoria.IdInspector);
                comando.Parameters.AddWithValue("@accion", auditoria.Accion);
                comando.Parameters.AddWithValue("@descripcion", auditoria.Descripcion ?? "");
                comando.ExecuteNonQuery();
            }
            conexion.mtdCerrarConexion();
        }

        public DataTable mtdListarAuditoria()
        {
            comando.Connection = conexion.mtdAbrirConexion();
            comando.CommandText = "USP_S_ListarAuditoriaInspectores";
            comando.CommandType = CommandType.StoredProcedure;

            leer = comando.ExecuteReader();
            tabla.Load(leer);

            conexion.mtdCerrarConexion();
            return tabla;
        }

    }
}
