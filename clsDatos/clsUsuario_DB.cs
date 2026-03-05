using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using clsEntidad;
using System.IO;

namespace clsDatos
{
    public class clsUsuario_DB
    {
        private clsConexion conexion = new clsConexion();
        private SqlCommand comando = new SqlCommand();
        private SqlDataReader leer;
        private DataTable tabla = new DataTable();
        public DataTable mtdListaUsuarios()
        {
            tabla = new DataTable();
            comando.Connection = conexion.mtdAbrirConexion();
            comando.CommandText = "ups_S_ListarTodosLosUsuarios";
            comando.CommandType = CommandType.StoredProcedure;

            comando.Parameters.Clear();

            leer = comando.ExecuteReader();
            tabla.Load(leer);

            conexion.mtdCerrarConexion();
            return tabla;
        }

        public DataTable mtdAutenticarUsuario(string usuario, string password)
        {
            tabla = new DataTable();
            comando.Connection = conexion.mtdAbrirConexion();
            comando.CommandText = "usp_AutenticarUsuario";
            comando.CommandType = CommandType.StoredProcedure;

            comando.Parameters.Clear();


            comando.Parameters.AddWithValue("@Usuario", usuario);
            comando.Parameters.AddWithValue("@Password", password);

            leer = comando.ExecuteReader();
            tabla.Load(leer);

            conexion.mtdCerrarConexion();

            return tabla;
        }

        public void mtdAgregarUsuarioSQL(clsUsuario_CE o)
        {
            try
            {
                comando.Connection = conexion.mtdAbrirConexion();
                comando.CommandText = "ups_I_agregarUsuarioPrograma";
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Clear();

                comando.Parameters.AddWithValue("@id_inspector", o.id_inspector);
                comando.Parameters.AddWithValue("@VigenciaLicencia", o.VigenciaLicencia);
                comando.Parameters.AddWithValue("@Usuario", o.Usuario);
                comando.Parameters.AddWithValue("@Password", o.Password);
                comando.Parameters.AddWithValue("@Cargo", o.Cargo);
                comando.Parameters.AddWithValue("@Correo", o.Correo);
                comando.Parameters.AddWithValue("@Estado", o.Estado);

                comando.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al agregar usuario: " + ex.Message);
            }
            finally
            {
                conexion.mtdCerrarConexion();
            }
        }
        public void mtdModificarUsuarioSQl(clsUsuario_CE o)
        {
            try
            {
                comando.Connection = conexion.mtdAbrirConexion();
                comando.CommandText = "usp_U_ModificarUsuarioPrograma";
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Clear();

                comando.Parameters.AddWithValue("@id_User", o.id_User);
                comando.Parameters.AddWithValue("@id_inspector", o.id_inspector);
                comando.Parameters.AddWithValue("@VigenciaLicencia", o.VigenciaLicencia);
                comando.Parameters.AddWithValue("@Usuario", o.Usuario);
                comando.Parameters.AddWithValue("@Password", o.Password);
                comando.Parameters.AddWithValue("@Cargo", o.Cargo);
                comando.Parameters.AddWithValue("@Correo", o.Correo);
                comando.Parameters.AddWithValue("@Estado", o.Estado);

                comando.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al modificar usuario: " + ex.Message);
            }
            finally
            {
                conexion.mtdCerrarConexion();
            }

        }
        public DataTable mtdObtenerUsuarioPorNombre(string usuario)
        {
            DataTable tabla = new DataTable();
            comando.Connection = conexion.mtdAbrirConexion();
            comando.CommandText = "usp_S_ObtenerUsuarioPorUsuario";
            comando.CommandType = CommandType.StoredProcedure;

            comando.Parameters.Clear();
            comando.Parameters.AddWithValue("@Usuario", usuario);

            leer = comando.ExecuteReader();
            tabla.Load(leer);
            conexion.mtdCerrarConexion();

            return tabla;
        }

        public bool ExisteUsuarioPorInspectorID(int idInspector)
        {
            bool existe = false;
            string consulta = "SELECT COUNT(*) FROM tbUsuariosPrograma WHERE id_inspector = @idInspector";

            using (SqlCommand cmd = new SqlCommand(consulta, conexion.mtdAbrirConexion()))
            {
                cmd.Parameters.AddWithValue("@idInspector", idInspector);

                int count = (int)cmd.ExecuteScalar();
                existe = count > 0;

                conexion.mtdCerrarConexion();
            }

            return existe;
        }
        public int BuscarIDPorDNI(string dni)
        {
            int id = -1;
            var conn = conexion.mtdAbrirConexion(); // Devuelve SqlConnection abierta
            try
            {
                string query = "SELECT id_inspector FROM tbInspectores WHERE dni = @dni";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@dni", dni);
                    object result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        id = Convert.ToInt32(result);
                    }
                }
            }
            finally
            {
                conexion.mtdCerrarConexion();
            }
            return id;
        }

        public string ObtenerCargoPorInspectorID(int idInspector)
        {
            string cargo = "";
            var conn = conexion.mtdAbrirConexion();
            try
            {
                string query = "SELECT categoria FROM tbInspectores WHERE id_inspector = @idInspector";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@idInspector", idInspector);
                    object result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        cargo = result.ToString();
                    }
                }
            }
            finally
            {
                conexion.mtdCerrarConexion();
            }
            return cargo;
        }
        public bool ExisteCorreo(string correo)
        {
            bool existe = false;
            string query = "SELECT COUNT(*) FROM tbUsuariosPrograma WHERE Correo = @correo";

            using (SqlCommand cmd = new SqlCommand(query, conexion.mtdAbrirConexion()))
            {
                cmd.Parameters.AddWithValue("@correo", correo);
                int count = (int)cmd.ExecuteScalar();
                existe = count > 0;
                conexion.mtdCerrarConexion();
            }

            return existe;
        }
        public clsUsuario_CE ObtenerUsuarioPorId(int idUser)
        {
            clsUsuario_CE usuario = null;
            try
            {
                var conn = conexion.mtdAbrirConexion();
                using (SqlCommand cmd = new SqlCommand("usp_S_ObtenerUsuarioPorId", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id_User", idUser);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            usuario = new clsUsuario_CE()
                            {
                                id_User = Convert.ToInt32(reader["id_User"]),
                                id_inspector = Convert.ToInt32(reader["id_inspector"]),
                                VigenciaLicencia = reader["VigenciaLicencia"].ToString(),
                                Usuario = reader["Usuario"].ToString(),
                                Password = reader["Password"].ToString(),
                                Cargo = reader["Cargo"].ToString(),
                                Correo = reader["Correo"].ToString(),
                                Estado = reader["Estado"].ToString()
                            };
                        }
                    }
                }
                conexion.mtdCerrarConexion();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener usuario por ID: " + ex.Message);
            }

            return usuario;
        }
    }


   
        
    }


 


