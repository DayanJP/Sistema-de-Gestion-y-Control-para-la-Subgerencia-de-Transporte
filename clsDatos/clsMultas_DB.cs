using System;
using System.Data;
using System.Data.SqlClient;
using clsEntidad;

namespace clsDatos
{
    public class clsMultas_DB
    {
        private clsConexion conexion = new clsConexion();
        private SqlCommand comando = new SqlCommand();
        private SqlDataReader leer;
        private DataTable tabla = new DataTable();

        public DataTable mtdListarMultas()
        {
            tabla = new DataTable();
            comando.Connection = conexion.mtdAbrirConexion();
            comando.CommandText = "ups_S_ListarMultasSimple";
            comando.CommandType = CommandType.Text;

            leer = comando.ExecuteReader();
            tabla.Load(leer);

            conexion.mtdCerrarConexion();
            return tabla;
        }

        public void mtdInsertarMulta(clsMulta_CE m)
        {
            comando.Connection = conexion.mtdAbrirConexion();
            comando.CommandText = "ups_I_AgregarMulta";
            comando.CommandType = CommandType.StoredProcedure;

            comando.Parameters.Clear();

            if (m.IdConductor == 0)
                throw new ArgumentException("IdConductor no puede ser 0.");

            comando.Parameters.AddWithValue("@id_Conductor", m.IdConductor);
            comando.Parameters.AddWithValue("@codigo_Multa", m.CodigoMulta ?? (object)DBNull.Value);
            comando.Parameters.AddWithValue("@fecha_multa", m.FechaMulta);

            // Para valor_uit
            comando.Parameters.AddWithValue("@valor_uit", m.ValorUIT);

            comando.Parameters.AddWithValue("@Vehi_Deposito", m.VehiDeposito ?? (object)DBNull.Value);
            comando.Parameters.AddWithValue("@Estado_Multa", m.EstadoMulta ?? (object)DBNull.Value);
            comando.Parameters.AddWithValue("@Observaciones", m.Observaciones ?? (object)DBNull.Value);
            comando.Parameters.AddWithValue("@id_inspector", m.id_inspector);

            comando.ExecuteNonQuery();

            conexion.mtdCerrarConexion();
        }

        public void mtdActualizarMulta(clsMulta_CE m)
        {
            try
            {
                comando.Connection = conexion.mtdAbrirConexion();
                comando.CommandText = "usp_U_ModificarMultaSimple";
                comando.CommandType = CommandType.StoredProcedure;
                comando.Parameters.Clear();

                // Parámetros obligatorios (verifica que no sean null)
                comando.Parameters.AddWithValue("@id_Multas", m.IdMultas);
                comando.Parameters.AddWithValue("@id_Conductor", m.IdConductor);
                comando.Parameters.AddWithValue("@codigo_Multa", m.CodigoMulta ?? (object)DBNull.Value);
                comando.Parameters.AddWithValue("@fecha_multa", m.FechaMulta);
                comando.Parameters.AddWithValue("@valor_uit", m.ValorUIT ?? (object)DBNull.Value);
                comando.Parameters.AddWithValue("@Vehi_Deposito", m.VehiDeposito ?? (object)DBNull.Value);
                comando.Parameters.AddWithValue("@Estado_Multa", m.EstadoMulta ?? (object)DBNull.Value);
                comando.Parameters.AddWithValue("@Observaciones", m.Observaciones ?? (object)DBNull.Value);
                comando.Parameters.AddWithValue("@id_inspector", m.id_inspector);

                comando.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                // Manejo de errores, puedes lanzar o registrar el mensaje
                throw new Exception("Error al actualizar multa: " + ex.Message);
            }
            finally
            {
                comando.Parameters.Clear();
                conexion.mtdCerrarConexion();
            }
        }

        public void mtdEliminarMulta(int idMultas)
        {
            comando.Connection = conexion.mtdAbrirConexion();
            comando.CommandText = "DELETE FROM tbMultas WHERE id_Multas = @id_Multas";
            comando.CommandType = CommandType.Text;

            comando.Parameters.AddWithValue("@id_Multas", idMultas);

            comando.ExecuteNonQuery();
            comando.Parameters.Clear();
            conexion.mtdCerrarConexion();
        }

        // Auditoria
        public int ObtenerUltimoIdMulta()
        {
            int id = 0;
            using (SqlCommand cmd = new SqlCommand("SELECT MAX(id_Multas) FROM tbMultas", conexion.mtdAbrirConexion()))
            {
                id = Convert.ToInt32(cmd.ExecuteScalar());
            }
            conexion.mtdCerrarConexion();
            return id;
        }

        public clsMulta_CE mtdObtenerMultaPorId(int idMulta)
        {
            clsMulta_CE multa = null;

            try
            {
                comando.Connection = conexion.mtdAbrirConexion();
                comando.CommandText = "SELECT * FROM tbMultas WHERE id_Multas = @id_Multas";
                comando.CommandType = CommandType.Text;
                comando.Parameters.Clear();
                comando.Parameters.AddWithValue("@id_Multas", idMulta);

                SqlDataReader reader = comando.ExecuteReader();

                if (reader.Read())
                {
                    multa = new clsMulta_CE
                    {
                        IdMultas = Convert.ToInt32(reader["id_Multas"]),
                        IdConductor = Convert.ToInt32(reader["id_Conductor"]),
                        CodigoMulta = reader["codigo_Multa"].ToString(),
                        FechaMulta = Convert.ToDateTime(reader["fecha_multa"]),


                        VehiDeposito = reader["Vehi_Deposito"].ToString(),
                        EstadoMulta = reader["Estado_Multa"].ToString(),
                        Observaciones = reader["Observaciones"] as string,
                        id_inspector = Convert.ToInt32(reader["id_inspector"])
                    };
                }

                comando.Parameters.Clear();
                conexion.mtdCerrarConexion();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener los datos de la multa: " + ex.Message);
            }

            return multa;
        }

        public DataTable ObtenerConductorPorDNII(string dni)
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
    }
}
