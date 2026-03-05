using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace clsEntidad
{
    namespace clsEntidad
    {
        public class clsReporte_CE
        {
            public int Id_Reporte { get; set; }               // id_Reporte
            public DateTime Fecha { get; set; }               // Fecha
            public TimeSpan Hora { get; set; }                // Hora
            public string Ubicacion { get; set; }             // Ubicacion
            public string Descripcion { get; set; }           // Descripcion

            
            public int Id_Inspector { get; set; }             // id_inspector (ahora opcional)
            public int Id_Vehiculo { get; set; }              // id_vehiculo (ahora opcional)

            public string DNI_Inspector { get; set; }         // dni_inspector 
            public string Placa_Vehiculo { get; set; }        // placa_vehiculo 

            public string Foto_Video { get; set; }            // foto_video (nullable)
            public string Estado_Revision { get; set; }       // estado_revision

            // Constructor para inicializar valores por defecto
            public clsReporte_CE()
            {
                Estado_Revision = "PENDIENTE"; // Valor por defecto
            }
        }
    }
}
