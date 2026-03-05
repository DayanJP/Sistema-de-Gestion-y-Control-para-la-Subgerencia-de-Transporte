using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using clsEntidad;
using clsNegocio;
using iTextSharp.text.pdf;
using iTextSharp.text;
using ClosedXML.Excel;
using PGII_CONTROL_DE_TRANSPORTE.FrmUsuarios;
using PGII_CONTROL_DE_TRANSPORTE.Estadistica;
using PGII_CONTROL_DE_TRANSPORTE.Auditoria;
using System.Net.Mail;
using System.Net;


namespace PGII_CONTROL_DE_TRANSPORTE.Vehiculos
{
    public partial class FrmVehiculos : Form
    {
        clsVehiculo_CN negocio = new clsVehiculo_CN();

        public FrmVehiculos()
        {
            InitializeComponent();
            CargarVehiculos();
            this.Load += FrmVehiculos_Load;

        }

        private void FrmVehiculos_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            dgvVehiculos.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            pnlinterfaz.Dock = DockStyle.Left;
            pnltop.Dock = DockStyle.Top;
            pnlfondo.Dock = DockStyle.Fill;
            pnlregistro.Dock = DockStyle.Right;
            pnlfondo.Dock = DockStyle.Fill;

            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
            this.UpdateStyles();

            cmbEstado.Items.AddRange(new string[] { "Activo", "Inactivo" });

            PersonalizarDataGridView(dgvVehiculos);
            CentrarYReducirPanel();

            // -------------------LOAD - INTERFAZ

            AsignarEventos(pnlinicio, lblinicio, pic1, () => { AbrirFormulario(new FrmMenusPrincipal()); });
            AsignarEventos(pnlconductores, lblconductores, pic2, () => { AbrirFormulario(new FrmConductores()); });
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
        // INTERFAZ DGV ------------- FIN

