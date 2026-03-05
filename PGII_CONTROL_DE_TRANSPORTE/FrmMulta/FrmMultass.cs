using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using clsNegocio;
using clsEntidad;
using PGII_CONTROL_DE_TRANSPORTE.Vehiculos;
using PGII_CONTROL_DE_TRANSPORTE.FrmMulta;
using iTextSharp.text.pdf;
using iTextSharp.text;
using System.IO;
using ClosedXML.Excel;
using PGII_CONTROL_DE_TRANSPORTE.FrmInspector;
using PGII_CONTROL_DE_TRANSPORTE.FrmUsuarios;
using PGII_CONTROL_DE_TRANSPORTE.Estadistica;
using PGII_CONTROL_DE_TRANSPORTE.Auditoria;
using System.Net.Mail;
using System.Net;


namespace PGII_CONTROL_DE_TRANSPORTE
{
    public partial class FrmMultass : Form
    {
        private clsMulta_CN negocioMulta = new clsMulta_CN();
       

        public clsMulta_CE MultaSeleccionada { get; set; }
        public FrmMultass()
        {
            InitializeComponent();
            negocioMulta = new clsMulta_CN();
            this.Load += FrmMultass_Load;
        }


        private void FrmMultass_Load(object sender, EventArgs e)
        {
            txtidCon.Visible = false;
            txtidIns.Visible = false;
            dgvMultas.CellClick += dgvMultas_CellClick;


            this.txtidCon.Leave += txtidCon_Leave;

            this.WindowState = FormWindowState.Maximized;
            dgvMultas.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            pnlinterfaz.Dock = DockStyle.Left;
            pnltop.Dock = DockStyle.Top;
            pnlfondo.Dock = DockStyle.Fill;
            pnlregistro.Dock = DockStyle.Right;
            pnlfondo.Dock = DockStyle.Fill;

            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
            this.UpdateStyles();

            dgvMultas.DataSource = negocioMulta.mtdObtenerMultas();
            OcultarColumnas();

            PersonalizarDataGridView(dgvMultas);
            CentrarYReducirPanel();


            // -------------------LOAD - INTERFAZ

            AsignarEventos(pnlinicio, lblinicio, pic1, () => { AbrirFormulario(new FrmMenusPrincipal()); });
            AsignarEventos(pnlconductores, lblconductores, pic2, () => { AbrirFormulario(new FrmConductores()); });
            AsignarEventos(pnlvehiculos, lblvehiculos, pic3, () => { AbrirFormulario(new FrmVehiculos()); });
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

        private void BuscarInspectorPorID(string idTexto)
        {
            if (!int.TryParse(idTexto, out int id)) return;

            clsInspectores_CN negocio = new clsInspectores_CN();
            DataTable dt = negocio.ObtenerInspectorPorID(id);
            if (dt.Rows.Count > 0)
            {
                txtDNIINS.Text = dt.Rows[0]["dni"].ToString();
                txtnombreIns.Text = dt.Rows[0]["nombre"].ToString();
            }
            else
            {
                txtDNIINS.Clear();
                txtnombreIns.Clear();
                // Opcional: mostrar mensaje
            }
        }
        private void BuscarConductorPorID(string idTexto)
        {
            if (int.TryParse(idTexto, out int id))
            {
                clsConductor_CN negocio = new clsConductor_CN();
                DataTable dt = negocio.ObtenerConductorPorID(id);
                if (dt.Rows.Count > 0)
                {
                    txtDNICon.Text = dt.Rows[0]["dni"].ToString();
                    txtnombreCon.Text = dt.Rows[0]["nombre"].ToString();
                }
                else
                {
                    txtDNICon.Clear();
                    txtnombreCon.Clear();
                }
            }
        }
        private void txtidCon_Leave(object sender, EventArgs e)
        {
            if (int.TryParse(txtidCon.Text.Trim(), out int id))
            {
                BuscarConductorPorID(txtidCon.Text); txtnombreCon.Clear();
                
            }
        }
        private void OcultarColumnas()
        {
           
            if   (dgvMultas.Columns["DniInspector"] != null)
                dgvMultas.Columns["DniInspector"].Visible = false;

            if (dgvMultas.Columns["id_Multas"] != null)
                dgvMultas.Columns["id_Multas"].Visible = false;

            if (dgvMultas.Columns["id_conductor"] != null)
                dgvMultas.Columns["id_conductor"].Visible = false;

            if (dgvMultas.Columns["id_inspector"] != null)
                dgvMultas.Columns["id_inspector"].Visible = false;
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

    
        private void btnagregar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtidCon.Text) ||
                    string.IsNullOrWhiteSpace(txtidIns.Text) ||
                    string.IsNullOrWhiteSpace(cmbDeposito.Text) ||
                    string.IsNullOrWhiteSpace(txtobservacion.Text) ||
                    string.IsNullOrWhiteSpace(txtuit.Text) ||
                    string.IsNullOrWhiteSpace(txtFecha.Text) ||
                    string.IsNullOrWhiteSpace(txtcodigo.Text) ||
                    string.IsNullOrWhiteSpace(txtestado.Text))
                {
                    MessageBox.Show("Por favor complete todos los campos obligatorios.");
                    return;
                }
                clsMulta_CE multa = new clsMulta_CE
                {
                    id_inspector = int.Parse(txtidIns.Text),
                    IdConductor = int.Parse(txtidCon.Text),
                    CodigoMulta = txtcodigo.Text,
                    ValorUIT = txtuit.Text,
                    FechaMulta = DateTime.Parse(txtFecha.Text),
                    Observaciones = txtobservacion.Text,
                    VehiDeposito = cmbDeposito.Text,
                    EstadoMulta = txtestado.Text


                };

             
                negocioMulta.mtdAgregarMulta(multa);

