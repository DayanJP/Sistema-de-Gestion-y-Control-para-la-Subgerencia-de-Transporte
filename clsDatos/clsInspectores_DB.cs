using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using clsEntidad;
using System.Linq.Expressions;

namespace clsDatos
{
    public class clsInspectores_DB
    {
        private clsConexion conexion = new clsConexion();
        private SqlCommand comando = new SqlCommand();
        private SqlDataReader leer;
        private DataTable tabla = new DataTable();

        public DataTable mtdListarInspectores()
        {
            tabla = new DataTable();
            comando.Connection = conexion.mtdAbrirConexion();
            comando.CommandText = "ups_S_ListarTodosLosInspectores";
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Clear();

            leer = comando.ExecuteReader();
            tabla.Load(leer);

            conexion.mtdCerrarConexion();
            return tabla;
        }

        public void mtdAgregarInspectoresSQL(clsInspectores_CE inspectores)
        {
            try
            {
                comando.Connection = conexion.mtdAbrirConexion();
                comando.CommandText = "ups_I_agregarInspector";
                comando.CommandType = CommandType.StoredProcedure;

                // Limpiar parámetros anteriores por si acaso
                comando.Parameters.Clear();

                // Agregar parámetros con los valores del objeto 'inspectores'
                comando.Parameters.AddWithValue("@nom", inspectores.nombre);
                comando.Parameters.AddWithValue("@Ape", inspectores.Apellido);
                comando.Parameters.AddWithValue("@dni", inspectores.dni);
                comando.Parameters.AddWithValue("@fecha_in", inspectores.fecha_in);
                comando.Parameters.AddWithValue("@fecha_fin", inspectores.fecha_fin);
                comando.Parameters.AddWithValue("@cat", inspectores.categoria);
                comando.Parameters.AddWithValue("@ruc", inspectores.ruc);

                comando.Parameters.AddWithValue("@Estado", inspectores.Estado);

                comando.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                // Aquí podrías loguear o manejar la excepción según convenga
                throw new Exception("Error al insertar inspector: " + ex.Message);
            }
            finally
            {
                conexion.mtdCerrarConexion();
            }
        }

        public void mtdModificarInspectoresSQl(clsInspectores_CE inspectores)
        {
            try
            {
                comando.Connection = conexion.mtdAbrirConexion();
                comando.CommandText = "usp_U_ModificarInspector";
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Clear();

                comando.Parameters.AddWithValue("@id_inspector", inspectores.id_inspector);
                comando.Parameters.AddWithValue("@nom", inspectores.nombre);
                comando.Parameters.AddWithValue("@Ape", inspectores.Apellido);
                comando.Parameters.AddWithValue("@dni", inspectores.dni);
                comando.Parameters.AddWithValue("@fecha_in", inspectores.fecha_in);
                comando.Parameters.AddWithValue("@fecha_fin", inspectores.fecha_fin);
                comando.Parameters.AddWithValue("@cat", inspectores.categoria);
                comando.Parameters.AddWithValue("@ruc", inspectores.ruc);
                comando.Parameters.AddWithValue("@Estado", inspectores.Estado);

                comando.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al actualizar inspector: " + ex.Message);
            }
            finally
            {
                conexion.mtdCerrarConexion();

            }
        }
        //Auditoria
        public int ObtenerUltimoIdInspector()
        {
            using (SqlCommand comando = new SqlCommand("SELECT IDENT_CURRENT('tbInspectores')", conexion.mtdAbrirConexion()))
            {
                object result = comando.ExecuteScalar();
                conexion.mtdCerrarConexion();
                return Convert.ToInt32(result);
            }
        }