        private void CargarVehiculos()
        {
            try
            {
                dgvVehiculos.DataSource = negocio.ListarVehiculos();

                // Diccionario con los nombres de las columnas y sus encabezados
                var encabezados = new Dictionary<string, string>
        {
            {"id", "ID"},
            {"placa", "PLACA"},
            {"marca", "MARCA"},
            {"modelo", "MODELO"},
            {"anio_registro", "AÑO REGISTRO"},
            {"uso_vehicular", "USO VEHICULAR"},
            {"propietario", "PROPIETARIO"},
            {"vin", "VIN"},
            {"fecha_registro", "FECHA REGISTRO"},
            {"color", "COLOR"},
            {"numero_asientos", "N° ASIENTOS"},
            {"conductor_asignado", "CONDUCTOR ASIGNADO"},
            {"estado", "ESTADO"},
            {"fecha_vencimiento_soat", "VENCIMIENTO SOAT"}
        };

                // Aplicar los encabezados
                foreach (var encabezado in encabezados)
                {
                    if (dgvVehiculos.Columns.Contains(encabezado.Key))
                    {
                        dgvVehiculos.Columns[encabezado.Key].HeaderText = encabezado.Value;
                    }
                }
                dgvVehiculos.DefaultCellStyle.WrapMode = DataGridViewTriState.True; dgvVehiculos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells; dgvVehiculos.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                dgvVehiculos.Columns["id"].Visible = false;


            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar vehículos: {ex.Message}", "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnagregar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;

            // Validación para evitar insertar si ya se seleccionó una fila con ID existente
            if (!string.IsNullOrWhiteSpace(txtID.Text))
            {
                int idExistente;
                if (int.TryParse(txtID.Text, out idExistente))
                {
                    // Buscar si ese ID ya existe en el DataGridView
                    foreach (DataGridViewRow fila in dgvVehiculos.Rows)
                    {
                        if (fila.IsNewRow) continue;
                        if (fila.Cells["id"].Value != null && Convert.ToInt32(fila.Cells["id"].Value) == idExistente)
                        {
                            MessageBox.Show("Ya existe un vehículo con ese ID. Si desea modificarlo, use el botón Editar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }
                }
            }

            // Validar que no exista otra placa igual en el DataGridView
            string placaNueva = txtPlaca.Text.Trim().ToUpper();
            foreach (DataGridViewRow fila in dgvVehiculos.Rows)
            {
                if (fila.IsNewRow) continue;

                if (fila.Cells["Placa"].Value != null)
                {
                    string placaExistente = fila.Cells["Placa"].Value.ToString().Trim().ToUpper();

                    if (placaExistente == placaNueva)
                    {
                        MessageBox.Show("Ya existe un vehículo registrado con esta placa.", "Placa duplicada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
            }

            clsVehiculo_CE vehiculo = new clsVehiculo_CE
            {
                Placa = txtPlaca.Text.ToUpper(),
                Marca = txtMarca.Text.ToUpper(),
                Modelo = txtModelo.Text.ToUpper(),
                AnioRegistro = int.Parse(txtAnioRegistro.Text),
                UsoVehicular = txtUsoVehicular.Text.ToUpper(),
                Propietario = txtPropietario.Text.ToUpper(),
                VIN = txtVIN.Text.ToUpper(),
                FechaRegistro = dtpFechaRegistro.Value,
                Color = txtColor.Text.ToUpper(),
                NumeroAsientos = int.Parse(txtNumeroAsientos.Text),
                ConductorAsignado = txtConductorAsignado.Text.ToUpper(),
                Estado = cmbEstado.Text.ToUpper(),
                FechaVencimientoSOAT = dtpFechaVencimientoSOAT.Value
            };

            negocio.AgregarVehiculo(vehiculo);
            MessageBox.Show("Vehículo agregado correctamente.");

            // SOLUCIÓN: Actualizar el DataGridView de esta forma
            var listaActualizada = negocio.ListarVehiculos();
            dgvVehiculos.DataSource = null; // Limpiar el DataSource
            dgvVehiculos.DataSource = listaActualizada; // Asignar la nueva lista

            // SOLUCIÓN: Refrescar manteniendo las columnas
            RefrescarDataGridViewManteniendoColumnas();
            Limpiar();

        }
        private void btneditar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;

            clsVehiculo_CE vehiculo = new clsVehiculo_CE
            {
                Id = int.Parse(txtID.Text),
                Placa = txtPlaca.Text.ToUpper(),
                Marca = txtMarca.Text.ToUpper(),
                Modelo = txtModelo.Text.ToUpper(),
                AnioRegistro = int.Parse(txtAnioRegistro.Text),
                UsoVehicular = txtUsoVehicular.Text.ToUpper(),
                Propietario = txtPropietario.Text.ToUpper(),
                VIN = txtVIN.Text.ToUpper(),
                FechaRegistro = dtpFechaRegistro.Value,
                Color = txtColor.Text.ToUpper(),
                NumeroAsientos = int.Parse(txtNumeroAsientos.Text),
                ConductorAsignado = txtConductorAsignado.Text.ToUpper(),
                Estado = cmbEstado.Text.ToUpper(),
                FechaVencimientoSOAT = dtpFechaVencimientoSOAT.Value
            };

            negocio.EditarVehiculo(vehiculo);
            MessageBox.Show("Vehículo actualizado correctamente.");

            // SOLUCIÓN: Refrescar manteniendo las columnas
            RefrescarDataGridViewManteniendoColumnas();

            Limpiar();
        }

        // DATOS AÑADIDOS QUE APAREZCAN AUTOMATICAMENTE -------------------- INICIO
        private void RefrescarDataGridViewManteniendoColumnas()
        {
            // Guardar las columnas visibles actuales
            var columnasVisibles = new Dictionary<string, bool>();
            foreach (DataGridViewColumn columna in dgvVehiculos.Columns)
            {
                columnasVisibles[columna.Name] = columna.Visible;
            }

            // Guardar la configuración de los encabezados
            var encabezados = new Dictionary<string, string>();
            foreach (DataGridViewColumn columna in dgvVehiculos.Columns)
            {
                encabezados[columna.Name] = columna.HeaderText;
            }

            // Guardar los anchos de las columnas
            var anchosColumnas = new Dictionary<string, int>();
            foreach (DataGridViewColumn columna in dgvVehiculos.Columns)
            {
                anchosColumnas[columna.Name] = columna.Width;
            }

            // Actualizar los datos
            dgvVehiculos.DataSource = null;
            dgvVehiculos.DataSource = negocio.ListarVehiculos();

            // Restaurar la configuración
            foreach (DataGridViewColumn columna in dgvVehiculos.Columns)
            {
                if (encabezados.ContainsKey(columna.Name))
                {
                    columna.HeaderText = encabezados[columna.Name];
                }

                if (columnasVisibles.ContainsKey(columna.Name))
                {
                    columna.Visible = columnasVisibles[columna.Name];
                }

                if (anchosColumnas.ContainsKey(columna.Name))
                {
                    columna.Width = anchosColumnas[columna.Name];
                }
            }
            PersonalizarDataGridView(dgvVehiculos);
        }
        // DATOS AÑADIDOS QUE APAREZCAN AUTOMATICAMENTE -------------------- FIN

        // RELLENAR LOS TEXTBOX DEL DGV ------------------------------------ INICIO
        private void dgvVehiculos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvVehiculos.Rows[e.RowIndex];

                txtID.Text = fila.Cells["id"].Value.ToString();
                txtPlaca.Text = fila.Cells["placa"].Value.ToString();
                txtMarca.Text = fila.Cells["marca"].Value.ToString();
                txtModelo.Text = fila.Cells["modelo"].Value.ToString();
                txtAnioRegistro.Text = fila.Cells["anio_registro"].Value.ToString();
                txtUsoVehicular.Text = fila.Cells["uso_vehicular"].Value.ToString();
                txtPropietario.Text = fila.Cells["propietario"].Value.ToString();
                txtVIN.Text = fila.Cells["vin"].Value.ToString();

                if (fila.Cells["fecha_registro"].Value != DBNull.Value)
                    dtpFechaRegistro.Value = Convert.ToDateTime(fila.Cells["fecha_registro"].Value);

                txtColor.Text = fila.Cells["color"].Value.ToString();
                txtNumeroAsientos.Text = fila.Cells["numero_asientos"].Value.ToString();
                txtConductorAsignado.Text = fila.Cells["conductor_asignado"].Value.ToString();
                cmbEstado.Text = fila.Cells["estado"].Value.ToString();

                if (fila.Cells["fecha_vencimiento_soat"].Value != DBNull.Value)
                    dtpFechaVencimientoSOAT.Value = Convert.ToDateTime(fila.Cells["fecha_vencimiento_soat"].Value);
            }
        }
        // RELLENAR LOS TEXTBOX DEL DGV ------------------------------------ FIN
        private bool ValidarCampos()
        {
            bool esValido = true;
            ErrorAlerta.Clear(); // Limpia errores anteriores

            if (string.IsNullOrWhiteSpace(txtPlaca.Text))
            {
                ErrorAlerta.SetError(txtPlaca, "Ingrese la placa.");
                esValido = false;
            }

            if (string.IsNullOrWhiteSpace(txtMarca.Text))
            {
                ErrorAlerta.SetError(txtMarca, "Ingrese la marca.");
                esValido = false;
            }

            if (string.IsNullOrWhiteSpace(txtModelo.Text))
            {
                ErrorAlerta.SetError(txtModelo, "Ingrese el modelo.");
                esValido = false;
            }

            if (!int.TryParse(txtAnioRegistro.Text, out _))
            {
                ErrorAlerta.SetError(txtAnioRegistro, "Año no válido.");
                esValido = false;
            }

            if (!int.TryParse(txtNumeroAsientos.Text, out _))
            {
                ErrorAlerta.SetError(txtNumeroAsientos, "Número no válido.");
                esValido = false;
            }

            if (cmbEstado.SelectedIndex == -1)
            {
                ErrorAlerta.SetError(cmbEstado, "Seleccione un estado.");
                esValido = false;
            }

            return esValido;
        }

        private void Limpiar()
        {
            txtID.Clear();
            txtPlaca.Clear();
            txtMarca.Clear();
            txtModelo.Clear();
            txtAnioRegistro.Clear();
            txtUsoVehicular.Clear();
            txtPropietario.Clear();
            txtVIN.Clear();
            dtpFechaRegistro.Value = DateTime.Today;
            txtColor.Clear();
            txtNumeroAsientos.Clear();
            txtConductorAsignado.Clear();
            cmbEstado.SelectedIndex = -1;
            dtpFechaVencimientoSOAT.Value = DateTime.Today;
        }

        // COLORES DE LOS BOTONES, NO TOCAR ----------------------------------------- INICIO

        private void btnagregar_MouseLeave(object sender, EventArgs e)
        {
            btnagregar.BackColor = System.Drawing.Color.FromArgb(210, 199, 184);
            btnagregar.ForeColor = System.Drawing.Color.Black;
        }

        private void btnagregar_MouseEnter(object sender, EventArgs e)
        {
            btnagregar.BackColor = System.Drawing.Color.FromArgb(34, 49, 72);
            btnagregar.ForeColor = System.Drawing.Color.White;
        }

        private void btneditar_MouseEnter(object sender, EventArgs e)
        {
            btneditar.BackColor = System.Drawing.Color.FromArgb(34, 49, 72);
            btneditar.ForeColor = System.Drawing.Color.White;
        }

        private void btneditar_MouseLeave(object sender, EventArgs e)
        {
            btneditar.BackColor = System.Drawing.Color.FromArgb(210, 199, 184);
            btneditar.ForeColor = System.Drawing.Color.Black; 
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string placa = txtBuscarPlaca.Text.Trim();
            string estado = ""; // enviamos cadena vacía

            dgvVehiculos.DataSource = negocio.BuscarVehiculos(estado, placa);
        }

        private void txtBuscarPlaca_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBuscarPlaca.Text))
            {
                CargarVehiculos(); // Método que lista todos los vehículos
            }
        }

        private void btnBuscar_MouseEnter(object sender, EventArgs e)
        {
            btnBuscar.BackColor = System.Drawing.Color.FromArgb(34, 49, 72);
            btnBuscar.ForeColor = System.Drawing.Color.White;
        }

        private void btnBuscar_MouseLeave(object sender, EventArgs e)
        {
            btnBuscar.BackColor = System.Drawing.Color.FromArgb(210, 199, 184);
            btnBuscar.ForeColor = System.Drawing.Color.Black;
        }
        private void lblsoporte_MouseEnter_1(object sender, EventArgs e)
        {
            lblsoporte.ForeColor = Color.FromArgb(68, 127, 145);
        }

        private void lblsoporte_MouseLeave_1(object sender, EventArgs e)
        {
            lblsoporte.ForeColor = System.Drawing.Color.White;
        }

        // INGRESO DEL API ACTUAL ---------------------------------------------- INICIO
        private async void txtPlaca_Leave(object sender, EventArgs e)
        {
            string placa = txtPlaca.Text.Trim().ToUpper();
            if (placa.Length < 5)
                return;

            string usuario = "gabrielaCOH"; // Tu nombre de usuario en RegCheck
            string xmlBody = $@"
    <soap:Envelope xmlns:xsi='http://www.w3.org/2001/XMLSchema-instance'
                   xmlns:xsd='http://www.w3.org/2001/XMLSchema'
                   xmlns:soap='http://schemas.xmlsoap.org/soap/envelope/'>
      <soap:Body>
        <CheckPeru xmlns='http://regcheck.org.uk'>
          <RegistrationNumber>{placa}</RegistrationNumber>
          <username>{usuario}</username>
        </CheckPeru>
      </soap:Body>
    </soap:Envelope>";

            using (HttpClient client = new HttpClient())
            {
                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "http://www.regcheck.org.uk/api/reg.asmx");
                request.Headers.Add("SOAPAction", "\"http://regcheck.org.uk/CheckPeru\"");
                request.Content = new StringContent(xmlBody, Encoding.UTF8, "text/xml");

                try
                {
                    HttpResponseMessage response = await client.SendAsync(request);
                    if (response.IsSuccessStatusCode)
                    {
                        string resultXml = await response.Content.ReadAsStringAsync();

                        XmlDocument doc = new XmlDocument();
                        doc.LoadXml(resultXml);

                        XmlNamespaceManager nsmgr = new XmlNamespaceManager(doc.NameTable);
                        nsmgr.AddNamespace("soap", "http://schemas.xmlsoap.org/soap/envelope/");
                        nsmgr.AddNamespace("ns", "http://regcheck.org.uk");

                        string marca = doc.SelectSingleNode("//ns:CarMake/ns:CurrentTextValue", nsmgr)?.InnerText ?? "";
                        string modelo = doc.SelectSingleNode("//ns:CarModel", nsmgr)?.InnerText ?? "";
                        string anio = doc.SelectSingleNode("//ns:RegistrationYear", nsmgr)?.InnerText ?? "";

                        txtMarca.Text = marca;
                        txtModelo.Text = modelo;
                        txtAnioRegistro.Text = anio;

                        // VIN (opcional, extraído del vehicleJson si existe)
                        string jsonRaw = doc.SelectSingleNode("//ns:vehicleJson", nsmgr)?.InnerText ?? "";
                        if (!string.IsNullOrEmpty(jsonRaw))
                        {
                            var json = Newtonsoft.Json.Linq.JObject.Parse(jsonRaw);
                            txtVIN.Text = json["VIN"]?.ToString() ?? "";
                        }
                    }
                    else
                    {
                        MessageBox.Show($"Error en la consulta: {response.StatusCode}");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al conectar con el servicio: " + ex.Message);
                }
            }
        }
        // INGRESO DEL API ACTUAL ---------------------------------------------- FIN

        // EXTRAER PDF --------------------------------------------------------- INICIO
        private void btnPDF_Click(object sender, EventArgs e)
        {
            // Ruta de pdf
            string rutaPDF = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "ReporteVehiculos.pdf");

            // Creación de documento pdf (tamaño y dimensión)
            Document documento = new Document(PageSize.A4.Rotate(), 10, 10, 10, 10); // Márgenes más pequeños para más espacio

            try
            {
                // Iniciar o crear el archivo reportes vehículos en la ruta especificada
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
                Paragraph titulo = new Paragraph("REPORTE DE VEHÍCULOS",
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

                // Obtener datos a través del método ListarVehiculos()
                DataTable datosVehiculos = negocio.ListarVehiculos();

                if (datosVehiculos == null || datosVehiculos.Rows.Count == 0)
                {
                    documento.Add(new Paragraph("No hay datos de vehículos para mostrar.",
                        new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 10, iTextSharp.text.Font.ITALIC)));
                }
                else
                {
                    // Crear tabla para los datos (12 columnas seleccionadas)
                    PdfPTable tabla = new PdfPTable(12);
                    tabla.WidthPercentage = 100;
                    tabla.HorizontalAlignment = Element.ALIGN_LEFT;
                    tabla.SetWidths(new float[] { 1f, 1.2f, 1.2f, 0.8f, 1.5f, 1.5f, 1.5f, 1f, 0.8f, 1f, 1.5f, 1f });

                    // Estilo para encabezados
                    iTextSharp.text.Font fontHeader = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 7, iTextSharp.text.Font.BOLD, BaseColor.WHITE);
                    BaseColor colorHeader = new BaseColor(51, 102, 153); // Azul oscuro

                    // Agregar encabezados
                    AddCell(tabla, "PLACA", fontHeader, colorHeader, Element.ALIGN_CENTER);
                    AddCell(tabla, "MARCA", fontHeader, colorHeader, Element.ALIGN_CENTER);
                    AddCell(tabla, "MODELO", fontHeader, colorHeader, Element.ALIGN_CENTER);
                    AddCell(tabla, "AÑO", fontHeader, colorHeader, Element.ALIGN_CENTER);
                    AddCell(tabla, "USO VEHICULAR", fontHeader, colorHeader, Element.ALIGN_CENTER);
                    AddCell(tabla, "PROPIETARIO", fontHeader, colorHeader, Element.ALIGN_CENTER);
                    AddCell(tabla, "VIN", fontHeader, colorHeader, Element.ALIGN_CENTER);
                    AddCell(tabla, "FECHA REG.", fontHeader, colorHeader, Element.ALIGN_CENTER);
                    AddCell(tabla, "COLOR", fontHeader, colorHeader, Element.ALIGN_CENTER);
                    AddCell(tabla, "ASIENTOS", fontHeader, colorHeader, Element.ALIGN_CENTER);
                    AddCell(tabla, "CONDUCTOR", fontHeader, colorHeader, Element.ALIGN_CENTER);
                    AddCell(tabla, "ESTADO", fontHeader, colorHeader, Element.ALIGN_CENTER);

                    // Estilo para celdas
                    iTextSharp.text.Font fontBody = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 6);
                    BaseColor colorFilaPar = new BaseColor(240, 240, 240);

                    // Llenar tabla con datos
                    for (int i = 0; i < datosVehiculos.Rows.Count; i++)
                    {
                        DataRow row = datosVehiculos.Rows[i];
                        BaseColor colorFila = i % 2 == 0 ? colorFilaPar : BaseColor.WHITE;

                        AddCell(tabla, row["placa"].ToString(), fontBody, colorFila, Element.ALIGN_CENTER);
                        AddCell(tabla, row["marca"].ToString(), fontBody, colorFila, Element.ALIGN_LEFT);
                        AddCell(tabla, row["modelo"].ToString(), fontBody, colorFila, Element.ALIGN_LEFT);
                        AddCell(tabla, row["anio_registro"].ToString(), fontBody, colorFila, Element.ALIGN_CENTER);
                        AddCell(tabla, row["uso_vehicular"].ToString(), fontBody, colorFila, Element.ALIGN_LEFT);
                        AddCell(tabla, row["propietario"].ToString(), fontBody, colorFila, Element.ALIGN_LEFT);
                        AddCell(tabla, row["vin"].ToString(), fontBody, colorFila, Element.ALIGN_CENTER);

                        // Formatear fechas
                        string fechaRegistro = row["fecha_registro"] != DBNull.Value ?
                                             Convert.ToDateTime(row["fecha_registro"]).ToString("dd/MM/yyyy") : "";
                        string fechaSOAT = row["fecha_vencimiento_soat"] != DBNull.Value ?
                                         Convert.ToDateTime(row["fecha_vencimiento_soat"]).ToString("dd/MM/yyyy") : "";

                        AddCell(tabla, fechaRegistro, fontBody, colorFila, Element.ALIGN_CENTER);
                        AddCell(tabla, row["color"].ToString(), fontBody, colorFila, Element.ALIGN_CENTER);
                        AddCell(tabla, row["numero_asientos"].ToString(), fontBody, colorFila, Element.ALIGN_CENTER);
                        AddCell(tabla, row["conductor_asignado"].ToString(), fontBody, colorFila, Element.ALIGN_LEFT);
                        AddCell(tabla, row["estado"].ToString(), fontBody, colorFila, Element.ALIGN_CENTER);
                    }

                    documento.Add(tabla);

                    // Total de registros
                    Paragraph total = new Paragraph($"Total de vehículos: {datosVehiculos.Rows.Count}",
                        new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 9));
                    total.Alignment = Element.ALIGN_RIGHT;
                    total.SpacingBefore = 10f;
                    documento.Add(total);
                }

