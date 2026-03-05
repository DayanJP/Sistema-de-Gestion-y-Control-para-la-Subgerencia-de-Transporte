using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using clsEntidad;
using clsNegocio;
using iTextSharp.text.pdf;
using iTextSharp.text;
using PGII_CONTROL_DE_TRANSPORTE.Vehiculos;
using ClosedXML.Excel;
using PGII_CONTROL_DE_TRANSPORTE.FrmUsuarios;
using PGII_CONTROL_DE_TRANSPORTE.Estadistica;
using PGII_CONTROL_DE_TRANSPORTE.Auditoria;
using System.Net.Mail;
using System.Net;

namespace PGII_CONTROL_DE_TRANSPORTE
{
    public partial class FrmConductores : Form
    {
        private clsConductor_CN negocio = new clsConductor_CN();
        private int? idConductorSeleccionado = null;
        public FrmConductores()
        {
            InitializeComponent();
            this.Load += FrmConductores_Load;
            txtDni.Leave += txtDni_Leave;
            configurarComboEstado();
            configurarComboTipoLicencia();
            cargarConductores();
        }

        private void FrmConductores_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            dgvConductores.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlinterfaz.Dock = DockStyle.Left;
            pnltop.Dock = DockStyle.Top;
            pnlregistro.Dock = DockStyle.Right;
            pnlfondo.Dock = DockStyle.Fill;

            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
            this.UpdateStyles();


            PersonalizarDataGridView(dgvConductores);
            CentrarYReducirPanel();

            // -------------------LOAD - INTERFAZ

            AsignarEventos(pnlinicio, lblinicio, pic1, () => { AbrirFormulario(new FrmMenusPrincipal()); });
            AsignarEventos(pnlvehiculos, lblvehiculos, pic3, () => { AbrirFormulario(new FrmVehiculos()); });
            AsignarEventos(pnlmultas, lblmultas, pic4, () => { AbrirFormulario(new FrmMultass()); });
            AsignarEventos(pnloperativos, lbloperativos, pic5, () => { AbrirFormulario(new FrmOperativos()); });
            AsignarEventos(pnlreportes, lblreportes, pic6, () => { AbrirFormulario(new FrmReportes()); });
            AsignarEventos(pnlinspectores, lblinspectores, pic7, () => { AbrirFormulario(new FrmInspectores()); });

            // OCULTAR SI NO ES ADMIN ---------- INICIO

            if (clsSesion.Cargo != "Administrador")
            {
                pnlinterfazbottom.Visible = false;
            }

            // OCULTAR SI ES ADMIN ------------- FIN

            // DATOS DE USUSARIO MOSTRADO ------ INICIO
            lblNombre.Text = clsSesion.Usuario;
            lblCargo.Text = clsSesion.Cargo;
            // DATOS DE USUSARIO MOSTRADO ------ FIN

            // CLICK EN USUARIO ---------------- INICIO
            pnlTarjeta.Click += pnlTarjeta_Click;
            lblNombre.Click += pnlTarjeta_Click;
            lblCargo.Click += pnlTarjeta_Click;
            picUsuario.Click += pnlTarjeta_Click;
            // CLICK EN USUARIO ---------------- FIN
        }

        private void configurarComboEstado()
        {
            cmbEstado.Items.Clear();
            cmbEstado.Items.Add(new ComboBoxItem("Activo", 1));
            cmbEstado.Items.Add(new ComboBoxItem("Inactivo", 0));
            cmbEstado.SelectedIndex = 0;
        }

        private void cargarConductores()
        {            
            dgvConductores.DataSource = negocio.mtdObtenerConductores();
        }