        public DataTable mtdBuscarInspectoresPorIdONombre(string filtro)
        {
            DataTable tabla = new DataTable();
            try
            {
                comando.Connection = conexion.mtdAbrirConexion();
                comando.CommandText = "ups_S_BuscarInspectoresPorIdONombre";
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Clear();
                comando.Parameters.AddWithValue("@filtro", filtro);

                SqlDataReader leer = comando.ExecuteReader();
                tabla.Load(leer);
            }
            finally
            {
                conexion.mtdCerrarConexion();
            }
            return tabla;
        }
        public bool ExisteRUC(string ruc)
        {
            string query = "SELECT COUNT(*) FROM tbInspectores WHERE ruc = @ruc";
            using (SqlCommand cmd = new SqlCommand(query, conexion.mtdAbrirConexion()))
            {
                cmd.Parameters.AddWithValue("@ruc", ruc);
                int count = (int)cmd.ExecuteScalar();
                conexion.mtdCerrarConexion();
                return count > 0;
            }
        }
        public bool ExisteDNI(string dni)
        {
            string query = "SELECT COUNT(*) FROM tbInspectores WHERE dni = @dni";
            using (SqlCommand cmd = new SqlCommand(query, conexion.mtdAbrirConexion()))
            {
                cmd.Parameters.AddWithValue("@dni", dni);
                int count = (int)cmd.ExecuteScalar();
                conexion.mtdCerrarConexion();
                return count > 0;
            }
        }
        public bool ExisteRUCParaOtroInspector(string ruc, int idInspector)
        {
            string query = "SELECT COUNT(*) FROM tbInspectores WHERE ruc = @ruc AND id_inspector <> @id";
            using (SqlCommand cmd = new SqlCommand(query, conexion.mtdAbrirConexion()))
            {
                cmd.Parameters.AddWithValue("@ruc", ruc);
                cmd.Parameters.AddWithValue("@id", idInspector);
                int count = (int)cmd.ExecuteScalar();
                conexion.mtdCerrarConexion();
                return count > 0;
            }
        }
        public bool ExisteDNIParaOtroInspector(string dni, int idInspector)
        {
            string query = "SELECT COUNT(*) FROM tbInspectores WHERE dni = @dni AND id_inspector <> @id";
            using (SqlCommand cmd = new SqlCommand(query, conexion.mtdAbrirConexion()))
            {
                cmd.Parameters.AddWithValue("@dni", dni);
                cmd.Parameters.AddWithValue("@id", idInspector);
                int count = (int)cmd.ExecuteScalar();
                conexion.mtdCerrarConexion();
                return count > 0;
            }
        }

        public clsInspectores_CE mtdBuscarInspectorPorDNI(string dni)
        {
            clsInspectores_CE inspector = null;

            comando.Connection = conexion.mtdAbrirConexion();
            comando.CommandText = "ups_S_BuscarInspectorPorDNI";
            comando.CommandType = CommandType.StoredProcedure;

            comando.Parameters.Clear();
            comando.Parameters.AddWithValue("@dni", dni);

            leer = comando.ExecuteReader();
            if (leer.Read())
            {
                inspector = new clsInspectores_CE
                {
                    id_inspector = Convert.ToInt32(leer["id_inspector"]),
                    nombre = leer["nombre"].ToString(),
                    Apellido = leer["Apellido"].ToString(),
                    dni = leer["dni"].ToString(),
                    fecha_in = (DateTime)leer["fecha_in"],
                    fecha_fin = (DateTime)leer["fecha_fin"],
                    categoria = leer["categoria"].ToString(),
                    ruc = leer["ruc"].ToString(),
                    Estado = leer["Estado"].ToString()
                };
            }

            leer.Close();
            conexion.mtdCerrarConexion();
            return inspector;
        }

        public DataTable ObtenerInspectorPorDNI(string dni)
        {
            DataTable tabla = new DataTable();
            try
            {
                using (SqlCommand cmd = new SqlCommand("SELECT id_inspector, nombre FROM tbInspectores WHERE dni = @dni", conexion.mtdAbrirConexion()))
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
        }    public DataTable ObtenerInspectorPorID(int idInspector)
        {
            DataTable tabla = new DataTable();
            try
            {
                using (SqlCommand cmd = new SqlCommand("SELECT nombre, dni FROM tbInspectores WHERE id_inspector = @id", conexion.mtdAbrirConexion()))
                {
                    cmd.Parameters.AddWithValue("@id", idInspector);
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


