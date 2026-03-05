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
using PGII_CONTROL_DE_TRANSPORTE;
using PGII_CONTROL_DE_TRANSPORTE.Vehiculos;
using ClosedXML.Excel;
using PGII_CONTROL_DE_TRANSPORTE.FrmUsuarios;
using PGII_CONTROL_DE_TRANSPORTE.Estadistica;
using PGII_CONTROL_DE_TRANSPORTE.Auditoria;
using clsEntidad.clsEntidad;
using clsDatos;
using System.Net.Mail;
using System.Net;

namespace PGII_CONTROL_DE_TRANSPORTE
{
    public partial class FrmReportes : Form
    {
        private clsReporte_CN negocio = new clsReporte_CN();
        private int? idReporteSeleccionado = null;

        public FrmReportes()
        {
            InitializeComponent();
            ConfigurarComboEstado();
            CargarReportes();
            this.Load += FrmReportes_Load;
        

        }
        private void FrmReportes_Load(object sender, EventArgs e)
        {
            dgvReportes.CellClick += dgvReportes_CellClick;
            
            CargarReportes();
            AjustarColumnasDataGridView();
            this.WindowState = FormWindowState.Maximized;
            dgvReportes.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlinterfaz.Dock = DockStyle.Left;
            pnltop.Dock = DockStyle.Top;
            pnlfondo.Dock = DockStyle.Fill;
            pnlregistro.Dock = DockStyle.Right;
            pnlfondo.Dock = DockStyle.Fill;

            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
            this.UpdateStyles();

            PersonalizarDataGridView(dgvReportes);
            CentrarYReducirPanel();

            // -------------------LOAD - INTERFAZ

            AsignarEventos(pnlinicio, lblinicio, pic1, () => { AbrirFormulario(new FrmMenusPrincipal()); });
            AsignarEventos(pnlconductores, lblconductores, pic2, () => { AbrirFormulario(new FrmConductores()); });
            AsignarEventos(pnlvehiculos, lblvehiculos, pic3, () => { AbrirFormulario(new FrmVehiculos()); });
            AsignarEventos(pnlmultas, lblmultas, pic4, () => { AbrirFormulario(new FrmMultass()); });
            AsignarEventos(pnloperativos, lbloperativos, pic5, () => { AbrirFormulario(new FrmOperativos()); });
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



        private void ConfigurarComboEstado()
        {
            cbEstado.Items.Clear();
            cbEstado.Items.Add("PENDIENTE");
            cbEstado.Items.Add("APROBADO");
            cbEstado.Items.Add("NO APROBADO");
            cbEstado.SelectedIndex = 0;
        }
        private void CargarReportes()
        {

            try
            {
                AjustarColumnasDataGridView();
                dgvReportes.DataSource = negocio.mtdListarReportes();

                // Obtener datos
                var datos = negocio.mtdListarReportes();

                // Asignar al DataGridView
                dgvReportes.DataSource = datos;

                // Ajustar automáticamente el ancho de las columnas al contenido
                dgvReportes.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar reportes: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AjustarColumnasDataGridView()
        {// Limpiar columnas existentes
            dgvReportes.Columns.Clear();

            // Configurar para que no genere columnas automáticamente
            dgvReportes.AutoGenerateColumns = false;
            dgvReportes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "id_Reporte",
                DataPropertyName = "id_Reporte", // ← ¡Debe coincidir con el DataSource!
                HeaderText = "ID Reporte",
                Visible = false
            });


            // 2. Columna Fecha
            dgvReportes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Fecha",
                DataPropertyName = "Fecha",
                HeaderText = "Fecha",
                Width = 100,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "dd/MM/yyyy",
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });

            // 3. Columna Hora
            dgvReportes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Hora",
                DataPropertyName = "Hora",
                HeaderText = "Hora",
                Width = 80,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });

            // 4. Columna Ubicación
            dgvReportes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Ubicacion",
                DataPropertyName = "Ubicacion",
                HeaderText = "Ubicación",
                Width = 150,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleLeft
                }
            });

            // 5. Columna Descripción
            dgvReportes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Descripcion",
                DataPropertyName = "Descripcion",
                HeaderText = "Descripción",
                Width = 200,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleLeft,
                    WrapMode = DataGridViewTriState.True
                }
            });

            // 6. Columna DNI Inspector
            dgvReportes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "DNI_Inspector",
                DataPropertyName = "DNI_Inspector",
                HeaderText = "DNI Inspector",
                Width = 100,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });

            // 7. Columna Inspector (nombre completo)
            dgvReportes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Inspector",
                DataPropertyName = "Inspector",
                HeaderText = "Inspector",
                Width = 150,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleLeft
                }
            });

            // 8. Columna Placa Vehículo
            dgvReportes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Placa_Vehiculo",
                DataPropertyName = "Placa_Vehiculo",
                HeaderText = "Placa Vehículo",
                Width = 100,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });

            // 9. Columna Evidencia (foto/video)
            dgvReportes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "foto_video",
                DataPropertyName = "foto_video",
                HeaderText = "Evidencia",
                Width = 80,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });

            // 10. Columna Estado Revisión
            dgvReportes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "estado_revision",
                DataPropertyName = "estado_revision",
                HeaderText = "Estado",
                Width = 100,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });

            // 11. Columna ID Inspector (oculta)
            dgvReportes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "id_inspector",
                DataPropertyName = "id_inspector",
                HeaderText = "ID Inspector",
                Visible = false
            });

            // 12. Columna ID Vehículo (oculta)
            dgvReportes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "id",
                DataPropertyName = "id",
                HeaderText = "ID Vehículo",
                Visible = false
            });

            // 13. Columna Cargo Inspector (oculta)
            dgvReportes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Cargo_Inspector",
                DataPropertyName = "Cargo_Inspector",
                HeaderText = "Cargo Inspector",
                Visible = false
            });

            // Configurar estilo de las cabeceras
            dgvReportes.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(47, 72, 109),
                ForeColor = Color.White,
                Font = new System.Drawing.Font("Segoe UI", 9, FontStyle.Bold),
                Alignment = DataGridViewContentAlignment.MiddleCenter
            };

            // Configurar selección de fila completa
            dgvReportes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReportes.MultiSelect = false;
            dgvReportes.RowHeadersVisible = false;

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

        private void btnPDF_Click(object sender, EventArgs e)
        {
            // Ruta de pdf
            string rutaPDF = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "Reporte_Inspecciones.pdf");

            // Creación de documento pdf (tamaño y dimensión)
            Document documento = new Document(PageSize.A4.Rotate(), 15, 15, 15, 15);

            try
            {
                // Iniciar o crear el archivo reportes en la ruta especificada
                PdfWriter.GetInstance(documento, new FileStream(rutaPDF, FileMode.Create));
                documento.Open();

                //logo 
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
                Paragraph titulo = new Paragraph("REPORTE DE INSPECCIONES VEHICULARES",
                    new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 16, iTextSharp.text.Font.BOLD, BaseColor.DARK_GRAY));
                titulo.Alignment = Element.ALIGN_CENTER;
                titulo.SpacingAfter = 10f;
                documento.Add(titulo);

                // Información de la empresa
                Paragraph empresa = new Paragraph("SUBGERENCIA DE TRANSPORTE Y SEGURIDAD VIAL MDCGAL \nRUC: 20123456789",
                    new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 8));
                empresa.Alignment = Element.ALIGN_LEFT;
                documento.Add(empresa);

                // Fecha de generación
                Paragraph fecha = new Paragraph($"Fecha de emisión: {DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")}",
                    new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 8));
                fecha.Alignment = Element.ALIGN_RIGHT;
                documento.Add(fecha);

                documento.Add(new Paragraph("\n"));

                // Obtener datos a través del método mtdListarReportes()
                DataTable datosReportes = negocio.mtdListarReportes();

                if (datosReportes == null || datosReportes.Rows.Count == 0)
                {
                    documento.Add(new Paragraph("No hay reportes de inspección para mostrar.",
                        new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 10, iTextSharp.text.Font.ITALIC)));
                }
                else
                {
                    // Crear tabla para los datos (8 columnas)
                    PdfPTable tabla = new PdfPTable(8);
                    tabla.WidthPercentage = 100;
                    tabla.SetWidths(new float[] { 0.8f, 0.8f, 0.8f, 1.5f, 2f, 1.2f, 1.2f, 1f });

                    // Estilo para encabezados
                    iTextSharp.text.Font fontHeader = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 8, iTextSharp.text.Font.BOLD, BaseColor.WHITE);
                    BaseColor colorHeader = new BaseColor(51, 102, 153); // Azul oscuro

                    // Agregar encabezados
                    AddCell(tabla, "FECHA", fontHeader, colorHeader, Element.ALIGN_CENTER);
                    AddCell(tabla, "HORA", fontHeader, colorHeader, Element.ALIGN_CENTER);
                    AddCell(tabla, "UBICACIÓN", fontHeader, colorHeader, Element.ALIGN_CENTER);
                    AddCell(tabla, "VEHÍCULO", fontHeader, colorHeader, Element.ALIGN_CENTER);
                    AddCell(tabla, "DESCRIPCIÓN", fontHeader, colorHeader, Element.ALIGN_CENTER);
                    AddCell(tabla, "INSPECTOR", fontHeader, colorHeader, Element.ALIGN_CENTER);
                    AddCell(tabla, "EVIDENCIA", fontHeader, colorHeader, Element.ALIGN_CENTER);
                    AddCell(tabla, "ESTADO", fontHeader, colorHeader, Element.ALIGN_CENTER);

                    // Estilo para celdas
                    iTextSharp.text.Font fontBody = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 7);
                    BaseColor colorFilaPar = new BaseColor(240, 240, 240);

                    // Llenar tabla con datos
                    for (int i = 0; i < datosReportes.Rows.Count; i++)
                    {
                        DataRow row = datosReportes.Rows[i];
                        BaseColor colorFila = i % 2 == 0 ? colorFilaPar : BaseColor.WHITE;

                        // Formatear fecha y hora
                        string fechaReporte = row["Fecha"] != DBNull.Value ?
                                            Convert.ToDateTime(row["Fecha"]).ToString("dd/MM/yyyy") : "";
                        string horaReporte = row["Hora"] != DBNull.Value ?
                                TimeSpan.Parse(row["Hora"].ToString()).ToString(@"hh\:mm") : "";

                        AddCell(tabla, fechaReporte, fontBody, colorFila, Element.ALIGN_CENTER);
                        AddCell(tabla, horaReporte, fontBody, colorFila, Element.ALIGN_CENTER);
                        AddCell(tabla, row["Ubicacion"].ToString(), fontBody, colorFila, Element.ALIGN_LEFT);

                        // Obtener datos del vehículo (asumiendo que viene en el DataTable)
                        AddCell(tabla, row["Placa_Vehiculo"]?.ToString() ?? "N/A", fontBody, colorFila, Element.ALIGN_CENTER);
                        AddCell(tabla, row["Descripcion"].ToString(), fontBody, colorFila, Element.ALIGN_LEFT);

                        // Obtener nombre inspector (asumiendo que viene en el DataTable)
                        AddCell(tabla, row["Inspector"]?.ToString() ?? "N/A", fontBody, colorFila, Element.ALIGN_LEFT);

                        // Mostrar si tiene evidencia o no
                        AddCell(tabla, string.IsNullOrEmpty(row["foto_video"]?.ToString()) ? "NO" : "SI",
                              fontBody, colorFila, Element.ALIGN_CENTER);

                        AddCell(tabla, row["estado_revision"].ToString(), fontBody, colorFila, Element.ALIGN_CENTER);
                    }

                    documento.Add(tabla);

                    // Total de registros
                    Paragraph total = new Paragraph($"Total de inspecciones: {datosReportes.Rows.Count}",
                        new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 9));
                    total.Alignment = Element.ALIGN_RIGHT;
                    total.SpacingBefore = 10f;
                    documento.Add(total);
                }

                // Pie de página
                Paragraph footer = new Paragraph("Sistema de Control de Transporte - © 2025 SUBGERENCIA DE TRANSPORTE Y SEGURIDAD VIAL MDCGAL",
                    new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 8, iTextSharp.text.Font.ITALIC, BaseColor.GRAY));
                footer.Alignment = Element.ALIGN_CENTER;
                footer.SpacingBefore = 15f;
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
                            mail.Subject = "Reporte de Incidencias - PDF";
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
                // Obtener datos a través del método mtdListarReportes()
                DataTable datosReportes = negocio.mtdListarReportes();

                if (datosReportes == null || datosReportes.Rows.Count == 0)
                {
                    MessageBox.Show("No hay reportes de inspección para exportar.", "Información",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Crear el libro de trabajo Excel
                using (var workbook = new XLWorkbook())
                {
                    // Crear una hoja de cálculo
                    var worksheet = workbook.Worksheets.Add("Inspecciones");
                    //logo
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
                    worksheet.Cell(1, 1).Value = "REPORTE DE INSPECCIONES VEHICULARES";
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
                    worksheet.Cell(5, 1).Value = "FECHA";
                    worksheet.Cell(5, 2).Value = "HORA";
                    worksheet.Cell(5, 3).Value = "UBICACIÓN";
                    worksheet.Cell(5, 4).Value = "VEHÍCULO";
                    worksheet.Cell(5, 5).Value = "DESCRIPCIÓN";
                    worksheet.Cell(5, 6).Value = "INSPECTOR";
                    worksheet.Cell(5, 7).Value = "EVIDENCIA";
                    worksheet.Cell(5, 8).Value = "ESTADO";

                    // Aplicar estilo a los encabezados
                    worksheet.Range(5, 1, 5, 8).Style = headerStyle;

                    // Llenar con datos
                    int rowIndex = 6;
                    foreach (DataRow row in datosReportes.Rows)
                    {
                        // Formatear fecha y hora
                        worksheet.Cell(rowIndex, 1).Value = row["Fecha"] != DBNull.Value ?
                                                          Convert.ToDateTime(row["Fecha"]).ToString("dd/MM/yyyy") : "";
                        string horaReporte = row["Hora"] != DBNull.Value ?
TimeSpan.Parse(row["Hora"].ToString()).ToString(@"hh\:mm") : "";

                        worksheet.Cell(rowIndex, 3).Value = row["Ubicacion"].ToString();

                        // Obtener datos del vehículo (asumiendo que viene en el DataTable)
                        worksheet.Cell(rowIndex, 4).Value = row["Placa_Vehiculo"]?.ToString() ?? "N/A";
                        worksheet.Cell(rowIndex, 5).Value = row["Descripcion"].ToString();

                        // Obtener nombre inspector (asumiendo que viene en el DataTable)
                        worksheet.Cell(rowIndex, 6).Value = row["Inspector"]?.ToString() ?? "N/A";

                        // Mostrar si tiene evidencia o no
                        worksheet.Cell(rowIndex, 7).Value = string.IsNullOrEmpty(row["foto_video"]?.ToString()) ? "NO" : "SI";
                        worksheet.Cell(rowIndex, 8).Value = row["estado_revision"].ToString();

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
                    worksheet.Cell(rowIndex + 1, 1).Value = $"Total de inspecciones: {datosReportes.Rows.Count}";
                    worksheet.Cell(rowIndex + 1, 1).Style.Font.Bold = true;

                    worksheet.Cell(rowIndex + 3, 1).Value = "Sistema de Control de Transporte - © 2025 SUBGERENCIA DE TRANSPORTE Y SEGURIDAD VIAL MDCGAL";
                    worksheet.Range(rowIndex + 3, 1, rowIndex + 3, 8).Merge();
                    worksheet.Cell(rowIndex + 3, 1).Style.Font.Italic = true;
                    worksheet.Cell(rowIndex + 3, 1).Style.Font.FontColor = XLColor.Gray;

                    // Guardar el archivo
                    string rutaExcel = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                                                 $"ReporteInspecciones_{DateTime.Now:yyyyMMddHHmmss}.xlsx");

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
            cell.Padding = 4;
            cell.BorderWidth = 0.5f;
            cell.BorderColor = new BaseColor(200, 200, 200);
            table.AddCell(cell);
        }

        private void btnagregar_Click(object sender, EventArgs e)
        {
            if (mtdValidarCampos())
            {
                var reporte = new clsReporte_CE
                {
                    Fecha = txtFecha.Value.Date,
                    Hora = TimeSpan.Parse(txthora.Text),
                    Ubicacion = txtUbicacion.Text,
                    Descripcion = txtdescripcion.Text,
                    DNI_Inspector = txtDni.Text, // Usamos DNI en lugar de ID
                    Placa_Vehiculo = txtPlaca.Text, // Usamos placa en lugar de ID
                    Foto_Video = txtplacavehiculo.Text,
                    Estado_Revision = cbEstado.SelectedItem.ToString()
                };

                try
                {
                    negocio.mtdAgregarReporte(reporte);
                    MessageBox.Show("Reporte agregado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    mtdLimpiarForm();
                    ActualizarVistaReportes(); // Usar el método de actualización

                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al agregar reporte: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void mtdLimpiarForm()
        {
            txtid.Clear();
            txtFecha.Value = DateTime.Now;
            txthora.Text = "00:00";
            txtUbicacion.Clear();
            txtdescripcion.Clear();
            txtDni.Clear();
            txtPlaca.Clear();
            
            txtplacavehiculo.Clear();
            cbEstado.SelectedIndex = 0;
            idReporteSeleccionado = null;
        }
        


        private bool mtdValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtUbicacion.Text) ||
        string.IsNullOrWhiteSpace(txtdescripcion.Text) ||
        string.IsNullOrWhiteSpace(txtDni.Text) ||
        string.IsNullOrWhiteSpace(txtPlaca.Text) ||
        string.IsNullOrWhiteSpace(txthora.Text))
            {
                MessageBox.Show("Todos los campos son obligatorios", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!TimeSpan.TryParse(txthora.Text, out _))
            {
                MessageBox.Show("Formato de hora inválido. Use HH:mm", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void dgvReportes_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dgvReportes.Columns["id_Reporte"] != null)
                dgvReportes.Columns["id_Reporte"].Visible = false;
        }
        private void dgvReportes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            {
                if (e.RowIndex < 0) return;

                try
                {
                    DataGridViewRow row = dgvReportes.Rows[e.RowIndex];

                    // Verifica que las columnas existan
                    if (row.Cells["id_Reporte"] == null || row.Cells["Fecha"] == null /* otras columnas */)
                    {
                        MessageBox.Show("Las columnas del DataGridView no están configuradas correctamente");
                        return;
                    }

                    idReporteSeleccionado = Convert.ToInt32(row.Cells["id_Reporte"].Value);
                    txtid.Text = idReporteSeleccionado.ToString();
                    txtFecha.Value = Convert.ToDateTime(row.Cells["Fecha"].Value);
                    txthora.Text = row.Cells["Hora"].Value?.ToString() ?? "00:00";
                    txtUbicacion.Text = row.Cells["Ubicacion"].Value?.ToString() ?? "";
                    txtdescripcion.Text = row.Cells["Descripcion"].Value?.ToString() ?? "";
                    txtDni.Text = row.Cells["DNI_Inspector"].Value?.ToString() ?? "";
                    txtPlaca.Text = row.Cells["Placa_Vehiculo"].Value?.ToString() ?? "";

                    string estado = row.Cells["estado_revision"].Value?.ToString() ?? "PENDIENTE";
                    cbEstado.SelectedItem = estado;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al cargar datos: {ex.Message}", "Error",
                                   MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void ActualizarVistaReportes()
        {
            try
            {
                var datosActualizados = negocio.mtdListarReportes();
                dgvReportes.DataSource = null; // Limpiar primero
                dgvReportes.DataSource = datosActualizados;
                dgvReportes.Refresh(); // Forzar refresco visual
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al actualizar la vista: {ex.Message}", "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btneditar_Click(object sender, EventArgs e)
        {

            if (idReporteSeleccionado == null)
            {
                MessageBox.Show("Seleccione un reporte para editar", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (mtdValidarCampos())
            {
                var reporte = new clsReporte_CE
                {
                    Id_Reporte = idReporteSeleccionado.Value,
                    Fecha = txtFecha.Value.Date,
                    Hora = TimeSpan.Parse(txthora.Text),
                    Ubicacion = txtUbicacion.Text,
                    Descripcion = txtdescripcion.Text,
                    DNI_Inspector = txtDni.Text, // Usamos DNI en lugar de ID
                    Placa_Vehiculo = txtPlaca.Text, // Usamos placa en lugar de ID
                    Foto_Video = txtplacavehiculo.Text,
                    Estado_Revision = cbEstado.SelectedItem.ToString()
                };

                try
                {
                    negocio.mtdModificarReporte(reporte);
                    MessageBox.Show("Reporte actualizado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    mtdLimpiarForm();
                    ActualizarVistaReportes(); // Usar el método de actualización

                    idReporteSeleccionado = null;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al actualizar reporte: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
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

        private void pic8_Click(object sender, EventArgs e)
        {
            FrmAcceso frm = new FrmAcceso();
            this.Hide();
            frm.ShowDialog();
        }

        private void btnusuariodatos_Click(object sender, EventArgs e)
        {
            FrmUsuario frm = new FrmUsuario();
            this.Hide();
            frm.ShowDialog();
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

        private void pnlTarjeta_Click(object sender, EventArgs e)
        {
            FrmUsuario frm = new FrmUsuario();
            this.Hide();
            frm.ShowDialog();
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

        private void cbEstado_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label14_Click(object sender, EventArgs e)
        {

        }

        private void lblcerrar_Click_1(object sender, EventArgs e)
        {
            FrmAcceso frm = new FrmAcceso();
            this.Hide();
            frm.ShowDialog();

        }

        private void pic8_Click_1(object sender, EventArgs e)
        {
            FrmAcceso frm = new FrmAcceso();
            this.Hide();
            frm.ShowDialog();
        }
        //BOTONES FLOTANTES FUNCION ------------------------------------------------- FIN

        //BOTONES FLOTANTES FUNCION ------------------------------------------------- FIN
    }
}