        private void btnagregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDni.Text) ||
                string.IsNullOrWhiteSpace(txtCodigo.Text) ||
                string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtApellidos.Text) ||
                string.IsNullOrWhiteSpace(cmbTipoLicencia.Text))
            {
                MessageBox.Show("Por favor completa todos los campos.");
                return;
            }

            var conductor = new clsConductor_CE
            {
                IdConductor = idConductorSeleccionado ?? 0,
                Dni = txtDni.Text,
                Codigo = txtCodigo.Text,
                Nombre = txtNombre.Text,
                Apellido = txtApellidos.Text,
                VigenciaLicencia = dtpVigenciaLicencia.Value,
                TipoLicencia = cmbTipoLicencia.Text,
                Estado = ((ComboBoxItem)cmbEstado.SelectedItem).Value
            };

            if (idConductorSeleccionado == null)
            {
                negocio.mtdAgregarConductor(conductor);
                MessageBox.Show("Conductor agregado correctamente.");
            }
            else
            {
                negocio.mtdActualizarConductor(conductor);
                MessageBox.Show("Conductor actualizado correctamente.");
            }

            limpiarFormulario();
            cargarConductores();
            idConductorSeleccionado = null;
        }

        private void btneditar_Click(object sender, EventArgs e)
        {
            if (idConductorSeleccionado == null)
            {
                MessageBox.Show("Selecciona un conductor haciendo clic en una fila.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var fila = dgvConductores.CurrentRow;
            if (fila == null)
            {
                MessageBox.Show("Selecciona un conductor.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string dniActual = fila.Cells["DNI"].Value.ToString();
            string codigoActual = fila.Cells["Codigo"].Value.ToString();
            string nombreActual = fila.Cells["nombre"].Value.ToString();
            string apellidosActual = fila.Cells["Apellido"].Value.ToString();
            DateTime vigenciaLicenciaActual = Convert.ToDateTime(fila.Cells["VigenciaLicencia"].Value);
            string tipoLicenciaActual = fila.Cells["TipoLicencia"].Value.ToString();
            int estadoActual = Convert.ToInt32(fila.Cells["estado"].Value);
            int estadoNuevo = ((ComboBoxItem)cmbEstado.SelectedItem).Value;

            // Comparar cada campo
            if (txtDni.Text == dniActual &&
                txtCodigo.Text == codigoActual &&
                txtNombre.Text == nombreActual &&
                txtApellidos.Text == apellidosActual &&
                dtpVigenciaLicencia.Value.Date == vigenciaLicenciaActual.Date &&
                cmbTipoLicencia.Text == tipoLicenciaActual &&
                estadoNuevo == estadoActual)
            {
                MessageBox.Show("No hubo cambios en los datos.");
                return;
            }

            // Si hubo cambios → actualizar
            var conductor = new clsConductor_CE
            {
                IdConductor = idConductorSeleccionado.Value,
                Dni = txtDni.Text,
                Codigo = txtCodigo.Text,
                Nombre = txtNombre.Text,
                Apellido = txtApellidos.Text,
                VigenciaLicencia = dtpVigenciaLicencia.Value,
                TipoLicencia = cmbTipoLicencia.Text,
                Estado = estadoNuevo
            };

            negocio.mtdActualizarConductor(conductor);
            MessageBox.Show("Conductor actualizado correctamente.");

            limpiarFormulario();
            cargarConductores();
            idConductorSeleccionado = null;
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            limpiarFormulario();
        }

        private void dgvConductores_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var fila = dgvConductores.Rows[e.RowIndex];
                idConductorSeleccionado = Convert.ToInt32(fila.Cells["Id"].Value);
                txtDni.Text = fila.Cells["DNI"].Value.ToString();
                txtCodigo.Text = fila.Cells["Codigo"].Value.ToString();
                txtNombre.Text = fila.Cells["nombre"].Value.ToString();
                txtApellidos.Text = fila.Cells["Apellido"].Value.ToString();
                dtpVigenciaLicencia.Value = Convert.ToDateTime(fila.Cells["VigenciaLicencia"].Value);
                cmbTipoLicencia.Text = fila.Cells["TipoLicencia"].Value.ToString();

                int estado = Convert.ToInt32(fila.Cells["estado"].Value);
                cmbEstado.SelectedIndex = estado == 1 ? 0 : 1;
            }
        }

        private void limpiarFormulario()
        {
            txtDni.Clear();
            txtCodigo.Clear();
            txtNombre.Clear();
            txtApellidos.Clear();
            dtpVigenciaLicencia.Value = DateTime.Today;
            cmbTipoLicencia.SelectedIndex = 0;
            cmbEstado.SelectedIndex = 0;
        }
        private async void txtDni_Leave(object sender, EventArgs e)
        {
            if (txtDni.Text.Trim().Length == 8)
            {
                var conductor = negocio.mtdBuscarConductorPorDNI(txtDni.Text.Trim());

                if (conductor != null)
                {
                    idConductorSeleccionado = conductor.IdConductor;
                    txtCodigo.Text = conductor.Codigo;
                    txtNombre.Text = conductor.Nombre;
                    txtApellidos.Text = conductor.Apellido;
                    dtpVigenciaLicencia.Value = conductor.VigenciaLicencia;
                    cmbTipoLicencia.Text = conductor.TipoLicencia;
                    cmbEstado.SelectedIndex = conductor.Estado == 1 ? 0 : 1;
                    MessageBox.Show("Datos cargados desde base de datos.");
                }
                else
                {
                    var negocioReniec = new clsReniec_CN();
                    var (nombres, apellidoPaterno, apellidoMaterno) = await negocioReniec.BuscarPorDNI(txtDni.Text.Trim());

                    if (nombres != null)
                    {
                        txtNombre.Text = nombres;
                        txtApellidos.Text = $"{apellidoPaterno} {apellidoMaterno}";
                        cmbEstado.SelectedIndex = 0; // Activo por defecto
                        MessageBox.Show("Datos cargados desde RENIEC.");
                    }
                    else
                    {
                        MessageBox.Show("DNI no encontrado ni en base de datos ni en RENIEC.");
                    }
                }
            }
        }

        public class ComboBoxItem
        {
            public string Text { get; set; }
            public int Value { get; set; }

            public ComboBoxItem(string text, int value)
            {
                Text = text;
                Value = value;
            }

            public override string ToString()
            {
                return Text;
            }
        }


        //cmb Tipo Licencia
        private void configurarComboTipoLicencia()
        {
            cmbTipoLicencia.Items.Clear();
            cmbTipoLicencia.Items.Add("A-I");
            cmbTipoLicencia.Items.Add("A-IIa");
            cmbTipoLicencia.Items.Add("A-IIb");
            cmbTipoLicencia.Items.Add("A-IIIa");
            cmbTipoLicencia.Items.Add("A-IIIb");
            cmbTipoLicencia.Items.Add("A-IIIc");
            cmbTipoLicencia.Items.Add("B-I");
            cmbTipoLicencia.Items.Add("B-IIa");
            cmbTipoLicencia.Items.Add("B-IIb");
            cmbTipoLicencia.SelectedIndex = 0;
        }


        private void CentrarYReducirPanel()
        {
            // Centrar pnlborde dentro de pnlregistro
            int posX = (pnlregistro.Width - pnlborde.Width) / 2;
            int posY = (pnlregistro.Height - pnlborde.Height) / 2;
            pnlborde.Location = new Point(posX, posY);
        }

        // INTERFAZ PANEL LATERAL ------------- INICIO
        private void AsignarEventos(Guna.UI2.WinForms.Guna2Panel panel, Label label, PictureBox picture, Action clickAction)
        {
            panel.MouseEnter += (s, e) => ResaltarEntrada(panel, label);
            label.MouseEnter += (s, e) => ResaltarEntrada(panel, label);
            picture.MouseEnter += (s, e) => ResaltarEntrada(panel, label);

            panel.MouseLeave += (s, e) => RestaurarSalida(panel, label);
            label.MouseLeave += (s, e) => RestaurarSalida(panel, label);
            picture.MouseLeave += (s, e) => RestaurarSalida(panel, label);

            panel.Click += (s, e) => clickAction();
            label.Click += (s, e) => clickAction();
            picture.Click += (s, e) => clickAction();
        }

        private void ResaltarEntrada(Guna.UI2.WinForms.Guna2Panel panel, Label label)
        {
            panel.FillColor = System.Drawing.Color.FromArgb(210, 199, 184);
            label.ForeColor = System.Drawing.Color.Black;
            label.Font = new System.Drawing.Font(label.Font, FontStyle.Bold);

        }

        private void RestaurarSalida(Guna.UI2.WinForms.Guna2Panel panel, Label label)
        {
            panel.FillColor = System.Drawing.Color.FromArgb(47, 72, 109);
            label.ForeColor = System.Drawing.Color.White;
            label.Font = new System.Drawing.Font(label.Font, FontStyle.Regular);
        }

        private void AbrirFormulario(Form frm)
        {
            this.Hide();
            frm.ShowDialog();
        }

        // INTERFAZ PANEL LATERAL ------------- FIN

        // INTERFAZ DGV ------------- INICIO
        private void PersonalizarDataGridView(DataGridView dgv)
        {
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
            dgv.DefaultCellStyle.BackColor = celesteGrisaceo;
            dgv.DefaultCellStyle.ForeColor = azulOscuro;
            dgv.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9);
            dgv.DefaultCellStyle.SelectionBackColor = azulMedio;
            dgv.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.Black;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.None;

            // Estilo general de filas (opcional para refuerzo)
            dgv.RowsDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(210, 199, 184);
            dgv.RowsDefaultCellStyle.SelectionForeColor = System.Drawing.Color.Black;
        }

        private void lblsoporte_MouseEnter(object sender, EventArgs e)
        {
            lblsoporte.ForeColor = System.Drawing.Color.Black;
        }

        private void lblsoporte_MouseLeave(object sender, EventArgs e)
        {
            lblsoporte.ForeColor = System.Drawing.Color.White;
        }

        private void btnagregar_MouseEnter(object sender, EventArgs e)
        {
            btnagregar.BackColor = Color.FromArgb(36, 46, 73);
            btnagregar.ForeColor = Color.White;
        }

        private void btnagregar_MouseLeave(object sender, EventArgs e)
        {
            btnagregar.BackColor = Color.FromArgb(252, 205, 74);
            btnagregar.ForeColor = Color.Black;
        }

        private void btneditar_MouseEnter(object sender, EventArgs e)
        {
            btneditar.BackColor = Color.FromArgb(36, 46, 73);
            btneditar.ForeColor = Color.White;
        }

        private void btneditar_MouseLeave(object sender, EventArgs e)
        {
            btneditar.BackColor = Color.FromArgb(252, 205, 74);
            btneditar.ForeColor = Color.Black;
        }

        private void lblsoporte_Click(object sender, EventArgs e)
        {
            FrmSoporte frm = new FrmSoporte();
            this.Hide();
            frm.ShowDialog();
        }

        private void btnPDF_Click(object sender, EventArgs e)
        {
            // Ruta de pdf
            string rutaPDF = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "ReporteConductores.pdf");

            // Creación de documento pdf (tamaño y dimensión)
            Document documento = new Document(PageSize.A4.Rotate(), 20, 20, 20, 20); // Horizontal para mejor visualización

            try
            {
                // Iniciar o crear el archivo reportes conductor en la ruta especificada
                PdfWriter.GetInstance(documento, new FileStream(rutaPDF, FileMode.Create));
                documento.Open();

                // Logo (falta configurar )

                string logoPath = Path.Combine(Application.StartupPath, "Resources", "escudomdcgal.png");
                if (File.Exists(logoPath))
                {
                    iTextSharp.text.Image logo = iTextSharp.text.Image.GetInstance(logoPath);
                    logo.ScaleToFit(80, 80);
                    logo.Alignment = iTextSharp.text.Image.ALIGN_CENTER;
                    documento.Add(logo);
                }
                else
                {
                    MessageBox.Show("Imagen no encontrada.");
                }

                // Título del documento
                Paragraph titulo = new Paragraph("REPORTE DE CONDUCTORES",
                    new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 16, iTextSharp.text.Font.BOLD, BaseColor.DARK_GRAY));
                titulo.Alignment = Element.ALIGN_CENTER;
                titulo.SpacingAfter = 15f;
                documento.Add(titulo);

                // Información de la empresa
                Paragraph empresa = new Paragraph("SUBGERENCIA DE TRANSPORTE Y SEGURIDAD VIAL MDCGAL \nRUC: 20123456789",
                    new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 9));
                empresa.Alignment = Element.ALIGN_LEFT;
                documento.Add(empresa);

                // Fecha de generación
                Paragraph fecha = new Paragraph($"Fecha de emisión: {DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")}",
                    new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 9));
                fecha.Alignment = Element.ALIGN_RIGHT;
                documento.Add(fecha);

                documento.Add(new Paragraph("\n"));

                // Obtener datos directamente del DataGridView (sin nueva consulta a la BD)
                DataTable datosConductores = (DataTable)dgvConductores.DataSource;

                if (datosConductores == null || datosConductores.Rows.Count == 0)
                {
                    documento.Add(new Paragraph("No hay datos de conductores para mostrar.",
                        new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 10, iTextSharp.text.Font.ITALIC)));
                }
                else
                {
                    // Crear tabla para los datos 
                    PdfPTable tabla = new PdfPTable(7);
                    tabla.WidthPercentage = 100;


                    float[] anchosColumnas = { 0.8f, 1.2f, 2f, 2f, 1.5f, 1.5f, 0.8f };
                    tabla.SetWidths(anchosColumnas);

                    // Estilo para encabezados
                    iTextSharp.text.Font fontHeader = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 9, iTextSharp.text.Font.BOLD, BaseColor.WHITE);
                    BaseColor colorHeader = new BaseColor(51, 102, 153); // Azul oscuro

                    // Agregar encabezados
                    AddCell(tabla, "DNI", fontHeader, colorHeader, Element.ALIGN_CENTER);
                    AddCell(tabla, "CÓDIGO", fontHeader, colorHeader, Element.ALIGN_CENTER);
                    AddCell(tabla, "NOMBRES", fontHeader, colorHeader, Element.ALIGN_CENTER);
                    AddCell(tabla, "APELLIDOS", fontHeader, colorHeader, Element.ALIGN_CENTER);
                    AddCell(tabla, "VIG. LICENCIA", fontHeader, colorHeader, Element.ALIGN_CENTER);
                    AddCell(tabla, "TIPO LICENCIA", fontHeader, colorHeader, Element.ALIGN_CENTER);
                    AddCell(tabla, "ESTADO", fontHeader, colorHeader, Element.ALIGN_CENTER);

                    // Estilo para celdas
                    iTextSharp.text.Font fontBody = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 8);
                    BaseColor colorFilaPar = new BaseColor(240, 240, 240);

                    // Llenar tabla con datos
                    for (int i = 0; i < datosConductores.Rows.Count; i++)
                    {
                        DataRow row = datosConductores.Rows[i];
                        BaseColor colorFila = i % 2 == 0 ? colorFilaPar : BaseColor.WHITE;

                        AddCell(tabla, row["dni"].ToString(), fontBody, colorFila, Element.ALIGN_CENTER);
                        AddCell(tabla, row["Codigo"].ToString(), fontBody, colorFila, Element.ALIGN_LEFT);
                        AddCell(tabla, row["nombre"].ToString(), fontBody, colorFila, Element.ALIGN_LEFT);
                        AddCell(tabla, row["Apellido"].ToString(), fontBody, colorFila, Element.ALIGN_LEFT);
                        AddCell(tabla, row["VigenciaLicencia"].ToString(), fontBody, colorFila, Element.ALIGN_CENTER);
                        AddCell(tabla, row["TipoLicencia"].ToString(), fontBody, colorFila, Element.ALIGN_LEFT);
                        AddCell(tabla, row["estado"].ToString() == "1" ? "ACTIVO" : "INACTIVO",
                            fontBody, colorFila, Element.ALIGN_CENTER);
                    }

                    documento.Add(tabla);

                    // Total de registros
                    Paragraph total = new Paragraph($"Total de conductores: {datosConductores.Rows.Count}",
                        new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 9));
                    total.Alignment = Element.ALIGN_RIGHT;
                    total.SpacingBefore = 10f;
                    documento.Add(total);
                }

                // Pie de página
                Paragraph footer = new Paragraph("Sistema de Control de Transporte - ©  2025 SUBGERENCIA DE TRANSPORTE Y SEGURIDAD VIAL MDCGAL",
                    new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 8, iTextSharp.text.Font.ITALIC, BaseColor.GRAY));
                footer.Alignment = Element.ALIGN_CENTER;
                footer.SpacingBefore = 20f;
                documento.Add(footer);

                documento.Close();

                MessageBox.Show($"Reporte generado exitosamente en:\n{rutaPDF}", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                //Email
                DialogResult respuesta = MessageBox.Show("¿Deseas enviar el PDF por correo?", "Enviar PDF", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (respuesta == DialogResult.Yes)
                {
                    string correoDestino = Microsoft.VisualBasic.Interaction.InputBox("Ingrese el correo destinatario:", "Correo", "ejemplo@gmail.com");

                    if (!string.IsNullOrWhiteSpace(correoDestino))
                    {
                        try
                        {
                            MailMessage mail = new MailMessage();
                            mail.From = new MailAddress("transportestacnaGAL@gmail.com");
                            mail.To.Add(correoDestino);
                            mail.Subject = "Reporte de Conductores - PDF";
                            mail.Body = "Se adjunta el reporte generado desde el sistema.";

                            using (Attachment adjunto = new Attachment(rutaPDF)) // 🔐 esto se cierra automáticamente
                            {
                                mail.Attachments.Add(adjunto);

                                using (SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587))
                                {
                                    smtp.Credentials = new NetworkCredential("transportestacnaGAL@gmail.com", "vbpy fypk yonn teog");
                                    smtp.EnableSsl = true;
                                    smtp.Send(mail);
                                }
                            }

                            MessageBox.Show("Correo enviado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Error al enviar el correo:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    else
                    {
                        MessageBox.Show("No se ingresó ningún correo.", "Cancelado");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al generar el PDF:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            try
            {
                // Obtener los datos directamente del DataGridView
                DataTable datosConductores = (DataTable)dgvConductores.DataSource;

                if (datosConductores == null || datosConductores.Rows.Count == 0)
                {
                    MessageBox.Show("No hay datos de conductores para exportar.", "Información",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Crear el libro de trabajo Excel
                using (var workbook = new XLWorkbook())
                {
                    // Crear una hoja de cálculo
                    var worksheet = workbook.Worksheets.Add("Conductores");
                    string logoPath = Path.Combine(Application.StartupPath, "Resources", "escudomdcgal.png");
                    if (File.Exists(logoPath))
                    {
                        var image = worksheet.AddPicture(logoPath)
                                             .MoveTo(worksheet.Cell("J2"))
                                             .Scale(0.4);
                    }

                    // Estilo para el título
                    var titleStyle = workbook.Style;
                    titleStyle.Font.Bold = true;
                    titleStyle.Font.FontSize = 14;
                    titleStyle.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    titleStyle.Font.FontColor = XLColor.DarkBlue;

                    // Título del reporte
                    worksheet.Cell(1, 1).Value = "REPORTE DE CONDUCTORES";
                    worksheet.Range(1, 1, 1, 7).Merge();
                    worksheet.Row(1).Height = 25;
                    worksheet.Cell(1, 1).Style = titleStyle;

                    // Información de la empresa
                    worksheet.Cell(2, 1).Value = "SUBGERENCIA DE TRANSPORTE Y SEGURIDAD VIAL MDCGAL";
                    worksheet.Cell(3, 1).Value = "RUC: 20123456789";

                    // Fecha de generación
                    worksheet.Cell(2, 7).Value = "Fecha de emisión:";
                    worksheet.Cell(3, 7).Value = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
                    worksheet.Cell(2, 7).Style.Font.Bold = true;
                    worksheet.Cell(3, 7).Style.Font.Italic = true;

                    // Encabezados de columnas
                    var headerStyle = workbook.Style;
                    headerStyle.Font.Bold = true;
                    headerStyle.Font.FontColor = XLColor.White;
                    headerStyle.Fill.BackgroundColor = XLColor.FromArgb(51, 102, 153);
                    headerStyle.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                    // Escribir encabezados
                    worksheet.Cell(5, 1).Value = "DNI";
                    worksheet.Cell(5, 2).Value = "CÓDIGO";
                    worksheet.Cell(5, 3).Value = "NOMBRES";
                    worksheet.Cell(5, 4).Value = "APELLIDOS";
                    worksheet.Cell(5, 5).Value = "VIG. LICENCIA";
                    worksheet.Cell(5, 6).Value = "TIPO LICENCIA";
                    worksheet.Cell(5, 7).Value = "ESTADO";

                    // Aplicar estilo a los encabezados
                    worksheet.Range(5, 1, 5, 7).Style = headerStyle;

                    // Llenar con datos
                    int rowIndex = 6;
                    foreach (DataRow row in datosConductores.Rows)
                    {
                        worksheet.Cell(rowIndex, 1).Value = row["dni"].ToString();
                        worksheet.Cell(rowIndex, 2).Value = row["Codigo"].ToString();
                        worksheet.Cell(rowIndex, 3).Value = row["nombre"].ToString();
                        worksheet.Cell(rowIndex, 4).Value = row["Apellido"].ToString();
                        worksheet.Cell(rowIndex, 5).Value = row["VigenciaLicencia"].ToString();
                        worksheet.Cell(rowIndex, 6).Value = row["TipoLicencia"].ToString();
                        worksheet.Cell(rowIndex, 7).Value = row["estado"].ToString() == "1" ? "ACTIVO" : "INACTIVO";

                        // Alternar colores de fila para mejor legibilidad
                        if (rowIndex % 2 == 0)
                        {
                            worksheet.Range(rowIndex, 1, rowIndex, 7).Style.Fill.BackgroundColor = XLColor.FromArgb(240, 240, 240);
                        }

                        rowIndex++;
                    }

                    // Ajustar anchos de columnas automáticamente
                    worksheet.Columns().AdjustToContents();

                    // Pie de página
                    worksheet.Cell(rowIndex + 1, 1).Value = $"Total de conductores: {datosConductores.Rows.Count}";
                    worksheet.Cell(rowIndex + 1, 1).Style.Font.Bold = true;

                    worksheet.Cell(rowIndex + 3, 1).Value = "Sistema de Control de Transporte - © SUBGERENCIA DE TRANSPORTE Y SEGURIDAD VIAL MDCGAL";
                    worksheet.Range(rowIndex + 3, 1, rowIndex + 3, 7).Merge();
                    worksheet.Cell(rowIndex + 3, 1).Style.Font.Italic = true;
                    worksheet.Cell(rowIndex + 3, 1).Style.Font.FontColor = XLColor.Gray;

                    // Guardar el archivo
                    string rutaExcel = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                                                 $"ReporteConductores_{DateTime.Now:yyyyMMddHHmmss}.xlsx");

                    workbook.SaveAs(rutaExcel);

                    MessageBox.Show($"Reporte Excel generado exitosamente en:\n{rutaExcel}", "Éxito",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al generar el archivo Excel:\n{ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddCell(PdfPTable table, string text, iTextSharp.text.Font font, BaseColor backgroundColor, int alignment)
        {
            PdfPCell cell = new PdfPCell(new Phrase(text, font));
            cell.BackgroundColor = backgroundColor;
            cell.HorizontalAlignment = alignment;
            cell.Padding = 5;
            cell.BorderWidth = 0.5f;
            cell.BorderColor = new BaseColor(200, 200, 200);
            table.AddCell(cell);
        }

        private void lblcerrar_Click(object sender, EventArgs e)
        {
            FrmAcceso frm = new FrmAcceso();
            this.Hide();
            frm.ShowDialog();
        }

        private void pnlcerrar_Click(object sender, EventArgs e)
        {
            FrmAcceso frm = new FrmAcceso();
            this.Hide();
            frm.ShowDialog();
        }

        private void lblsoporte_Click_1(object sender, EventArgs e)
        {
            FrmSoporte frm = new FrmSoporte();
            this.Hide();
            frm.ShowDialog();
        }

        private void lblsoporte_MouseEnter_1(object sender, EventArgs e)
        {
            lblsoporte.ForeColor = Color.FromArgb(68, 127, 145);
        }

        private void lblsoporte_MouseLeave_1(object sender, EventArgs e)
        {
            lblsoporte.ForeColor = System.Drawing.Color.White;
        }

        private void pnlfondo_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnllistausuarios_Click(object sender, EventArgs e)
        {
            if (clsSesion.Cargo == "Administrador")
            {
                FrmUsuarioAdmin frm = new FrmUsuarioAdmin();
                this.Hide();
                frm.ShowDialog();
            }
            else
            {
                MessageBox.Show("No tiene permisos para acceder a esta sección.", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

        private void lblUsuarios_Click(object sender, EventArgs e)
        {
            if (clsSesion.Cargo == "Administrador")
            {
                FrmUsuarioAdmin frm = new FrmUsuarioAdmin();
                this.Hide();
                frm.ShowDialog();
            }
            else
            {
                MessageBox.Show("No tiene permisos para acceder a esta sección.", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

        private void pnlestadisticas_Click(object sender, EventArgs e)
        {
            if (clsSesion.Cargo == "Administrador")
            {
                FrmEstadistica frm = new FrmEstadistica();
                this.Hide();
                frm.ShowDialog();
            }
            else
            {
                MessageBox.Show("No tiene permisos para acceder a esta sección.", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

     

        private void btnusuariodatos_Click(object sender, EventArgs e)
        {
            FrmUsuario frm = new FrmUsuario();
            this.Hide();
            frm.ShowDialog();
        }

        private void pnllistasusuarios_Click(object sender, EventArgs e)
        {
            if (clsSesion.Cargo == "Administrador")
            {
                FrmUsuarioAdmin frm = new FrmUsuarioAdmin();
                this.Hide();
                frm.ShowDialog();
            }
            else
            {
                MessageBox.Show("No tiene permisos para acceder a esta sección.", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        //BOTONES FLOTANTES FUNCION ------------------------------------------------- ESTADISTICA INICIO
        private PanelBotonesFlotantes panelFlotante = new PanelBotonesFlotantes();
        private bool panelAbierto = false;

        private void pnlestadistica_Click(object sender, EventArgs e)
        {
            // Posición relativa al botón
            panelFlotante.Location = new Point(3, 455);

            // Alternar visibilidad
            if (panelFlotante.Visible)
            {
                panelFlotante.Visible = false;
                this.Controls.Remove(panelFlotante);
            }
            else
            {
                panelFlotante.Visible = true;
                this.Controls.Add(panelFlotante);
                panelFlotante.BringToFront();
            }
        }

        //BOTONES FLOTANTES FUNCION ------------------------------------------------- FIN

        private void guna2Button1_Click(object sender, EventArgs e)
        {

        }

        private void pnlTarjeta_Click(object sender, EventArgs e)
        {
            FrmUsuario frm = new FrmUsuario();
            this.Hide();
            frm.ShowDialog();
        }

        //BOTONES FLOTANTES FUNCION ------------------------------------------------- AUDITORIAS INICIO
        private PanelBotonesFlotantesAuditoria panelFlotantes = new PanelBotonesFlotantesAuditoria();
        private bool panelAbiertos = false;
        private void btnauditoriainsmul_Click(object sender, EventArgs e)
        {
            // Posición relativa al botón
            panelFlotantes.Location = new Point(3, 455);

            // Alternar visibilidad
            if (panelFlotantes.Visible)
            {
                panelFlotantes.Visible = false;
                this.Controls.Remove(panelFlotantes);
            }
            else
            {
                panelFlotantes.Visible = true;
                this.Controls.Add(panelFlotantes);
                panelFlotantes.BringToFront();
            }
        }

        private void lblsoporte_Click_2(object sender, EventArgs e)
        {

        }
        //BOTONES FLOTANTES FUNCION ------------------------------------------------- FIN
    }
}
