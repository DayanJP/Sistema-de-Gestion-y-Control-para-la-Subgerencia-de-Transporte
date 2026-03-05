using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using clsNegocio;

namespace PGII_CONTROL_DE_TRANSPORTE.FrmOperativo
{
    public partial class FrmlistaInspectores : Form
    {
        public int InspectorID { get; private set; }
        public string InspectorCargo { get; private set; }

        clsInspectores_CN negocio = new clsInspectores_CN();
        public FrmlistaInspectores()
        {
            InitializeComponent();
        }

        private void FrmlistaInspectores_Load(object sender, EventArgs e)
        {
            dgvInspectores.DataSource = negocio.mtdObtenerInspectores();
            PersonalizarDataGridView(dgvInspectores);

        }

        // INTERFAZ DGV ------------- INICIO
        private void PersonalizarDataGridView(DataGridView dgv)
        {
            // Estilo general de filas (opcional para refuerzo)
            dgv.RowsDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(210, 199, 184);
            dgv.RowsDefaultCellStyle.SelectionForeColor = System.Drawing.Color.Black;

            // Paleta de colores
            Color azulOscuro = System.Drawing.Color.FromArgb(34, 49, 72);
            Color azulMedio = System.Drawing.Color.FromArgb(47, 72, 109);
            Color beigeClaro = System.Drawing.Color.FromArgb(243, 234, 224);
            Color beigeMedio = System.Drawing.Color.FromArgb(210, 199, 184);
            Color celesteGrisaceo = System.Drawing.Color.FromArgb(139, 160, 185);
            Color fondoSuave = System.Drawing.Color.FromArgb(225, 232, 240);

            // General
            dgv.BackgroundColor = beigeClaro;
            dgv.BorderStyle = BorderStyle.None;
            dgv.EnableHeadersVisualStyles = false;
            dgv.RowHeadersVisible = false;
            dgv.GridColor = beigeClaro;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToResizeRows = false;

            // Estilo cabecera
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = azulOscuro;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = azulMedio; // ← selección de cabecera
            dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;

            // Estilo celdas normales
            dgv.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(255, 250, 240);
            dgv.DefaultCellStyle.ForeColor = azulOscuro;
            dgv.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9);
            dgv.DefaultCellStyle.SelectionBackColor = azulMedio;
            dgv.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.Black;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.None;


        }

        private void dgvInspectores_DoubleClick(object sender, EventArgs e)
        {
         

        }

        private void dgvInspectores_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvInspectores.Rows[e.RowIndex];

                InspectorID = Convert.ToInt32(fila.Cells["id_inspector"].Value);
                InspectorCargo = fila.Cells["categoria"].Value.ToString();

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
    }
}
