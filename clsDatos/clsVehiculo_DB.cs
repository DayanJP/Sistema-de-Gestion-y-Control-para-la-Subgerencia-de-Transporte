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
    public class clsVehiculo_DB
    {
        private clsConexion conexion = new clsConexion();

        public void AgregarVehiculo(clsVehiculo_CE vehiculo)
        {
            SqlConnection cn = conexion.mtdAbrirConexion();
            SqlCommand cmd = new SqlCommand("ups_I_agregarVehiculo", cn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@placa", vehiculo.Placa);
            cmd.Parameters.AddWithValue("@marca", vehiculo.Marca);
            cmd.Parameters.AddWithValue("@modelo", vehiculo.Modelo);
            cmd.Parameters.AddWithValue("@anio_registro", vehiculo.AnioRegistro);
            cmd.Parameters.AddWithValue("@uso_vehicular", vehiculo.UsoVehicular);
            cmd.Parameters.AddWithValue("@propietario", vehiculo.Propietario);
            cmd.Parameters.AddWithValue("@vin", vehiculo.VIN);
            cmd.Parameters.AddWithValue("@fecha_registro", vehiculo.FechaRegistro);
            cmd.Parameters.AddWithValue("@color", vehiculo.Color);
            cmd.Parameters.AddWithValue("@numero_asientos", vehiculo.NumeroAsientos);
            cmd.Parameters.AddWithValue("@conductor_asignado", vehiculo.ConductorAsignado);
            cmd.Parameters.AddWithValue("@estado", vehiculo.Estado);
            cmd.Parameters.AddWithValue("@fecha_vencimiento_soat", vehiculo.FechaVencimientoSOAT);

            cmd.ExecuteNonQuery();
            conexion.mtdCerrarConexion();
        }

        public DataTable ListarVehiculos()
        {
            SqlConnection cn = conexion.mtdAbrirConexion();
            SqlCommand cmd = new SqlCommand("ups_S_ListarTodosLosVehiculos", cn);
            cmd.CommandType = CommandType.StoredProcedure;

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            conexion.mtdCerrarConexion();
            return dt;
        }

        public DataTable BuscarVehiculos(string estado, string placa)
        {
            SqlConnection cn = conexion.mtdAbrirConexion();
            SqlCommand cmd = new SqlCommand("ups_S_BuscarVehiculos", cn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@estado", string.IsNullOrEmpty(estado) ? (object)DBNull.Value : estado);
            cmd.Parameters.AddWithValue("@placa", string.IsNullOrEmpty(placa) ? (object)DBNull.Value : placa);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            conexion.mtdCerrarConexion();
            return dt;
        }

        public int ObtenerSiguienteID()
        {
            SqlConnection cn = conexion.mtdAbrirConexion();
            SqlCommand cmd = new SqlCommand("SELECT ISNULL(MAX(id), 0) + 1 FROM tbVehiculos", cn);
            int siguienteID = Convert.ToInt32(cmd.ExecuteScalar());
            conexion.mtdCerrarConexion();
            return siguienteID;
        }


        public void EditarVehiculo(clsVehiculo_CE vehiculo)
        {
            SqlConnection cn = conexion.mtdAbrirConexion();
            SqlCommand cmd = new SqlCommand("usp_U_ModificarVehiculo", cn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@id", vehiculo.Id);
            cmd.Parameters.AddWithValue("@placa", vehiculo.Placa);
            cmd.Parameters.AddWithValue("@marca", vehiculo.Marca);
            cmd.Parameters.AddWithValue("@modelo", vehiculo.Modelo);
            cmd.Parameters.AddWithValue("@anio_registro", vehiculo.AnioRegistro);
            cmd.Parameters.AddWithValue("@uso_vehicular", vehiculo.UsoVehicular);
            cmd.Parameters.AddWithValue("@propietario", vehiculo.Propietario);
            cmd.Parameters.AddWithValue("@vin", vehiculo.VIN);
            cmd.Parameters.AddWithValue("@fecha_registro", vehiculo.FechaRegistro);
            cmd.Parameters.AddWithValue("@color", vehiculo.Color);
            cmd.Parameters.AddWithValue("@numero_asientos", vehiculo.NumeroAsientos);
            cmd.Parameters.AddWithValue("@conductor_asignado", vehiculo.ConductorAsignado);
            cmd.Parameters.AddWithValue("@estado", vehiculo.Estado);
            cmd.Parameters.AddWithValue("@fecha_vencimiento_soat", vehiculo.FechaVencimientoSOAT);

            cmd.ExecuteNonQuery();
            conexion.mtdCerrarConexion();
        }
    }
}
