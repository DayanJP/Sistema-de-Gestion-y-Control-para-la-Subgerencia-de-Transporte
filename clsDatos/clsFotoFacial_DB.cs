using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace clsDatos
{
    public class clsFotoFacial_DB
    {
        private clsConexion conexion = new clsConexion();
        private SqlCommand comando = new SqlCommand();

        public void GuardarFoto(int idUsuario, byte[] foto)
        {
            comando.Connection = conexion.mtdAbrirConexion();

            // Verificar si ya existe una foto para este usuario
            comando.CommandText = "SELECT COUNT(*) FROM FotosFaciales WHERE IdUsuario = @id";
            comando.CommandType = CommandType.Text;

            comando.Parameters.Clear();
            comando.Parameters.AddWithValue("@id", idUsuario);

            int existe = (int)comando.ExecuteScalar();

            if (existe > 0)
            {
                // Actualiza foto existente
                comando.CommandText = "UPDATE FotosFaciales SET Foto = @foto WHERE IdUsuario = @id";
            }
            else
            {
                // Inserta nueva foto
                comando.CommandText = "INSERT INTO FotosFaciales (IdUsuario, Foto) VALUES (@id, @foto)";
            }

            comando.CommandType = CommandType.Text;
            comando.Parameters.AddWithValue("@foto", foto);

            comando.ExecuteNonQuery();
            comando.Parameters.Clear();

            conexion.mtdCerrarConexion();
        }

        public List<Tuple<int, byte[]>> ObtenerFotos()
        {
            List<Tuple<int, byte[]>> fotos = new List<Tuple<int, byte[]>>();

            try
            {
                SqlCommand cmd = new SqlCommand("usp_ObtenerFotosFaciales", conexion.mtdAbrirConexion());
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    int idUsuario = reader.GetInt32(0);
                    byte[] foto = (byte[])reader["Foto"];
                    fotos.Add(Tuple.Create(idUsuario, foto));
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener fotos: " + ex.Message);
            }
            finally
            {
                conexion.mtdCerrarConexion();
            }

            return fotos;
        }

        public bool EliminarFotosPorUsuario(int idUsuario)
        {
            using (SqlConnection con = conexion.mtdAbrirConexion())
            using (SqlCommand cmd = new SqlCommand("usp_EliminarFotosFacialesPorIdUsuario", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);

                try
                {
                    int filasAfectadas = cmd.ExecuteNonQuery();
                    return filasAfectadas > 0;
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al eliminar fotos por usuario: " + ex.Message);
                }
                finally
                {
                    conexion.mtdCerrarConexion();
                }
            }
        }
    }
}
