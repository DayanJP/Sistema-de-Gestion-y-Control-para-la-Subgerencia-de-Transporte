using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PGII_CONTROL_DE_TRANSPORTE.Estadistica
{
    public partial class FrmEstadistica : Form
    {
        public FrmEstadistica()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FrmEstadisitcaMultas frm = new FrmEstadisitcaMultas();
            this.Hide();
            frm.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
          FrmEstadisticaOperativos frm = new FrmEstadisticaOperativos();
            this.Hide();
            frm.ShowDialog();
        }

        private void button2_MouseEnter(object sender, EventArgs e)
        {
            btnOperativos.BackColor = System.Drawing.Color.FromArgb(34, 49, 72);
            btnOperativos.ForeColor = System.Drawing.Color.White;
        }

        private void button2_MouseLeave(object sender, EventArgs e)
        {
            btnOperativos.BackColor = System.Drawing.Color.FromArgb(210, 199, 184);
            btnOperativos.ForeColor = System.Drawing.Color.Black;

        }

        private void button1_MouseEnter(object sender, EventArgs e)
        {
            btnMultas.BackColor = System.Drawing.Color.FromArgb(34, 49, 72);
            btnMultas.ForeColor = System.Drawing.Color.White;
        }

        private void button1_MouseLeave(object sender, EventArgs e)
        {
            btnMultas.BackColor = System.Drawing.Color.FromArgb(210, 199, 184);
            btnMultas.ForeColor = System.Drawing.Color.Black;
        }

        private void FrmEstadistica_Load(object sender, EventArgs e)
        {
          
        }
    }
}
