using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PGII_CONTROL_DE_TRANSPORTE.Estadistica;

namespace PGII_CONTROL_DE_TRANSPORTE
{
    public partial class PanelBotonesFlotantes : UserControl
    {
        public PanelBotonesFlotantes()
        {

            InitializeComponent();
            this.btnOpcion1.Click += (s, e) =>
            {
                BotonOpcion1Click?.Invoke(this, e);
                btnOpcion1_Click(s, e);
            };

            this.btnOpcion2.Click += (s, e) =>
            {
                BotonOpcion2Click?.Invoke(this, e);
                btnOpcion2_Click(s, e);
            };

        }

        private void PanelBotonesFlotantes_Load(object sender, EventArgs e)
        {

        }
        private static FrmEstadisitcaMultas _instance;

        public static FrmEstadisitcaMultas GetInstance()
        {
            if (_instance == null || _instance.IsDisposed)
            {
                _instance = new FrmEstadisitcaMultas();
            }
            return _instance;
        }

        // Eventos públicos para que los forms puedan asignar acciones (opcional, si quieres personalizar desde cada form)
        public event EventHandler BotonOpcion1Click;
        public event EventHandler BotonOpcion2Click;

        private void btnOpcion1_Click(object sender, EventArgs e)
        {

            // Verificar si el formulario ya está abierto
            var formularioExistente = Application.OpenForms.OfType<FrmEstadisticaOperativos>().FirstOrDefault();
            FrmEstadisticaOperativos frmEstadisticaOpe = formularioExistente ?? new FrmEstadisticaOperativos();

            if (frmEstadisticaOpe.IsDisposed)
            {
                frmEstadisticaOpe = new FrmEstadisticaOperativos();
            }

            if (!frmEstadisticaOpe.Visible)
            {
                frmEstadisticaOpe.Show();
            }
            else
            {
                frmEstadisticaOpe.BringToFront();
                frmEstadisticaOpe.Activate(); // <- también aquí
            }

            BotonOpcion1Click?.Invoke(this, e);
        }
        

        private void btnOpcion2_Click(object sender, EventArgs e)
        {
            // Usar el método GetInstance en lugar de crear nueva instancia directamente
            FrmEstadisitcaMultas frmEstamul = FrmEstadisitcaMultas.GetInstance();

            // Si está cerrado, se crea en el método GetInstance()
            if (!frmEstamul.Visible)
            {
                frmEstamul.Show();
            }
            else
            {
                frmEstamul.BringToFront();
                frmEstamul.Activate(); // Para asegurar el foco
            }

            BotonOpcion2Click?.Invoke(this, e);
        }
    }
}
