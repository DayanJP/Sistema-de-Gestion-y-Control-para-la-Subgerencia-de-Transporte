using System;
using System.Data;
using System.Data.SqlClient;
using clsEntidad;

namespace clsDatos
{
    public class clsConductor_DB
    {
        private clsConexion conexion = new clsConexion();
        private SqlCommand comando = new SqlCommand();
        private SqlDataReader leer;
        private DataTable tabla = new DataTable();

        public DataTable mtdListarConductores()
        {
            tabla = new DataTable();
            comando.Connection = conexion.mtdAbrirConexion();
            comando.CommandText = "ups_S_ListarTodosLosConductores";
            comando.CommandType = CommandType.StoredProcedure;

            leer = comando.ExecuteReader();
            tabla.Load(leer);

            conexion.mtdCerrarConexion();
            return tabla;
        }

        public void mtdInsertarConductor(clsConductor_CE conductor)
        {
            comando.Connection = conexion.mtdAbrirConexion();
            comando.CommandText = "ups_I_agregarConductor";
            comando.CommandType = CommandType.StoredProcedure;

            comando.Parameters.Clear(); // Limpiar parámetros anteriores

            comando.Parameters.AddWithValue("@dni", conductor.Dni);
            comando.Parameters.AddWithValue("@Codigo", conductor.Codigo);
            comando.Parameters.AddWithValue("@nombre", conductor.Nombre);
            comando.Parameters.AddWithValue("@Apellido", conductor.Apellido);
            comando.Parameters.AddWithValue("@VigenciaLicencia", conductor.VigenciaLicencia);
            comando.Parameters.AddWithValue("@TipoLicencia", conductor.TipoLicencia);
            comando.Parameters.AddWithValue("@estado", conductor.Estado); // <-- NUEVO

            comando.ExecuteNonQuery();
            comando.Parameters.Clear();
            conexion.mtdCerrarConexion();
        }

        public void mtdActualizarConductor(clsConductor_CE conductor)
        {
            comando.Connection = conexion.mtdAbrirConexion();
            comando.CommandText = "usp_U_ModificarConductor";
            comando.CommandType = CommandType.StoredProcedure;

            comando.Parameters.Clear();

            comando.Parameters.AddWithValue("@id_Conductor", conductor.IdConductor);
            comando.Parameters.AddWithValue("@dni", conductor.Dni);
            comando.Parameters.AddWithValue("@Codigo", conductor.Codigo);
            comando.Parameters.AddWithValue("@nombre", conductor.Nombre);
            comando.Parameters.AddWithValue("@Apellido", conductor.Apellido);
            comando.Parameters.AddWithValue("@VigenciaLicencia", conductor.VigenciaLicencia);
            comando.Parameters.AddWithValue("@TipoLicencia", conductor.TipoLicencia);
            comando.Parameters.AddWithValue("@estado", conductor.Estado); // <-- NUEVO

            comando.ExecuteNonQuery();
            comando.Parameters.Clear();
            conexion.mtdCerrarConexion();
        }

        public clsConductor_CE mtdBuscarConductorPorDNI(string dni)
        {
            clsConductor_CE conductor = null;
            comando.Connection = conexion.mtdAbrirConexion();
            comando.CommandText = "ups_S_BuscarConductorPorDNI";
            comando.CommandType = CommandType.StoredProcedure;
                
            comando.Parameters.Clear();
            comando.Parameters.AddWithValue("@dni", dni);

            leer = comando.ExecuteReader();
            if (leer.Read())
            {
                conductor = new clsConductor_CE
                {
                    IdConductor = Convert.ToInt32(leer["id_Conductor"]),
                    Dni = leer["dni"].ToString(),
                    Codigo = leer["Codigo"].ToString(),
                    Nombre = leer["nombre"].ToString(),
                    Apellido = leer["Apellido"].ToString(),
                    VigenciaLicencia = Convert.ToDateTime(leer["VigenciaLicencia"]),
                    TipoLicencia = leer["TipoLicencia"].ToString(),
                    Estado = Convert.ToInt32(leer["estado"]) // <-- NUEVO
                };
            }

            leer.Close();
            conexion.mtdCerrarConexion();
            return conductor;
        }
        public DataTable ObtenerConductorPorDNI(string dni)
        {
            DataTable tabla = new DataTable();
            try
            {
                using (SqlCommand cmd = new SqlCommand("SELECT id_conductor, nombre FROM tbConductores WHERE dni = @dni", conexion.mtdAbrirConexion()))
                {
                    cmd.Parameters.AddWithValue("@dni", dni);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        tabla.Load(reader);
                    }
                }
            }
            finally
            {
                conexion.mtdCerrarConexion();
            }
            return tabla;
        }

        public DataTable ObtenerConductorPorID(int idConductor)
        {
            DataTable tabla = new DataTable();
            try
            {
                using (SqlCommand cmd = new SqlCommand("SELECT dni, nombre FROM tbConductores WHERE id_conductor = @id", conexion.mtdAbrirConexion()))
                {
                    cmd.Parameters.AddWithValue("@id", idConductor);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        tabla.Load(reader);
                    }
                }
            }
            finally
            {
                conexion.mtdCerrarConexion();
            }
            return tabla;
        }
    }
}
