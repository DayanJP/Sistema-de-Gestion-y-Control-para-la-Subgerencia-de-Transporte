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
using Microsoft.Reporting.WinForms;
using PGII_CONTROL_DE_TRANSPORTE.Estadistica;

namespace PGII_CONTROL_DE_TRANSPORTE
{
    public partial class FrmEstadisiticasReporte : Form
    {
        clsEstadistica_CN negocio = new clsEstadistica_CN();
        public FrmEstadisiticasReporte()
        {
            InitializeComponent();
        }

        private void FrmEstadisiticasReporte_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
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
            CargarReporte("HOY");
        }

        private void btnMes_Click(object sender, EventArgs e)
        {
            int mes = dtpFecha.Value.Month;
            int anio = dtpFecha.Value.Year;
            CargarReporte("MES", mes, anio);
        }

        private void btnAño_Click(object sender, EventArgs e)
        {
            int anio = dtpFechaAño.Value.Year;
            CargarReporte("ANIO", null, anio);
        }

        private void btnRetroceder_Click(object sender, EventArgs e)
        {
            FrmEstadistica frm = new FrmEstadistica();
            frm.Hide();
            frm.Show();
        }

        private void CargarReporte(string tipoReporte, int? mes = null, int? anio = null)
        {
            reportViewer1.LocalReport.DataSources.Clear();

            // Ejemplo: obtener datos de reportes por estado de revisión
            DataTable dtEstadoRevision = negocio.ObtenerCantidadReportesPorEstadoRevision(tipoReporte, mes, anio);
            DataTable dtReportesPorInspector = negocio.ObtenerCantidadReportesPorInspector(tipoReporte, mes, anio);
            DataTable dtUbicacionesMasUsadas = negocio.ObtenerUbicacionesMasUsadas(tipoReporte, mes, anio);

            if (dtEstadoRevision.Rows.Count == 0 && dtReportesPorInspector.Rows.Count == 0 && dtUbicacionesMasUsadas.Rows.Count == 0)
            {
                MessageBox.Show("No se encontraron datos para los filtros seleccionados.", "Sin Datos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("dsEstadoRevision", dtEstadoRevision));
            reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("dsReportesInspector", dtReportesPorInspector));
            reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("dsUbicacionesMasUsadas", dtUbicacionesMasUsadas));

            // Aquí ajusta el nombre de tu archivo rdlc según el tipo de reporte
            switch (tipoReporte.ToUpper())
            {
                case "HOY":
                    reportViewer1.LocalReport.ReportEmbeddedResource = "PGII_CONTROL_DE_TRANSPORTE.ReportesHoy.rdlc";
                    break;
                case "MES":
                    reportViewer1.LocalReport.ReportEmbeddedResource = "PGII_CONTROL_DE_TRANSPORTE.ReportesMes.rdlc";
                    break;
                case "ANIO":
                    reportViewer1.LocalReport.ReportEmbeddedResource = "PGII_CONTROL_DE_TRANSPORTE.ReportesAño.rdlc";
                    break;
                default:
                    MessageBox.Show("Tipo de reporte inválido");
                    return;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FrmMenusPrincipal frm = new FrmMenusPrincipal();
            this.Hide();
            frm.ShowDialog();
        }
    }
}
