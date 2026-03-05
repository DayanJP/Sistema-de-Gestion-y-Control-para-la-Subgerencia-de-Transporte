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
    public partial class FrmEstadisitcaMultas : Form
    {
        clsEstadistica_CN negocio = new clsEstadistica_CN();
        public FrmEstadisitcaMultas()
        {
            InitializeComponent();
        }

        private void FrmEstadisitcaMultas_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;

            pnlInterfaz.Dock = DockStyle.Left;
           

            dtpFecha.Format = DateTimePickerFormat.Custom;
            dtpFecha.CustomFormat = "MM-yyyy";
            dtpFecha.ShowUpDown = true; 


            dtpFechaAño.Format = DateTimePickerFormat.Custom;
            dtpFechaAño.CustomFormat = "yyyy";
            dtpFechaAño.ShowUpDown = true;


        }

        private void btnMes_Click(object sender, EventArgs e)
        {
            int mes = dtpFecha.Value.Month;
            int anio = dtpFecha.Value.Year;

            CargarReporteCompleto("MES", mes, anio);

        }  
        private void btnAño_Click(object sender, EventArgs e)
        {
            int anio = dtpFechaAño.Value.Year;
            CargarReporteCompleto("ANIO", null, anio);
        }   
        private void btnhoy_Click(object sender, EventArgs e)
        {
            CargarReporteCompleto("HOY");
        }

        private void CargarReporteCompleto(string tipoReporte, int? mes = null, int? anio = null)
        {
            reportViewer1.LocalReport.DataSources.Clear();

            DataTable dtObservaciones = negocio.ObtenerObservaciones(tipoReporte);
            DataTable dtCodigos = negocio.ObtenerCodigosMulta(tipoReporte, mes, anio);
            DataTable dtInspectores = negocio.ObtenerMultasPorInspector(tipoReporte, mes, anio);
            DataTable dtEstados = negocio.ObtenerMultasPorEstado(tipoReporte, mes, anio);
            DataTable dtEstadoDeposito = negocio.ObtenerMultasPorEstadoYDeposito(tipoReporte, mes, anio);

            if (dtObservaciones.Rows.Count == 0 &&
                dtCodigos.Rows.Count == 0 &&
                dtInspectores.Rows.Count == 0 &&
                dtEstados.Rows.Count == 0 &&
                dtEstadoDeposito.Rows.Count == 0)
            {
                MessageBox.Show("No se encontraron datos para los filtros seleccionados.", "Sin Datos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                reportViewer1.LocalReport.DataSources.Clear();

            }


            reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("dsObservaciones", dtObservaciones));
            reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("dsCodigos", dtCodigos));
            reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("dsInspectores", dtInspectores));
            reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("dsEstados", dtEstados));
            reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("dsEstadoDeposito", dtEstadoDeposito));

            // Selecciona el archivo rdlc según el tipo de reporte
            switch (tipoReporte.ToUpper())
            {
                case "HOY":
                    reportViewer1.LocalReport.ReportEmbeddedResource = "PGII_CONTROL_DE_TRANSPORTE.ReporteCompletoHoy.rdlc";
                    break;
                case "MES":
                    reportViewer1.LocalReport.ReportEmbeddedResource = "PGII_CONTROL_DE_TRANSPORTE.ReporteCompletoMes.rdlc";
                    break;
                case "ANIO":
                    reportViewer1.LocalReport.ReportEmbeddedResource = "PGII_CONTROL_DE_TRANSPORTE.ReporteCompletoAño.rdlc";
                    break;
                default:
                    MessageBox.Show("Tipo de reporte inválido");
                    return;
            }

            reportViewer1.RefreshReport();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            FrmMenusPrincipal frm = new FrmMenusPrincipal();
            this.Hide();
            frm.ShowDialog();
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
    }
}
