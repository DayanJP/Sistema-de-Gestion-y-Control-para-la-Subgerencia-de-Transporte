using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using clsEntidad;

namespace PGII_CONTROL_DE_TRANSPORTE.FrmMulta
{
    public partial class FrmListasMultas : Form
    {
        clsMulta_CE clsMulta_CE = new clsMulta_CE();
        public clsMulta_CE MultaSeleccionada { get; private set; }

        public FrmListasMultas()
        {
            InitializeComponent();
            this.Load += FrmListasMultas_Load;
        }

        private void FrmListasMultas_Load(object sender, EventArgs e)
        {
            PersonalizarDataGridView(dgvMultas);

            this.Size = new Size(1701, 932);
            dgvMultas.Dock = DockStyle.Fill;
            dgvMultas.Columns["descripcion"].Width = 1000;

            dgvMultas.Rows.Add("02-003","POR NO CONTRIBUIR AL ASEO DE LA ZONA DE ESTACIONAMIENTO.","LEVE","1%");
            dgvMultas.Rows.Add("02-004", "POR PERMITIR LA PRESTACION DE SERVICIO SIN HABER OBTENIDO LA CREDENCIAL DE CONDUCTOR.", "GRAVE", "3%");
            dgvMultas.Rows.Add("02-005", "PERMITIR PRESTAR EL SERVICIO TRANSPORTE PÚBLICO SIN DE LA IDENTIFICACION DE LA UNIDAD VEHICULAR Y UNIFORME DEL CONDUCTOR.", "GRAVE", "3%");
            dgvMultas.Rows.Add("02-006", "POR TENER VENCIDA O TRANSFERIR LA RESOLUCION DE AUTORIZACIÓN DE LA ZONA DE ESTACIONAMIENTO", "GRAVE", "3%");
            dgvMultas.Rows.Add("02-007", "POR NO PARTICIPAR EN EL CURSO DE CAPACITACIÓN DIRIGIDO A CONDUCTORES O PARTICIPAR CON MENOS DEL 90% DE ELLOS.", "GRAVE", "5%");
            dgvMultas.Rows.Add("02-008", "POR TOMAR POSESION DE LA ZONA DE ESTACIONAMIENTO NO AUTORIZADO O DE OTRA PERSONA JURIDICA", "GRAVE", "3%");
            dgvMultas.Rows.Add("02-009", "POR DEJAR EN ESTADO DE ABANDONO LA ZONA DE ESTACIONAMIENTO AUTORIZADO POR LA AUTORIDAD COMPETENTE EL CUAL DEBERÁ ESTAR SUSTENTADO CON EL INFORME TÉCNICO.", "GRAVE", "3%");
            dgvMultas.Rows.Add("02-010", "POR PERMITIR LA CIRCULACION A MAS DEL 30% SU FLOTA VEHICULAR CON PLACAS ILEGIBLES Y/O NO EXHIBIR EL N° DE PLACA DE RODAJE EN LOS LATERALES DEL VEHICULO MENOR", "GRAVE", "3%");
            dgvMultas.Rows.Add("02-011", "POR INCREMENTAR, DISMINUIR O SUSTITUIR SOCIOS Y/O TRANSPORTADORES SIN CERTIFICADO DE CIRCULACION CORRESPONDIENTE", "GRAVE", "3%");
            dgvMultas.Rows.Add("02-012", "POR PERMITIR QUE MAS DEL 30% SU FLOTA VEHICULAR PRESTE SERVICIO DE TRANSPORTE DE PASAJEROS SIN EL", "GRAVE", "3%");
            dgvMultas.Rows.Add("02-013", "POR SOBREPASAR EN LAS ZONAS DE ESTACIONAMIENTO EL MÁXIMO DE LAS UNIDADES VEHICULARES AUTORIZADAS.", "GRAVE", "3%");
            dgvMultas.Rows.Add("02-014", "POR PERMITIR QUE EL VEHÍCULO MENOR DE SU FLOTA VEHICULAR PRESTE EL SERVICIO ESPECIAL CON LUNAS O MICAS OSCURAS Y/O POLARIZADAS O ELEMENTOS QUE DIFICULTEN LA VISIBILIDAD POR DENTRO Y FUERA DEL MISMO.", "GRAVE", "3%");
            dgvMultas.Rows.Add("02-015", "POR TRANSFERIR O CEDER LA RESOLUCIÓN DEL PERMISO DE AUTORIZACIÓN OPERACIÓN OTORGADO POR LA AUTORIDAD COMPETENTE.", "MUY GRAVE", "5%");
            dgvMultas.Rows.Add("02-016", "POR PERMITIR CONDUCIR VEHICULOS MOTORIZADO A MENORES DE EDAD QUE NO CUENTEN CON LICENCIA DE CONDUCIR.", "MUY GRAVE", "5%");
            dgvMultas.Rows.Add("02-017", "POR CIRCULAR CON EL RADIO ALTO VOLUMEN", "LEVE", "1%");
            dgvMultas.Rows.Add("02-018", "POR PRESTAR SERVICIOS SIN ASEO PERSONAL Y/O PRESENTAR EN MAL ESTADO DE CONSERVACIÓN EL VEHÍCULO MOTORIZADO", "LEVE", "2%");
            dgvMultas.Rows.Add("02-019", "PRESTAR EL SERVICIO SIN EL UNIFORME (POLO, CHALECO, BUZO, CAMISA, ETC) DE LA PERSONA JURÍDICA A LA QUE ESTÁ AFILIADA.", "LEVE", "2%");
            dgvMultas.Rows.Add("02-020", "POR MALTRATO VERBAL O FISICO A LOS PASAJEROS", "LEVE", "2%");
            dgvMultas.Rows.Add("02-021", "CONDUCIR UN VEHÍCULO MENOR CON PERSONAS AL COSTADO DEL ASIENTO DEL CONDUCTOR", "LEVE", "2%");
            dgvMultas.Rows.Add("02-022", "POR ADELANTAR EN FORMA INDEBIDA A OTRO VEHÍCULO", "LEVE", "2%");
            dgvMultas.Rows.Add("02-023", "CONDUCIR UN VEHÍCULO MENOR CON ALTOPARLANTES ADAPTADOS QUE ALTERE LAS CARACTERÍSTICAS ORIGINALES DEL VEHÍCULO.", "LEVE", "2%");
            dgvMultas.Rows.Add("02-024", "POR NO EXHIBIR EL NOMBRE DE LA PERSONERÍA JURÍDICA EN LA PARTE EXTERNA DEL VEHÍCULO MENOR A LA QUE PERTENECE", "LEVE", "2%");
            dgvMultas.Rows.Add("02-025", "POR DETENERSE SIN MOTIVO EN ZONAS NO AUTORIZADAS.", "LEVE", "2%");
            dgvMultas.Rows.Add("02-026", "PRESTAR EL SERVICIO ESPECIAL SIN PORTAR LICENCIA DE CONDUCIR Y CREDENCIAL DEL CONDUCTOR", "GRAVE", "3%");
            dgvMultas.Rows.Add("02-027", "POR NO ASISTIR AL CURSO DE EDUCACIÓN Y SEGURIDAD VIAL DE ACUERDO A LA PROGRAMACIÓN", "GRAVE", "3%");
            dgvMultas.Rows.Add("02-028", "DETENER EL VEHÍCULO BRUSCAMENTE SIN MOTIVO", "GRAVE", "3%");
            dgvMultas.Rows.Add("02-029", "POR NO DAR PREFERENCIA DE PASO A LOS VEHÍCULOS DE EMERGENCIA CUANDO HAGA USO DE SUS SEÑALES AUDIBLES Y VISIBLES", "GRAVE", "3%");
            dgvMultas.Rows.Add("02-030", "POR NO CONTAR CON LA CALCOMANÍA O DISTINTIVO DE AUTORIZACIÓN MUNICIPAL", "GRAVE", "3%");
            dgvMultas.Rows.Add("02-031", "POR NO RESPETAR A LAS SEÑALES QUE REGULAN EL TRÁNSITO.", "GRAVE", "3%");
            dgvMultas.Rows.Add("02-032", "POR PRESTAR SERVICIO DE TRANSPORTE ESPECIAL CON EXCESO DE PASAJEROS", "GRAVE", "3%");
            dgvMultas.Rows.Add("02-033", "POR DETENERSE EN LAS INTERSECCIONES", "GRAVE", "4%");
            dgvMultas.Rows.Add("02-034", "POR CIRCULAR IMPRUDENTEMENTE OCASIONANDO CONGESTIÓN VEHICULAR", "GRAVE", "3%");
            dgvMultas.Rows.Add("02-035", "POR CONDUCIR EL VEHÍCULO SIN PARABRISAS O LENTES DE PROTECCIÓN", "GRAVE", "3%");
            dgvMultas.Rows.Add("02-036", "PROTAGONIZAR ACTOS CONTRA LA TRANQUILIDAD PÚBLICA Y BUENAS COSTUMBRES.", "GRAVE", "3%");
            dgvMultas.Rows.Add("02-037", "VEHÍCULO NO CUENTA CON EL EXTINTOR DE FUEGO DE CONFORMIDAD CON LO ESTABLECIDO EN EL REGLAMENTO.", "GRAVE", "3%");
            dgvMultas.Rows.Add("02-038", "VEHÍCULO NO CUENTA CON CONOS Y TRIÁNGULOS DE CONFORMIDAD CON LO ESTABLECIDO EN EL REGLAMENTO.", "GRAVE", "3%");
            dgvMultas.Rows.Add("02-039", "VEHÍCULO NO CUENTA CON EL BOTIQUÍN DE PRIMEROS AUXILIOS DE CONFORMIDAD CON LO ESTABLECIDO EN EL REGLAMENTO.", "GRAVE", "3%");
            dgvMultas.Rows.Add("02-040", "VEHÍCULO NO CUENTA CON CINTAS REFLECTIVAS DE CONFORMIDAD CON LO ESTABLECIDO EN EL REGLAMENTO.", "GRAVE", "3%");
            dgvMultas.Rows.Add("02-041", "POR CIRCULAR EN LAS NOCHES, SIN LLEVAR LAS LUCES ENCENDIDAS", "MUY GRAVE", "4%");
            dgvMultas.Rows.Add("02-042", "POR PROPORCIONAR DOCUMENTACIÓN FALSA O FRAUDULENTA", "MUY GRAVE", "4%");
            dgvMultas.Rows.Add("02-043", "POR TENER LUNAS POLARIZADAS, MICAS OSCURECIDAS, CALCOMANÍAS, CORTINAS QUE DIFICULTEN LA VISIBILIDAD DEL INTERIOR DEL VEHÍCULO", "MUY GRAVE", "5%");
            dgvMultas.Rows.Add("02-044", "POR CONDUCIR Y PRESTAR SERVICIO PÚBLICO DE PASAJEROS EN ESTADO DE EBRIEDAD", "MUY GRAVE", "5%");
            dgvMultas.Rows.Add("02-045", "POR CARECER DE LICENCIA DE CONDUCIR Y/O LICENCIA DE CONDUCIR VENCIDA", "MUY GRAVE", "5%");
            dgvMultas.Rows.Add("02-046", "RECOGER O DEJAR PASAJEROS EN EL CENTRO DE LA CALZADA O EN LUGARES NO AUTORIZADOS", "MUY GRAVE", "5%");
            dgvMultas.Rows.Add("02-047", "POR PRESTAR SERVICIO SIN CONTAR CON EL CERTIFICADO DE INSPECCIÓN TÉCNICA VEHICULAR VIGENTE", "MUY GRAVE", "5%");
            dgvMultas.Rows.Add("02-048", "POR ESTACIONARSE EN ZONAS NO AUTORIZADAS COMO ZONA DE ESTACIONAMIENTO", "MUY GRAVE", "4%");
            dgvMultas.Rows.Add("02-049", "POR CIRCULAR SIN TENER PÓLIZA DE SEGURO VIGENTE", "MUY GRAVE", "5%");
            dgvMultas.Rows.Add("02-050", "HACER CASO OMISO O NEGARSE A IDENTIFICARSE ANTE EL REQUERIMIENTO DEL INSPECTOR MUNICIPAL", "MUY GRAVE", "5%");
            dgvMultas.Rows.Add("02-051", "AGREDIR DE FORMA VERBAL Y/O FÍSICA AL INSPECTOR MUNICIPAL DEL TRANSPORTE O PERSONAL A CARGO DE LA FISCALIZACIÓN", "MUY GRAVE", "5%");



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


        private void dgvMultas_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvMultas.Rows[e.RowIndex];

                clsMulta_CE multa = new clsMulta_CE()
                {
                    Codigo = fila.Cells["Codigo"].Value?.ToString(),
                    Descripcion = fila.Cells["Descripcion"].Value?.ToString(),
                    Gravedad = fila.Cells["Gravedad"].Value?.ToString(),
                    Uit = fila.Cells["UIT"].Value?.ToString()
                };

                this.MultaSeleccionada = multa;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
    }
}
