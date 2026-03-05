using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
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
    public partial class FrmInspectores : Form
    {
        private clsInspectores_CN negocio = new clsInspectores_CN();
        public FrmInspectores()
        {
            InitializeComponent();
            txtdni.Leave += txtdni_Leave;
            dgvInspectores.DataSource = negocio.mtdObtenerInspectores();
            this.Load += FrmInspectores_Load;
        }

        private void FrmInspectores_Load(object sender, EventArgs e)
        {
            if (dgvInspectores.Columns["ID"] != null)
            {
                dgvInspectores.Columns["ID"].Visible = false;
            }

            this.WindowState = FormWindowState.Maximized;
            dgvInspectores.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlinterfaz.Dock = DockStyle.Left;
            pnltop.Dock = DockStyle.Top;
            pnlfondo.Dock = DockStyle.Fill;
            pnlregistro.Dock = DockStyle.Right;
            pnlfondo.Dock = DockStyle.Fill;

            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
            this.UpdateStyles();

            PersonalizarDataGridView(dgvInspectores);
            CentrarYReducirPanel();

            // -------------------LOAD - INTERFAZ

            AsignarEventos(pnlinicio, lblinicio, pic1, () => { AbrirFormulario(new FrmMenusPrincipal()); });
            AsignarEventos(pnlconductores, lblconductores, pic2, () => { AbrirFormulario(new FrmConductores()); });
            AsignarEventos(pnlvehiculos, lblvehiculos, pic3, () => { AbrirFormulario(new FrmVehiculos()); });
            AsignarEventos(pnlmultas, lblmultas, pic4, () => { AbrirFormulario(new FrmMultass()); });
            AsignarEventos(pnloperativos, lbloperativos, pic5, () => { AbrirFormulario(new FrmOperativos()); });
            AsignarEventos(pnlreportes, lblreportes, pic6, () => { AbrirFormulario(new FrmReportes()); });

            // OCULTAR SI NO ES ADMIN ---------- INICIO

            if (clsSesion.Cargo != "Administrador")
            {
                pnlinterfazbottom.Visible = false;
            }

            // OCULTAR SI ES ADMIN ------------- FIN
            // DATOS DE USUSARIO MOSTRADO ------ INICIO
            lblnombreusuario.Text = clsSesion.Usuario;
            lblCargo.Text = clsSesion.Cargo;
            // DATOS DE USUSARIO MOSTRADO ------ FIN

            // CLICK EN USUARIO ---------------- INICIO
            pnlTarjeta.Click += pnlTarjeta_Click;
            lblnombreusuario.Click += pnlTarjeta_Click;
            lblCargo.Click += pnlTarjeta_Click;
            picUsuario.Click += pnlTarjeta_Click;
            // CLICK EN USUARIO ---------------- FIN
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

        // INTERFAZ DGV ------------- FIN


        private async void txtdni_Leave(object sender, EventArgs e)
        {
            if (txtdni.Text.Trim().Length == 8)
            {
                clsReniec_CN reniec = new clsReniec_CN();
                var resultado = await reniec.BuscarPorDNI(txtdni.Text.Trim());

                if (!string.IsNullOrEmpty(resultado.nombres))
                {
                    txtnombres.Text = resultado.nombres;
                    txtapelidos.Text = resultado.apellidoPaterno + " " + resultado.apellidoMaterno;
                }
                else
                {
                    MessageBox.Show("No se encontró información en RENIEC para este DNI.");
                    txtnombres.Clear();
                    txtapelidos.Clear();
                }
            }
        }

        private void btnagregar_Click(object sender, EventArgs e)
        {
            if (
               string.IsNullOrWhiteSpace(txtnombres.Text) ||
               string.IsNullOrWhiteSpace(txtdni.Text) ||
               string.IsNullOrWhiteSpace(txtapelidos.Text) ||
               string.IsNullOrWhiteSpace(txtFinicio.Text) ||
               string.IsNullOrWhiteSpace(txtFfin.Text) ||
               string.IsNullOrWhiteSpace(txtruc.Text) ||
               string.IsNullOrWhiteSpace(cmbCategoria.Text)
               )

            {
                MessageBox.Show("Por favor completa todos los campos.");
                return;
            }
            if (!DateTime.TryParse(txtFinicio.Text, out DateTime fechaInicio))
            {
                MessageBox.Show("Fecha de inicio no es válida.");
                return;
            }

            if (!DateTime.TryParse(txtFfin.Text, out DateTime fechaFin))
            {
                MessageBox.Show("Fecha de fin no es válida.");
                return;
            }

            if (negocio.ExisteRUC(txtruc.Text.Trim()))
            {
                MessageBox.Show("El RUC ingresado ya está registrado. Usa otro diferente.", "RUC duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (negocio.ExisteDNI(txtdni.Text.Trim()))
            {
                MessageBox.Show("El DNI ingresado ya está registrado. Usa otro diferente.", "DNI duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (fechaInicio > fechaFin)
            {
                MessageBox.Show("La fecha de inicio no puede ser mayor que la fecha de fin.", "Fechas inválidas", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var inspector = new clsInspectores_CE
            {

                nombre = txtnombres.Text,
                Apellido = txtapelidos.Text,
                dni = txtdni.Text,
                fecha_in = DateTime.Parse(txtFinicio.Text),
                fecha_fin = DateTime.Parse(txtFfin.Text),
                ruc = txtruc.Text,

                categoria = cmbCategoria.Text,

                Estado = cmbestado.Text
            };
            negocio.mtdAgregarInspector(inspector);

            var auditoriaNegocio = new clsAuditoriaInspectores_CN();
            var nuevaAuditoria = new clsAuditoriaInspectores_CE
            {
                IdUsuario = clsSesion.iduser, // ← Usa el ID del usuario logueado
                IdInspector = negocio.ObtenerUltimoIdInspector(), // ← Último ID insertado
                Accion = "Insertar",
                Descripcion = $"Se registró al inspector con DNI {inspector.dni}"
            };
            auditoriaNegocio.mtdAgregarAuditoria(nuevaAuditoria);

            MessageBox.Show("Inspector registrado correctamente.");
            LimpiarCampos();
            dgvInspectores.DataSource = negocio.mtdObtenerInspectores();
        }

        private void btneditar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtidinspectores.Text))
            {
                MessageBox.Show("Debe seleccionar un registro para editarlo.", "Selecciona un registro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (
               string.IsNullOrWhiteSpace(txtnombres.Text) ||
               string.IsNullOrWhiteSpace(txtdni.Text) ||
               string.IsNullOrWhiteSpace(txtapelidos.Text) ||
               string.IsNullOrWhiteSpace(txtFinicio.Text) ||
               string.IsNullOrWhiteSpace(txtFfin.Text) ||
               string.IsNullOrWhiteSpace(txtruc.Text) ||
               string.IsNullOrWhiteSpace(cmbCategoria.Text)
              )

            {
                MessageBox.Show("Por favor completa todos los campos.");
                return;
            }

            if (!DateTime.TryParse(txtFinicio.Text, out DateTime fechaInicio))
            {
                MessageBox.Show("Fecha de inicio no es válida.");
                return;
            }

            if (!DateTime.TryParse(txtFfin.Text, out DateTime fechaFin))
            {
                MessageBox.Show("Fecha de fin no es válida.");
                return;
            }

            int id = Convert.ToInt32(txtidinspectores.Text);

            if (negocio.ExisteRUCParaOtroInspector(txtruc.Text.Trim(), id))
            {
                MessageBox.Show("Este RUC ya está registrado para otro inspector.", "RUC duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            id = Convert.ToInt32(txtidinspectores.Text);
            if (negocio.ExisteDNIParaOtroInspector(txtdni.Text.Trim(), id))
            {
                MessageBox.Show("Este DNI ya está asignado a otro inspector.", "DNI duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (fechaInicio > fechaFin)
            {
                MessageBox.Show("La fecha de inicio no puede ser mayor que la fecha de fin.", "Fechas inválidas", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var inspector = new clsInspectores_CE
            {
                id_inspector = Convert.ToInt32(txtidinspectores.Text),
                nombre = txtnombres.Text,
                Apellido = txtapelidos.Text,
                dni = txtdni.Text,
                fecha_in = DateTime.Parse(txtFinicio.Text),
                fecha_fin = DateTime.Parse(txtFfin.Text),
                ruc = txtruc.Text,
                categoria = cmbCategoria.Text,
                Estado = cmbestado.Text
            };
            negocio.mtdModificarInspectores(inspector);

            var auditoriaNegocio = new clsAuditoriaInspectores_CN();
            var nuevaAuditoria = new clsAuditoriaInspectores_CE
            {
                IdUsuario = clsSesion.iduser, // ID real del usuario logueado
                IdInspector = inspector.id_inspector,
                Accion = "Modificar",
                Descripcion = $"Se modificaron los datos del inspector con ID {inspector.id_inspector}"
            };
            auditoriaNegocio.mtdAgregarAuditoria(nuevaAuditoria);

            MessageBox.Show("Inspector Modificado correctamente.");
            LimpiarCampos();
            dgvInspectores.DataSource = negocio.mtdObtenerInspectores();
        }

        private void LimpiarCampos()
        {
            txtidinspectores.Clear();
            txtnombres.Clear();
            txtapelidos.Clear();
            txtdni.Clear();
            txtFinicio.Clear();
            txtFfin.Clear();
            txtruc.Clear();
            cmbCategoria.SelectedIndex = -1;
            cmbestado.SelectedIndex = -1;
            txtnombres.Focus();
        }

       
        private void dgvInspectores_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvInspectores.Rows[e.RowIndex];

                txtidinspectores.Text = fila.Cells["ID"].Value.ToString();
                txtnombres.Text = fila.Cells["nombre"].Value.ToString();
                txtapelidos.Text = fila.Cells["Apellido"].Value.ToString();
                txtdni.Text = fila.Cells["dni"].Value.ToString();
                txtFinicio.Text = Convert.ToDateTime(fila.Cells["FechaInicio"].Value).ToString("dd-MM-yyyy");
                txtFfin.Text = fila.Cells["fechafin"].Value == DBNull.Value ? "" : Convert.ToDateTime(fila.Cells["fechafin"].Value).ToString("dd-MM-yyyy");
                cmbCategoria.Text = fila.Cells["categoria"].Value.ToString();
                txtruc.Text = fila.Cells["ruc"].Value.ToString();
                cmbestado.Text = fila.Cells["Estado"].Value.ToString();
            }

        }

        private void btnLimpieza_Click_1(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btnPDF_Click(object sender, EventArgs e)
        {
            // Ruta de pdf
            string rutaPDF = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "ReporteInspectores.pdf");

            // Creación de documento pdf (tamaño y dimensión)
            Document documento = new Document(PageSize.A4.Rotate(), 20, 20, 20, 20); // Horizontal para mejor visualización

            try
            {
                // Iniciar o crear el archivo reportes inspector en la ruta especificada
                PdfWriter.GetInstance(documento, new FileStream(rutaPDF, FileMode.Create));
                documento.Open();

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
                Paragraph titulo = new Paragraph("REPORTE DE INSPECTORES",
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

                // Obtener datos a través de la capa de negocio
                DataTable datosInspectores = negocio.mtdObtenerInspectores();

                if (datosInspectores == null || datosInspectores.Rows.Count == 0)
                {
                    documento.Add(new Paragraph("No hay datos de inspectores para mostrar.",
                        new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 10, iTextSharp.text.Font.ITALIC)));
                }
                else
                {
                    // Crear tabla para los datos (8 columnas)
                    PdfPTable tabla = new PdfPTable(8);
                    tabla.WidthPercentage = 100;

                    // Configurar anchos de columnas
                    float[] anchosColumnas = { 2f, 2f, 0.8f, 1.2f, 1.2f, 1f, 1.2f, 1f };
                    tabla.SetWidths(anchosColumnas);

                    // Estilo para encabezados
                    iTextSharp.text.Font fontHeader = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 9, iTextSharp.text.Font.BOLD, BaseColor.WHITE);
                    BaseColor colorHeader = new BaseColor(51, 102, 153); // Azul oscuro

                    // Agregar encabezados
                    AddCell(tabla, "NOMBRES", fontHeader, colorHeader, Element.ALIGN_CENTER);
                    AddCell(tabla, "APELLIDOS", fontHeader, colorHeader, Element.ALIGN_CENTER);
                    AddCell(tabla, "DNI", fontHeader, colorHeader, Element.ALIGN_CENTER);
                    AddCell(tabla, "FECHA INICIO", fontHeader, colorHeader, Element.ALIGN_CENTER);
                    AddCell(tabla, "FECHA FIN", fontHeader, colorHeader, Element.ALIGN_CENTER);
                    AddCell(tabla, "CATEGORÍA", fontHeader, colorHeader, Element.ALIGN_CENTER);
                    AddCell(tabla, "RUC", fontHeader, colorHeader, Element.ALIGN_CENTER);
                    AddCell(tabla, "ESTADO", fontHeader, colorHeader, Element.ALIGN_CENTER);

                    // Estilo para celdas
                    iTextSharp.text.Font fontBody = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 8);
                    BaseColor colorFilaPar = new BaseColor(240, 240, 240);

                    // Llenar tabla con datos
                    for (int i = 0; i < datosInspectores.Rows.Count; i++)
                    {
                        DataRow row = datosInspectores.Rows[i];
                        BaseColor colorFila = i % 2 == 0 ? colorFilaPar : BaseColor.WHITE;

                        AddCell(tabla, row["nombre"].ToString(), fontBody, colorFila, Element.ALIGN_LEFT);
                        AddCell(tabla, row["Apellido"].ToString(), fontBody, colorFila, Element.ALIGN_LEFT);
                        AddCell(tabla, row["dni"].ToString(), fontBody, colorFila, Element.ALIGN_CENTER);

                        // Formatear fechas
                        string fechaInicio = Convert.ToDateTime(row["fecha_in"]).ToString("dd/MM/yyyy");
                        string fechaFin = row["fecha_fin"] != DBNull.Value ?
                                         Convert.ToDateTime(row["fecha_fin"]).ToString("dd/MM/yyyy") : "VIGENTE";

                        AddCell(tabla, fechaInicio, fontBody, colorFila, Element.ALIGN_CENTER);
                        AddCell(tabla, fechaFin, fontBody, colorFila, Element.ALIGN_CENTER);
                        AddCell(tabla, row["categoria"].ToString(), fontBody, colorFila, Element.ALIGN_CENTER);
                        AddCell(tabla, row["ruc"].ToString(), fontBody, colorFila, Element.ALIGN_CENTER);
                        AddCell(tabla, row["Estado"].ToString(), fontBody, colorFila, Element.ALIGN_CENTER);
                    }

                    documento.Add(tabla);

                    // Total de registros
                    Paragraph total = new Paragraph($"Total de inspectores: {datosInspectores.Rows.Count}",
                        new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 9));
                    total.Alignment = Element.ALIGN_RIGHT;
                    total.SpacingBefore = 10f;
                    documento.Add(total);
                }

                // Pie de página
                Paragraph footer = new Paragraph("Sistema de Control de Transporte - © 2025 SUBGERENCIA DE TRANSPORTE Y SEGURIDAD VIAL MDCGAL",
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
                            mail.Subject = "Reporte de Inspectores - PDF";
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
                // Obtener datos a través de la capa de negocio
                DataTable datosInspectores = negocio.mtdObtenerInspectores();

                if (datosInspectores == null || datosInspectores.Rows.Count == 0)
                {
                    MessageBox.Show("No hay datos de inspectores para exportar.", "Información",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Crear el libro de trabajo Excel
                using (var workbook = new XLWorkbook())
                {
                    // Crear una hoja de cálculo
                    var worksheet = workbook.Worksheets.Add("Inspectores");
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
                    worksheet.Cell(1, 1).Value = "REPORTE DE INSPECTORES";
                    worksheet.Range(1, 1, 1, 8).Merge();
                    worksheet.Row(1).Height = 25;
                    worksheet.Cell(1, 1).Style = titleStyle;

                    // Información de la empresa
                    worksheet.Cell(2, 1).Value = "SUBGERENCIA DE TRANSPORTE Y SEGURIDAD VIAL MDCGAL";
                    worksheet.Cell(3, 1).Value = "RUC: 20123456789";

                    // Fecha de generación
                    worksheet.Cell(2, 8).Value = "Fecha de emisión:";
                    worksheet.Cell(3, 8).Value = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
                    worksheet.Cell(2, 8).Style.Font.Bold = true;
                    worksheet.Cell(3, 8).Style.Font.Italic = true;

                    // Encabezados de columnas
                    var headerStyle = workbook.Style;
                    headerStyle.Font.Bold = true;
                    headerStyle.Font.FontColor = XLColor.White;
                    headerStyle.Fill.BackgroundColor = XLColor.FromArgb(51, 102, 153);
                    headerStyle.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                    // Escribir encabezados
                    worksheet.Cell(5, 1).Value = "NOMBRES";
                    worksheet.Cell(5, 2).Value = "APELLIDOS";
                    worksheet.Cell(5, 3).Value = "DNI";
                    worksheet.Cell(5, 4).Value = "FECHA INICIO";
                    worksheet.Cell(5, 5).Value = "FECHA FIN";
                    worksheet.Cell(5, 6).Value = "CATEGORÍA";
                    worksheet.Cell(5, 7).Value = "RUC";
                    worksheet.Cell(5, 8).Value = "ESTADO";

                    // Aplicar estilo a los encabezados
                    worksheet.Range(5, 1, 5, 8).Style = headerStyle;

                    // Llenar con datos
                    int rowIndex = 6;
                    foreach (DataRow row in datosInspectores.Rows)
                    {
                        worksheet.Cell(rowIndex, 1).Value = row["nombre"].ToString();
                        worksheet.Cell(rowIndex, 2).Value = row["Apellido"].ToString();
                        worksheet.Cell(rowIndex, 3).Value = row["dni"].ToString();

                        // Formatear fechas
                        worksheet.Cell(rowIndex, 4).Value = Convert.ToDateTime(row["fecha_in"]).ToString("dd/MM/yyyy");
                        worksheet.Cell(rowIndex, 5).Value = row["fecha_fin"] != DBNull.Value ?
                                                          Convert.ToDateTime(row["fecha_fin"]).ToString("dd/MM/yyyy") : "VIGENTE";

                        worksheet.Cell(rowIndex, 6).Value = row["categoria"].ToString();
                        worksheet.Cell(rowIndex, 7).Value = row["ruc"].ToString();
                        worksheet.Cell(rowIndex, 8).Value = row["Estado"].ToString();

                        // Alternar colores de fila para mejor legibilidad
                        if (rowIndex % 2 == 0)
                        {
                            worksheet.Range(rowIndex, 1, rowIndex, 8).Style.Fill.BackgroundColor = XLColor.FromArgb(240, 240, 240);
                        }

                        rowIndex++;
                    }

                    // Ajustar anchos de columnas automáticamente
                    worksheet.Columns().AdjustToContents();

                    // Pie de página
                    worksheet.Cell(rowIndex + 1, 1).Value = $"Total de inspectores: {datosInspectores.Rows.Count}";
                    worksheet.Cell(rowIndex + 1, 1).Style.Font.Bold = true;

                    worksheet.Cell(rowIndex + 3, 1).Value = "Sistema de Control de Transporte - © 2025 SUBGERENCIA DE TRANSPORTE Y SEGURIDAD VIAL MDCGAL";
                    worksheet.Range(rowIndex + 3, 1, rowIndex + 3, 8).Merge();
                    worksheet.Cell(rowIndex + 3, 1).Style.Font.Italic = true;
                    worksheet.Cell(rowIndex + 3, 1).Style.Font.FontColor = XLColor.Gray;

                    // Guardar el archivo
                    string rutaExcel = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                                                 $"ReporteInspectores_{DateTime.Now:yyyyMMddHHmmss}.xlsx");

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

        private void btnAuditoriaInspectores_Click(object sender, EventArgs e)
        {
            Auditoria.FrmAuditoriaInspectores frm = new Auditoria.FrmAuditoriaInspectores();
            frm.ShowDialog();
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

        private void pnlTarjeta_Click(object sender, EventArgs e)
        {
            FrmUsuario frm = new FrmUsuario();
            this.Hide();
            frm.ShowDialog();
        }

        private void pnlcerrar_Click(object sender, EventArgs e)
        {
            FrmAcceso frm = new FrmAcceso();
            this.Hide();
            frm.ShowDialog();
        }

        private void lblcerrar_Click(object sender, EventArgs e)
        {
            FrmAcceso frm = new FrmAcceso();
            this.Hide();
            frm.ShowDialog();
        }

        private void pic8_Click(object sender, EventArgs e)
        {
            FrmAcceso frm = new FrmAcceso();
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
        //BOTONES FLOTANTES FUNCION ------------------------------------------------- FIN
    }
}