                // Pie de página
                Paragraph footer = new Paragraph("Sistema de Control de Transporte - © 2025 SUBGERENCIA DE TRANSPORTE Y SEGURIDAD VIAL MDCGAL",
                    new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 7, iTextSharp.text.Font.ITALIC, BaseColor.GRAY));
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
                            mail.Subject = "Reporte de Vehículos - PDF";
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
            cell.Padding = 3; // Reducido para más espacio
            cell.BorderWidth = 0.5f;
            cell.BorderColor = new BaseColor(200, 200, 200);
            table.AddCell(cell);
        }
        // EXTRAER PDF --------------------------------------------------------- FIN

        // EXTRAER EXCEL --------------------------------------------------------- INICIO
        private void btnExcel_Click(object sender, EventArgs e)
        {
            try
            {
                // Obtener datos a través del método ListarVehiculos()
                DataTable datosVehiculos = negocio.ListarVehiculos();

                if (datosVehiculos == null || datosVehiculos.Rows.Count == 0)
                {
                    MessageBox.Show("No hay datos de vehículos para exportar.", "Información",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Crear el libro de trabajo Excel
                using (var workbook = new XLWorkbook())
                {
                    // Crear una hoja de cálculo
                    var worksheet = workbook.Worksheets.Add("Vehículos");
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
                    worksheet.Cell(1, 1).Value = "REPORTE DE VEHÍCULOS";
                    worksheet.Range(1, 1, 1, 12).Merge();
                    worksheet.Row(1).Height = 25;
                    worksheet.Cell(1, 1).Style = titleStyle;

                    // Información de la empresa
                    worksheet.Cell(2, 1).Value = "SUBGERENCIA DE TRANSPORTE Y SEGURIDAD VIAL MDCGAL";
                    worksheet.Cell(3, 1).Value = "RUC: 20123456789";

                    // Fecha de generación
                    worksheet.Cell(2, 12).Value = "Fecha de emisión:";
                    worksheet.Cell(3, 12).Value = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
                    worksheet.Cell(2, 12).Style.Font.Bold = true;
                    worksheet.Cell(3, 12).Style.Font.Italic = true;

                    // Encabezados de columnas
                    var headerStyle = workbook.Style;
                    headerStyle.Font.Bold = true;
                    headerStyle.Font.FontColor = XLColor.White;
                    headerStyle.Fill.BackgroundColor = XLColor.FromArgb(51, 102, 153);
                    headerStyle.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                    // Escribir encabezados
                    worksheet.Cell(5, 1).Value = "PLACA";
                    worksheet.Cell(5, 2).Value = "MARCA";
                    worksheet.Cell(5, 3).Value = "MODELO";
                    worksheet.Cell(5, 4).Value = "AÑO";
                    worksheet.Cell(5, 5).Value = "USO VEHICULAR";
                    worksheet.Cell(5, 6).Value = "PROPIETARIO";
                    worksheet.Cell(5, 7).Value = "VIN";
                    worksheet.Cell(5, 8).Value = "FECHA REG.";
                    worksheet.Cell(5, 9).Value = "COLOR";
                    worksheet.Cell(5, 10).Value = "ASIENTOS";
                    worksheet.Cell(5, 11).Value = "CONDUCTOR";
                    worksheet.Cell(5, 12).Value = "ESTADO";

                    // Aplicar estilo a los encabezados
                    worksheet.Range(5, 1, 5, 12).Style = headerStyle;

                    // Llenar con datos
                    int rowIndex = 6;
                    foreach (DataRow row in datosVehiculos.Rows)
                    {
                        worksheet.Cell(rowIndex, 1).Value = row["placa"].ToString();
                        worksheet.Cell(rowIndex, 2).Value = row["marca"].ToString();
                        worksheet.Cell(rowIndex, 3).Value = row["modelo"].ToString();
                        worksheet.Cell(rowIndex, 4).Value = row["anio_registro"].ToString();
                        worksheet.Cell(rowIndex, 5).Value = row["uso_vehicular"].ToString();
                        worksheet.Cell(rowIndex, 6).Value = row["propietario"].ToString();
                        worksheet.Cell(rowIndex, 7).Value = row["vin"].ToString();

                        // Formatear fechas
                        worksheet.Cell(rowIndex, 8).Value = row["fecha_registro"] != DBNull.Value ?
                                                          Convert.ToDateTime(row["fecha_registro"]).ToString("dd/MM/yyyy") : "";
                        worksheet.Cell(rowIndex, 9).Value = row["color"].ToString();
                        worksheet.Cell(rowIndex, 10).Value = row["numero_asientos"].ToString();
                        worksheet.Cell(rowIndex, 11).Value = row["conductor_asignado"].ToString();
                        worksheet.Cell(rowIndex, 12).Value = row["estado"].ToString();

                        // Alternar colores de fila para mejor legibilidad
                        if (rowIndex % 2 == 0)
                        {
                            worksheet.Range(rowIndex, 1, rowIndex, 12).Style.Fill.BackgroundColor = XLColor.FromArgb(240, 240, 240);
                        }

                        rowIndex++;
                    }

                    // Ajustar anchos de columnas automáticamente
                    worksheet.Columns().AdjustToContents();

                    // Pie de página
                    worksheet.Cell(rowIndex + 1, 1).Value = $"Total de vehículos: {datosVehiculos.Rows.Count}";
                    worksheet.Cell(rowIndex + 1, 1).Style.Font.Bold = true;

                    worksheet.Cell(rowIndex + 3, 1).Value = "Sistema de Control de Transporte - © 2025 SUBGERENCIA DE TRANSPORTE Y SEGURIDAD VIAL MDCGAL";
                    worksheet.Range(rowIndex + 3, 1, rowIndex + 3, 12).Merge(); 
                    worksheet.Cell(rowIndex + 3, 1).Style.Font.Italic = true;
                    worksheet.Cell(rowIndex + 3, 1).Style.Font.FontColor = XLColor.Gray;

                    // Guardar el archivo
                    string rutaExcel = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                                                 $"ReporteVehiculos_{DateTime.Now:yyyyMMddHHmmss}.xlsx");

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
        // EXTRAER EXCEL --------------------------------------------------------- FIN

        private void lblsoporte_Click_1(object sender, EventArgs e)
        {
            FrmSoporte frm = new FrmSoporte();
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

        private void pnlTarjeta_Click(object sender, EventArgs e)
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
