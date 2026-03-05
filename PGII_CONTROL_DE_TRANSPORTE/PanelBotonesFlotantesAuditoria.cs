using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PGII_CONTROL_DE_TRANSPORTE.Auditoria;
using PGII_CONTROL_DE_TRANSPORTE.Estadistica;
using PGII_CONTROL_DE_TRANSPORTE.FrmInspector;

namespace PGII_CONTROL_DE_TRANSPORTE
{
    public partial class PanelBotonesFlotantesAuditoria : UserControl
    {
        public PanelBotonesFlotantesAuditoria()
        {
            InitializeComponent();
            this.btnOpcion1.Click += btnOpcion1_Click;
            this.btnOpcion2.Click += btnOpcion2_Click;
        }

        private void PanelBotonesFlotantesAuditoria_Load(object sender, EventArgs e)
        {

        }


        // Eventos públicos para que los forms puedan asignar acciones (opcional, si quieres personalizar desde cada form)
        public event EventHandler BotonOpcion1Click;
        public event EventHandler BotonOpcion2Click;

        private void btnOpcion1_Click(object sender, EventArgs e)
        {
            // Abre FrmEstadisticaOperativos y cierra el form actual
            var frmOperativosins = new FrmAuditoriaInspectores();
            if (this.Parent is Form parentForm) // Verifica si el UserControl está en un Form
            {
                //parentForm.Hide(); // Cierra el formulario actual
                frmOperativosins.ShowDialog(); // Abre el nuevo formulario
            }
            // Dispara el evento por si necesitas más lógica externa
            BotonOpcion1Click?.Invoke(this, e);
        }

        private void btnOpcion2_Click(object sender, EventArgs e)
        {
            // Abre FrmEstadisticaMultas y cierra el form actual
            var frmMultasaudi = new FrmAuditoriaMultas();
            if (this.Parent is Form parentForm)
            {
                //parentForm.Hide();
                frmMultasaudi.ShowDialog();
            }
            BotonOpcion2Click?.Invoke(this, e);
        }
    }
}
