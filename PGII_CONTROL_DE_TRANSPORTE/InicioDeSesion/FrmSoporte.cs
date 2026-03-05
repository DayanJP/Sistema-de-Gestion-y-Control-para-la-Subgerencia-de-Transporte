using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PGII_CONTROL_DE_TRANSPORTE
{
    public partial class FrmSoporte : Form
    {
        public FrmSoporte()
        {
            InitializeComponent();
        }

        private void FrmSoporte_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            pnltop.Dock = DockStyle.Top;
            CentrarPanel();
        }

        private void CentrarPanel()
        {
            panel1.Left = (this.ClientSize.Width - panel1.Width) / 2;
            panel1.Top = (this.ClientSize.Height - panel1.Height) / 2;
        }

        private void lblincio_Click(object sender, EventArgs e)
        {
            FrmAcceso frm = new FrmAcceso();
            this.Hide();
            frm.ShowDialog();
        }

        private void lblincio_MouseLeave(object sender, EventArgs e)
        {
            lblincio.ForeColor = Color.White;
        }

        private void lblincio_MouseEnter(object sender, EventArgs e)
        {
            lblincio.ForeColor = Color.FromArgb(68, 127, 145);
        }

        private void FrmSoporte_Resize(object sender, EventArgs e)
        {
            CentrarPanel();
        }

        private void FrmSoporte_Shown(object sender, EventArgs e)
        {
            CentrarPanel();
        }
    }
}
