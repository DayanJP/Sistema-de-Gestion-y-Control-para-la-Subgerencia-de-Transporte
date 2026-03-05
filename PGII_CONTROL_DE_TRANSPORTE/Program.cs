using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using PGII_CONTROL_DE_TRANSPORTE.Estadistica;
using PGII_CONTROL_DE_TRANSPORTE.FrmInspector;
using PGII_CONTROL_DE_TRANSPORTE.FrmMulta;
using PGII_CONTROL_DE_TRANSPORTE.FrmUsuarios;
using PGII_CONTROL_DE_TRANSPORTE.Vehiculos;

namespace PGII_CONTROL_DE_TRANSPORTE
{
    internal static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Application.Run(new FrmAcceso());

            //Application.Run(new FrmEstadisitcaMultas());
            //Application.Run(new FrmAuditoriaMultas());
        }
    }
}
