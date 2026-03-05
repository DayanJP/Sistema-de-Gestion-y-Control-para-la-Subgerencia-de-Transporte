using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using clsEntidad;


namespace clsEntidad
{
    public class clsVehiculo_CE
    {
        public int Id { get; set; }
        public string Placa { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public int AnioRegistro { get; set; }
        public string UsoVehicular { get; set; }
        public string Propietario { get; set; }
        public string VIN { get; set; }
        public DateTime FechaRegistro { get; set; }
        public string Color { get; set; }
        public int NumeroAsientos { get; set; }
        public string ConductorAsignado { get; set; }
        public string Estado { get; set; }
        public DateTime FechaVencimientoSOAT { get; set; }
    }
}