                MessageBox.Show("¡Multa guardada correctamente!");

                // Registro de auditoría de multas
                var auditoria = new clsAuditoriaMultas_CE
                {
                    IdUsuario = clsSesion.iduser,
                    IdMulta = negocioMulta.ObtenerUltimoIdMulta(), // Asegúrate de tener este método creado como en inspectores
                    Accion = "Insertar",
                    Descripcion = $"Se registró una nueva multa con código {multa.CodigoMulta}"
                };

                var auditoriaCN = new clsAuditoriaMultas_CN();
                auditoriaCN.mtdAgregarAuditoria(auditoria);

                dgvMultas.DataSource = negocioMulta.mtdObtenerMultas();

            }
            catch (FormatException ex)
            {
                MessageBox.Show("Formato incorrecto en uno de los campos: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error al guardar: " + ex.Message);
            }
        }

        private void txtDNICon_Leave(object sender, EventArgs e)
        {
            string dni = txtDNICon.Text.Trim();
            if (!string.IsNullOrEmpty(dni))
            {
                clsConductor_CN negocioConductor = new clsConductor_CN();
                DataTable dt = negocioConductor.ObtenerConductorPorDNI(dni);

                if (dt.Rows.Count > 0)
                {
                    txtidCon.Text = dt.Rows[0]["id_conductor"].ToString();
                    txtnombreCon.Text = dt.Rows[0]["nombre"].ToString();
                }
                else
                {
                    MessageBox.Show("Conductor no encontrado con ese DNI.");
                    txtidCon.Clear();
                    txtnombreCon.Clear();
                    txtDNICon.Focus();
                }
            }
        }

        private void txtDNIINS_Leave(object sender, EventArgs e)
        {
            string dni = txtDNIINS.Text.Trim();
            if (!string.IsNullOrEmpty(dni))
            {
                clsInspectores_CN negocioInspector = new clsInspectores_CN();
                DataTable dt = negocioInspector.ObtenerInspectorPorDNI(dni);

                if (dt.Rows.Count > 0)
                {
                    txtidIns.Text = dt.Rows[0]["id_inspector"].ToString();
                    txtnombreIns.Text = dt.Rows[0]["nombre"].ToString();
                }
                else
                {
                    MessageBox.Show("Inspector no encontrado con ese DNI.");
                    txtidIns.Clear();
                    txtnombreIns.Clear();
                    txtDNIINS.Focus();
                }
            }
        }

        private void btnbusqueda_Click(object sender, EventArgs e)
        {
            using (FrmListasMultas frmLista = new FrmListasMultas())
            {
                if (frmLista.ShowDialog() == DialogResult.OK)
                {
                    MultaSeleccionada = frmLista.MultaSeleccionada;

                    // Llenar los campos directamente en el formulario actual
                    txtcodigo.Text = MultaSeleccionada.Codigo;
                    txtuit.Text = MultaSeleccionada.Uit;
                    txtobservacion.Text = MultaSeleccionada.Gravedad;
                }
            }
        }

  
        private void pnlfondo_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btneditar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtid.Text))
                {
                    MessageBox.Show("El ID de la multa no puede estar vacío.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (!int.TryParse(txtid.Text, out int idMulta))
                {
                    MessageBox.Show("El ID de la multa debe ser un número válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                // Crear instancia de clase de negocio
                clsMulta_CN negocio = new clsMulta_CN();

                // Crear objeto con datos de la multa desde controles del formulario
                clsMulta_CE multa = new clsMulta_CE
                {
                    IdMultas = idMulta,
                    id_inspector = int.Parse(txtidIns.Text),
                    IdConductor = int.Parse(txtidCon.Text),
                    CodigoMulta = txtcodigo.Text,
                    ValorUIT = txtuit.Text,
                    FechaMulta = DateTime.Parse(txtFecha.Text),
                    Observaciones = txtobservacion.Text,
                    VehiDeposito = cmbDeposito.Text,
                    EstadoMulta = txtestado.Text
                };

                // Llamar al método para actualizar
                negocio.mtdActualizarMulta(multa);

                MessageBox.Show("Multa actualizada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Registro de auditoría de multas
                var auditoria = new clsAuditoriaMultas_CE
                {
                    IdUsuario = clsSesion.iduser,
                    IdMulta = multa.IdMultas, // Ya tienes este ID
                    Accion = "Modificar",
                    Descripcion = $"Se modificó la multa con código {multa.CodigoMulta}"
                };

                var auditoriaCN = new clsAuditoriaMultas_CN();
                auditoriaCN.mtdAgregarAuditoria(auditoria);

                dgvMultas.DataSource = negocio.mtdObtenerMultas();
               
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar multa: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void dgvMultas_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            if (dgvMultas.CurrentRow == null)
            {
                MessageBox.Show("Selecciona un Inspector para editar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Obtener datos del inspector seleccionado desde el DataGridView
            txtid.Text= dgvMultas.CurrentRow.Cells["id_Multas"].Value?.ToString() ?? "";
            txtidIns.Text = dgvMultas.CurrentRow.Cells["id_inspector"].Value?.ToString() ?? "";
            txtidCon.Text = dgvMultas.CurrentRow.Cells["id_Conductor"].Value?.ToString() ?? "";
            txtcodigo.Text = dgvMultas.CurrentRow.Cells["codigo_Multa"].Value?.ToString() ?? "";
            txtuit.Text = dgvMultas.CurrentRow.Cells["valor_uit"].Value?.ToString() ?? "";
            txtFecha.Text = Convert.ToDateTime(dgvMultas.CurrentRow.Cells["fecha_multa"].Value).ToString();
            txtobservacion.Text = dgvMultas.CurrentRow.Cells["Observaciones"].Value?.ToString() ?? "";
            cmbDeposito.Text = dgvMultas.CurrentRow.Cells["Vehi_Deposito"].Value?.ToString() ?? "";
            txtestado.Text = dgvMultas.CurrentRow.Cells["Estado_Multa"].Value?.ToString() ?? "";
            txtcodigo.Text = dgvMultas.CurrentRow.Cells["codigo_Multa"].Value?.ToString() ?? "";

            BuscarConductorPorID(txtidCon.Text);
            BuscarInspectorPorID(txtidIns.Text);


        }

        private void btnPDF_Click(object sender, EventArgs e)
        {
            // Ruta de pdf
            string rutaPDF = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "ReporteMultas.pdf");

            // Creación de documento pdf (tamaño y dimensión)
            Document documento = new Document(PageSize.A4.Rotate(), 15, 15, 15, 15);

            try
            {
                // Iniciar o crear el archivo reportes multas en la ruta especificada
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
                Paragraph titulo = new Paragraph("REPORTE DE MULTAS",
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

                // Obtener datos a través del método mtdObtenerMultas()
                DataTable datosMultas = negocioMulta.mtdObtenerMultas();

                if (datosMultas == null || datosMultas.Rows.Count == 0)
                {
                    documento.Add(new Paragraph("No hay datos de multas para mostrar.",
                        new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 10, iTextSharp.text.Font.ITALIC)));
                }
                else
                {
                    // Crear tabla para los datos (9 columnas)
                    PdfPTable tabla = new PdfPTable(9);
                    tabla.WidthPercentage = 100;
                    tabla.SetWidths(new float[] { 0.8f, 1f, 1.2f, 1f, 1f, 1.2f, 2f, 1f, 1f });

                    // Estilo para encabezados
                    iTextSharp.text.Font fontHeader = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 8, iTextSharp.text.Font.BOLD, BaseColor.WHITE);
                    BaseColor colorHeader = new BaseColor(51, 102, 153); // Azul oscuro

                    // Agregar encabezados
                    AddCell(tabla, "CÓDIGO", fontHeader, colorHeader, Element.ALIGN_CENTER);
                    AddCell(tabla, "FECHA", fontHeader, colorHeader, Element.ALIGN_CENTER);
                    AddCell(tabla, "CONDUCTOR", fontHeader, colorHeader, Element.ALIGN_CENTER);
                    AddCell(tabla, "DEPÓSITO", fontHeader, colorHeader, Element.ALIGN_CENTER);
                    AddCell(tabla, "ESTADO", fontHeader, colorHeader, Element.ALIGN_CENTER);
                    AddCell(tabla, "INSPECTOR", fontHeader, colorHeader, Element.ALIGN_CENTER);
                    AddCell(tabla, "OBSERVACIONES", fontHeader, colorHeader, Element.ALIGN_CENTER);
                    AddCell(tabla, "VALOR UIT", fontHeader, colorHeader, Element.ALIGN_CENTER);
                    AddCell(tabla, "VALOR TOTAL", fontHeader, colorHeader, Element.ALIGN_CENTER);

                    // Estilo para celdas
                    iTextSharp.text.Font fontBody = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 7);
                    BaseColor colorFilaPar = new BaseColor(240, 240, 240);

                    // Llenar tabla con datos
                    for (int i = 0; i < datosMultas.Rows.Count; i++)
                    {
                        DataRow row = datosMultas.Rows[i];
                        BaseColor colorFila = i % 2 == 0 ? colorFilaPar : BaseColor.WHITE;

                        AddCell(tabla, row["codigo_Multa"].ToString(), fontBody, colorFila, Element.ALIGN_CENTER);

                        // Formatear fecha
                        string fechaMulta = row["fecha_multa"] != DBNull.Value ?
                                          Convert.ToDateTime(row["fecha_multa"]).ToString("dd/MM/yyyy") : "";
                        AddCell(tabla, fechaMulta, fontBody, colorFila, Element.ALIGN_CENTER);

                        // Obtener nombre conductor (asumiendo que viene en el DataTable)
                        AddCell(tabla, row["NombreConductor"]?.ToString() ?? "N/A", fontBody, colorFila, Element.ALIGN_LEFT);
                        AddCell(tabla, row["Vehi_Deposito"].ToString(), fontBody, colorFila, Element.ALIGN_CENTER);
                        AddCell(tabla, row["Estado_Multa"].ToString(), fontBody, colorFila, Element.ALIGN_CENTER);

                        // Obtener nombre inspector (asumiendo que viene en el DataTable)
                        AddCell(tabla, row["NombreInspector"]?.ToString() ?? "N/A", fontBody, colorFila, Element.ALIGN_LEFT);
                        AddCell(tabla, row["Observaciones"]?.ToString() ?? "", fontBody, colorFila, Element.ALIGN_LEFT);
                        AddCell(tabla, row["valor_uit"]?.ToString() ?? "0", fontBody, colorFila, Element.ALIGN_RIGHT);

                        // Calcular valor total (ejemplo: asumiendo que es valor_uit * 1.5)
                        decimal valorUIT = decimal.TryParse(row["valor_uit"]?.ToString(), out decimal uit) ? uit : 0;
                        decimal valorTotal = valorUIT * 1.5m; // Ajustar según fórmula real
                        AddCell(tabla, valorTotal.ToString("N2"), fontBody, colorFila, Element.ALIGN_RIGHT);
                    }

                    documento.Add(tabla);

                    // Total de registros y suma total
                    Paragraph total = new Paragraph($"Total de multas: {datosMultas.Rows.Count}",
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
                            mail.Subject = "Reporte de Multas - PDF";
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

        private void btnExcel_Click(object sender, EventArgs e)
        {
            try
            {
                // Obtener datos a través del método mtdObtenerMultas()
                DataTable datosMultas = negocioMulta.mtdObtenerMultas();

                if (datosMultas == null || datosMultas.Rows.Count == 0)
                {
                    MessageBox.Show("No hay datos de multas para exportar.", "Información",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Crear el libro de trabajo Excel
                using (var workbook = new XLWorkbook())
                {
                    // Crear una hoja de cálculo
                    var worksheet = workbook.Worksheets.Add("Multas");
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
                    worksheet.Cell(1, 1).Value = "REPORTE DE MULTAS";
                    worksheet.Range(1, 1, 1, 9).Merge();
                    worksheet.Row(1).Height = 25;
                    worksheet.Cell(1, 1).Style = titleStyle;

                    // Información de la empresa
                    worksheet.Cell(2, 1).Value = "SUBGERENCIA DE TRANSPORTE Y SEGURIDAD VIAL MDCGAL";
                    worksheet.Cell(3, 1).Value = "RUC: 20123456789";

                    // Fecha de generación
                    worksheet.Cell(2, 9).Value = "Fecha de emisión:";
                    worksheet.Cell(3, 9).Value = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
                    worksheet.Cell(2, 9).Style.Font.Bold = true;
                    worksheet.Cell(3, 9).Style.Font.Italic = true;

                    // Encabezados de columnas
                    var headerStyle = workbook.Style;
                    headerStyle.Font.Bold = true;
                    headerStyle.Font.FontColor = XLColor.White;
                    headerStyle.Fill.BackgroundColor = XLColor.FromArgb(51, 102, 153);
                    headerStyle.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                    // Escribir encabezados
                    worksheet.Cell(5, 1).Value = "CÓDIGO";
                    worksheet.Cell(5, 2).Value = "FECHA";
                    worksheet.Cell(5, 3).Value = "CONDUCTOR";
                    worksheet.Cell(5, 4).Value = "DEPÓSITO";
                    worksheet.Cell(5, 5).Value = "ESTADO";
                    worksheet.Cell(5, 6).Value = "INSPECTOR";
                    worksheet.Cell(5, 7).Value = "OBSERVACIONES";
                    worksheet.Cell(5, 8).Value = "VALOR UIT";
                    worksheet.Cell(5, 9).Value = "VALOR TOTAL";

                    // Aplicar estilo a los encabezados
                    worksheet.Range(5, 1, 5, 9).Style = headerStyle;

                    // Llenar con datos
                    int rowIndex = 6;
                    foreach (DataRow row in datosMultas.Rows)
                    {
                        worksheet.Cell(rowIndex, 1).Value = row["codigo_Multa"].ToString();

                        // Formatear fecha
                        worksheet.Cell(rowIndex, 2).Value = row["fecha_multa"] != DBNull.Value ?
                                                          Convert.ToDateTime(row["fecha_multa"]).ToString("dd/MM/yyyy") : "";

                        // Obtener nombre conductor (asumiendo que viene en el DataTable)
                        worksheet.Cell(rowIndex, 3).Value = row["NombreConductor"]?.ToString() ?? "N/A";
                        worksheet.Cell(rowIndex, 4).Value = row["Vehi_Deposito"].ToString();
                        worksheet.Cell(rowIndex, 5).Value = row["Estado_Multa"].ToString();

                        // Obtener nombre inspector (asumiendo que viene en el DataTable)
                        worksheet.Cell(rowIndex, 6).Value = row["NombreInspector"]?.ToString() ?? "N/A";
                        worksheet.Cell(rowIndex, 7).Value = row["Observaciones"]?.ToString() ?? "";
                        worksheet.Cell(rowIndex, 8).Value = row["valor_uit"]?.ToString() ?? "0";

                        // Calcular valor total (ejemplo)
                        decimal valorUIT = decimal.TryParse(row["valor_uit"]?.ToString(), out decimal uit) ? uit : 0;
                        decimal valorTotal = valorUIT * 1.5m; // Ajustar según fórmula real
                        worksheet.Cell(rowIndex, 9).Value = valorTotal;
                        worksheet.Cell(rowIndex, 9).Style.NumberFormat.Format = "#,##0.00";

                        // Alternar colores de fila para mejor legibilidad
                        if (rowIndex % 2 == 0)
                        {
                            worksheet.Range(rowIndex, 1, rowIndex, 9).Style.Fill.BackgroundColor = XLColor.FromArgb(240, 240, 240);
                        }

                        rowIndex++;
                    }

                    // Ajustar anchos de columnas automáticamente
                    worksheet.Columns().AdjustToContents();

                    // Pie de página
                    worksheet.Cell(rowIndex + 1, 1).Value = $"Total de multas: {datosMultas.Rows.Count}";
                    worksheet.Cell(rowIndex + 1, 1).Style.Font.Bold = true;

                    // Suma total de valores
                    worksheet.Cell(rowIndex + 2, 8).Value = "TOTAL:";
                    worksheet.Cell(rowIndex + 2, 8).Style.Font.Bold = true;
                    worksheet.Cell(rowIndex + 2, 9).FormulaA1 = $"SUM(I6:I{rowIndex})";
                    worksheet.Cell(rowIndex + 2, 9).Style.Font.Bold = true;
                    worksheet.Cell(rowIndex + 2, 9).Style.NumberFormat.Format = "#,##0.00";

                    worksheet.Cell(rowIndex + 4, 1).Value = "Sistema de Control de Transporte - © 2025 SUBGERENCIA DE TRANSPORTE Y SEGURIDAD VIAL MDCGAL";
                    worksheet.Range(rowIndex + 4, 1, rowIndex + 4, 9).Merge();
                    worksheet.Cell(rowIndex + 4, 1).Style.Font.Italic = true;
                    worksheet.Cell(rowIndex + 4, 1).Style.Font.FontColor = XLColor.Gray;

                    // Guardar el archivo
                    string rutaExcel = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                                                 $"ReporteMultas_{DateTime.Now:yyyyMMddHHmmss}.xlsx");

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

        private void btnAuditoriaMultas_Click(object sender, EventArgs e)
        {
            FrmAuditoriaMultas frm = new FrmAuditoriaMultas();
            frm.ShowDialog();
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


        private void txtidIns_Leave(object sender, EventArgs e)
        {
            BuscarInspectorPorID(txtidIns.Text);
        }


        private void pnlTarjeta_Click(object sender, EventArgs e)
        {
            FrmUsuario frm = new FrmUsuario();
            this.Hide();
            frm.ShowDialog();
        }

        private void txtid_TextChanged(object sender, EventArgs e)
        {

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
        //BOTONES FLOTANTES FUNCION ------------------------------------------------- FIN

        //BOTONES FLOTANTES FUNCION ------------------------------------------------- FIN
    }
}
