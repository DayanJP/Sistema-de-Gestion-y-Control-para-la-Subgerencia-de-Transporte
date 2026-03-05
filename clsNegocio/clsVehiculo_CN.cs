using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using clsDatos;
using clsEntidad;

namespace clsNegocio
{
    public class clsVehiculo_CN
    {
        clsVehiculo_DB datos = new clsVehiculo_DB();

        // Insertar vehículo
        public void AgregarVehiculo(clsVehiculo_CE vehiculo)
        {
            datos.AgregarVehiculo(vehiculo);
        }

        // Editar vehículo
        public void EditarVehiculo(clsVehiculo_CE vehiculo)
        {
            datos.EditarVehiculo(vehiculo);
        }

        // Listar todos los vehículos
        public DataTable ListarVehiculos()
        {
            return datos.ListarVehiculos();
        }

        // Buscar vehículos por estado y/o placa
        public DataTable BuscarVehiculos(string estado, string placa)
        {
            return datos.BuscarVehiculos(estado, placa);
        }


        // Mostrar ID siguiente que será de la tabla
        public int ObtenerSiguienteID()
        {
            return datos.ObtenerSiguienteID();
        }

    }

}