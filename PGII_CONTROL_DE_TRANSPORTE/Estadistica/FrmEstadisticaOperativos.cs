using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using clsNegocio;

namespace PGII_CONTROL_DE_TRANSPORTE.Estadistica
{
    public partial class FrmEstadisticaOperativos : Form
    {
        clsEstadistica_CN negocio = new clsEstadistica_CN();
        
        public FrmEstadisticaOperativos()
        {
            InitializeComponent();
        }

        private void FrmEstadisticaOperativos_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            pnlInterfaz.Dock = DockStyle.Left;

            dtpFecha.Format = DateTimePickerFormat.Custom;
            dtpFecha.CustomFormat = "MM-yyyy";
            dtpFecha.ShowUpDown = true;


            dtpFechaAño.Format = DateTimePickerFormat.Custom;
            dtpFechaAño.CustomFormat = "yyyy";
            dtpFechaAño.ShowUpDown = true;


            this.reportViewer1.RefreshReport();
        }

        private void btnhoy_Click(object sender, EventArgs e)
        {
            CargarReporteOperativos("HOY");

        }

        private void btnMes_Click(object sender, EventArgs e)
        {
            int mes = dtpFecha.Value.Month;
            int anio = dtpFecha.Value.Year;

            CargarReporteOperativos("MES", mes, anio);
        }

        private void btnAño_Click(object sender, EventArgs e)
        {
            int anio = dtpFechaAño.Value.Year;
            CargarReporteOperativos("ANIO", null, anio);
        }

        private void btnRetroceder_Click(object sender, EventArgs e)
        {
            FrmEstadistica frm = new FrmEstadistica();
            frm.Hide();
            frm.Show();
        }

        private void CargarReporteOperativos(string tipoReporte, int? mes = null, int? anio = null)
        {
            reportViewer1.LocalReport.DataSources.Clear();

            DataTable dtDuracion = negocio.ObtenerDuracionPromedioOperativos(tipoReporte, mes, anio);
            DataTable dtCantidadPolicias = negocio.ObtenerCantidadPoliciasOperativos(tipoReporte, mes, anio);
            DataTable dtOperativosPorMotivo = negocio.ObtenerOperativosPorMotivo(tipoReporte, mes, anio);
            DataTable dtOperativosPorInspector = negocio.ObtenerOperativosPorInspector(tipoReporte, mes, anio);

            if (dtDuracion.Rows.Count == 0 &&
                dtCantidadPolicias.Rows.Count == 0 &&
                dtOperativosPorMotivo.Rows.Count == 0 &&
                dtOperativosPorInspector.Rows.Count == 0)
            {
                MessageBox.Show("No se encontraron datos para los filtros seleccionados.", "Sin Datos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("dsDuracionPromedio", dtDuracion));
            reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("dsCantidadPolicias", dtCantidadPolicias));
            reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("dsOperativosMotivo", dtOperativosPorMotivo));
            reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("dsOperativosInspector", dtOperativosPorInspector));

            // Aquí deberías poner el nombre correcto del archivo .rdlc que usas para este reporte
            switch (tipoReporte.ToUpper())
            {
                case "HOY":
                    reportViewer1.LocalReport.ReportEmbeddedResource = "PGII_CONTROL_DE_TRANSPORTE.ReportOperativosHoy.rdlc";
                    break;
                case "MES":
                    reportViewer1.LocalReport.ReportEmbeddedResource = "PGII_CONTROL_DE_TRANSPORTE.ReportOperativosMes.rdlc";
                    break;
                case "ANIO":
                    reportViewer1.LocalReport.ReportEmbeddedResource = "PGII_CONTROL_DE_TRANSPORTE.ReportOperativosAño.rdlc";
                    break;
                default:
                    MessageBox.Show("Tipo de reporte inválido");
                    return;
            }

            reportViewer1.RefreshReport();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FrmMenusPrincipal frm = new FrmMenusPrincipal();
            this.Hide();
            frm.ShowDialog();
        }
    }
}
