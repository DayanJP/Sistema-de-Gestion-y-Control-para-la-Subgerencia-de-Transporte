using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using clsEntidad;
using clsNegocio;
using DocumentFormat.OpenXml.Office2010.Drawing;
using PGII_CONTROL_DE_TRANSPORTE.Auditoria;
using PGII_CONTROL_DE_TRANSPORTE.Estadistica;
using PGII_CONTROL_DE_TRANSPORTE.Vehiculos;

namespace PGII_CONTROL_DE_TRANSPORTE.FrmUsuarios
{
    public partial class FrmUsuarioAdmin : Form
    {
        clsUsuario_CN negocio = new clsUsuario_CN();
        clsUsuario_CE usuario = new clsUsuario_CE();

        public FrmUsuarioAdmin()
        {
            InitializeComponent();
            this.Load += FrmUsuarioAdmincs_Load;
        }



        private void FrmUsuarioAdmincs_Load(object sender, EventArgs e)
        {
            txtcontraseña.PasswordChar = '*';
            if (dgvUsuarios.Columns["id_inspector"] != null)
            {
                dgvUsuarios.Columns["id_inspector"].Visible = false;
            }

            this.WindowState = FormWindowState.Maximized;
            dgvUsuarios.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlinterfaz.Dock = DockStyle.Left;
            pnltop.Dock = DockStyle.Top;
            pnlfondo.Dock = DockStyle.Fill;
            pnlregistro.Dock = DockStyle.Right;
            pnlfondo.Dock = DockStyle.Fill;

            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
            this.UpdateStyles();


            dgvUsuarios.DataSource = negocio.mtdListaUsuario();
            CargarClavesEnDataGrid();
            CentrarYReducirPanel();
            PersonalizarDataGridView(dgvUsuarios);
            PersonalizarDataGridView(dgvcodigo);

            // -------------------LOAD - INTERFAZ

            AsignarEventos(pnlinicio, lblinicio, pic1, () => { AbrirFormulario(new FrmMenusPrincipal()); });
            AsignarEventos(pnlconductores, lblconductores, pic2, () => { AbrirFormulario(new FrmConductores()); });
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
            lblcargos.Text = clsSesion.Cargo;
            // DATOS DE USUSARIO MOSTRADO ------ FIN

            // CLICK EN USUARIO ---------------- INICIO
            pnlTarjeta.Click += pnlTarjeta_Click;
            lblNombre.Click += pnlTarjeta_Click;
            lblcargo.Click += pnlTarjeta_Click;
            picUsuario.Click += pnlTarjeta_Click;
            // CLICK EN USUARIO ---------------- FIN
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

        // INTERFAZ DGV ------------- FIN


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



        private void CargarClavesEnDataGrid()
        {
            string rutaArchivo = "clave.txt";

            if (!System.IO.File.Exists(rutaArchivo))
            {
                return;
            }

            string[] claves = System.IO.File.ReadAllLines(rutaArchivo);

            DataTable tabla = new DataTable();
            tabla.Columns.Add("Clave Generada");

            foreach (string clave in claves)
            {
                if (!string.IsNullOrWhiteSpace(clave))
                {
                    tabla.Rows.Add(clave.Trim());
                }
            }

            dgvcodigo.DataSource = tabla;

            // Configuración visual
            dgvcodigo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvcodigo.ReadOnly = true;
            dgvcodigo.AllowUserToAddRows = false;
            dgvcodigo.AllowUserToDeleteRows = false;
        }

        private void pnlfondo_Paint(object sender, PaintEventArgs e)
        {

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

        private void btngenerar_MouseEnter(object sender, EventArgs e)
        {
            btngenerar.BackColor = System.Drawing.Color.FromArgb(34, 49, 72);
            btngenerar.ForeColor = System.Drawing.Color.White;
        }

        private void btngenerar_MouseLeave(object sender, EventArgs e)
        {
            btngenerar.BackColor = System.Drawing.Color.FromArgb(210, 199, 184);
            btngenerar.ForeColor = System.Drawing.Color.Black;
        }


        private void pnlinicio_Click(object sender, EventArgs e)
        {
            FrmMenusPrincipal frm = new FrmMenusPrincipal();
            this.Hide();
            frm.ShowDialog();
        }

        private void lblsoporte_Click(object sender, EventArgs e)
        {
            FrmSoporte frm = new FrmSoporte();
            this.Hide();
            frm.ShowDialog();
        }

        private void pnlconductores_Click(object sender, EventArgs e)
        {
            FrmConductores frm = new FrmConductores();
            this.Hide();
            frm.ShowDialog();
        }

        private void pnlvehiculo_Click(object sender, EventArgs e)
        {
            FrmVehiculos frm = new FrmVehiculos();
            this.Hide();
            frm.ShowDialog();
        }

        private void pnlmultas_Click(object sender, EventArgs e)
        {
            FrmMultass frm = new FrmMultass();
            this.Hide();
            frm.ShowDialog();
        }

        private void pnloperativos_Click(object sender, EventArgs e)
        {
            FrmOperativos frm = new FrmOperativos();
            this.Hide();
            frm.ShowDialog();
        }

        private void pnlreportes_Click(object sender, EventArgs e)
        {
            FrmReportes frm = new FrmReportes();
            this.Hide();
            frm.ShowDialog();
        }

        private void pnlinspectores_Click(object sender, EventArgs e)
        {
            FrmInspectores frm = new FrmInspectores();
            this.Hide();
            frm.ShowDialog();
        }

        private void pnlcerrar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void lblinicio_Click(object sender, EventArgs e)
        {
            FrmMenusPrincipal frm = new FrmMenusPrincipal();
            this.Hide();
            frm.ShowDialog();
        }

        private void lblconductores_Click(object sender, EventArgs e)
        {
            FrmConductores frm = new FrmConductores();
            this.Hide();
            frm.ShowDialog();
        }

        private void lblvehiculos_Click(object sender, EventArgs e)
        {
            FrmVehiculos frm = new FrmVehiculos();
            this.Hide();
            frm.ShowDialog();
        }

        private void lblmultas_Click(object sender, EventArgs e)
        {
            FrmMultass frm = new FrmMultass();
            this.Hide();
            frm.ShowDialog();
        }

        private void lbloperativos_Click(object sender, EventArgs e)
        {
            FrmOperativos frm = new FrmOperativos();
            this.Hide();
            frm.ShowDialog();
        }

        private void lblreportes_Click(object sender, EventArgs e)
        {
            FrmReportes frm = new FrmReportes();
            this.Hide();
            frm.ShowDialog();
        }

        private void lblinspectores_Click(object sender, EventArgs e)
        {
            FrmInspectores frm = new FrmInspectores();
            this.Hide();
            frm.ShowDialog();
        }

        private void lblcerrar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btngenerar_Click(object sender, EventArgs e)
        {
            // Generar clave aleatoria de 6 dígitos
            Random rnd = new Random();
            int clave = rnd.Next(100000, 1000000); // 6 dígitos

            // Mostrar la clave en un TextBox llamado txtclave
            txtclave.Text = clave.ToString();

            // Ruta del archivo (puedes cambiarla si lo deseas)
            string rutaArchivo = "clave.txt";

            try
            {
                // Guardar la clave en el archivo
                System.IO.File.AppendAllText(rutaArchivo, clave.ToString() + Environment.NewLine);
                MessageBox.Show("Clave generada y guardada en el archivo.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                CargarClavesEnDataGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar la clave: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btneditar_Click(object sender, EventArgs e)
        {
            if (
       string.IsNullOrWhiteSpace(txtusuario.Text) ||
       string.IsNullOrWhiteSpace(cmbestado.Text) ||
       string.IsNullOrWhiteSpace(txtcorreo.Text) ||
       string.IsNullOrWhiteSpace(txtcontraseña.Text) ||
       string.IsNullOrWhiteSpace(cmbestado.Text))
            {
                MessageBox.Show("Por favor completa todos los campos.");
                return;
            }

            // Validar correo
            string correo = txtcorreo.Text.Trim().ToLower();
            string[] dominiosPermitidos = { "@gmail.com", "@upt.pe", "@hotmail.com", "@outlook.com" };

            if (!dominiosPermitidos.Any(d => correo.EndsWith(d)))
            {
                MessageBox.Show("El correo debe terminar en @gmail.com, @upt.pe, @hotmail.com o @outlook.com.");
                return;
            }


            if (negocio.ExisteCorreo(txtcorreo.Text.Trim()))
            {
                MessageBox.Show("El correo ya está registrado. Usa uno diferente.", "Correo duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            try
            {
                clsUsuario_CE usuario = new clsUsuario_CE
                {
                    id_User = Convert.ToInt32(dgvUsuarios.CurrentRow.Cells["id_User"].Value),
                    id_inspector = Convert.ToInt32(txtid.Text),
                    Usuario = txtusuario.Text,
                    Password = txtcontraseña.Text,

                    Correo = txtcorreo.Text,
                    Cargo = cmbcargo.Text,
                    VigenciaLicencia = txtFecha.Text,

                    Estado = cmbestado.Text
                };

                negocio.mtdModificarUsuario(usuario);



                MessageBox.Show("Usuario modificado con éxito.");

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al modificar el usuario: " + ex.Message);
            }

            // Recargar la tabla con los datos actualizados
            dgvUsuarios.DataSource = negocio.mtdListaUsuario();
        }

        private void dgvUsuarios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvUsuarios.CurrentRow == null)
            {
                MessageBox.Show("Selecciona un Inspector para editar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Obtener datos del inspector seleccionado desde el DataGridView

            txtid.Text = dgvUsuarios.CurrentRow.Cells["id_inspector"].Value.ToString();
            txtinspector.Text = dgvUsuarios.CurrentRow.Cells["nombre"].Value.ToString();
            txtusuario.Text = dgvUsuarios.CurrentRow.Cells["usuario1"].Value.ToString();
            txtcontraseña.Text = dgvUsuarios.CurrentRow.Cells["Password"].Value.ToString();
            cmbcargo.Text = dgvUsuarios.CurrentRow.Cells["Cargo"].Value.ToString();
            txtFecha.Text = Convert.ToDateTime(dgvUsuarios.CurrentRow.Cells["VigenciaLicencia"].Value).ToString();
            txtcorreo.Text = dgvUsuarios.CurrentRow.Cells["Correo"].Value.ToString();
            cmbestado.Text = dgvUsuarios.CurrentRow.Cells["Estado"].Value.ToString();


        }

        private void lblinicio_Click_1(object sender, EventArgs e)
        {
            FrmMenusPrincipal frm = new FrmMenusPrincipal();
            this.Hide();
            frm.ShowDialog();

        }

        private void lblcerrar_Click_1(object sender, EventArgs e)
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

        private void lblcerrar_Click_2(object sender, EventArgs e)
        {
            FrmAcceso frm = new FrmAcceso();
            this.Hide();
            frm.ShowDialog();
        }

        private void pnlcerrar_Click_1(object sender, EventArgs e)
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

        private void lblsoporte_Click_1(object sender, EventArgs e)
        {
            FrmSoporte frm = new FrmSoporte();
            this.Hide();
            frm.ShowDialog();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            FrmSoporte frm = new FrmSoporte();
            this.Hide();
            frm.ShowDialog();
        }

        private void lblsoporte_MouseEnter(object sender, EventArgs e)
        {
            lblsoporte.ForeColor = Color.FromArgb(68, 127, 145);
        }

        private void lblsoporte_MouseLeave(object sender, EventArgs e)
        {
            lblsoporte.ForeColor = System.Drawing.Color.White;
        }

        private void pictureBox3_MouseEnter(object sender, EventArgs e)
        {
            lblsoporte.ForeColor = Color.FromArgb(68, 127, 145);

        }

        private void pictureBox3_MouseLeave(object sender, EventArgs e)
        {
            lblsoporte.ForeColor = System.Drawing.Color.White;
        }

        private void lblUsuarios_Click(object sender, EventArgs e)
        {
            

        }

        private void dgvUsuarios_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvUsuarios.Columns[e.ColumnIndex].Name == "Password" && e.Value != null)
            {
                e.Value = new string('*', e.Value.ToString().Length); // Reemplaza cada caracter por *
                e.FormattingApplied = true;
            }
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

        private void pnlinterfaz_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void dgvUsuarios_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void pnltop_Paint(object sender, PaintEventArgs e)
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
