using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using clsEntidad;
using clsNegocio;
using PGII_CONTROL_DE_TRANSPORTE.Auditoria;
using PGII_CONTROL_DE_TRANSPORTE.Estadistica;
using PGII_CONTROL_DE_TRANSPORTE.FrmUsuarios;
using PGII_CONTROL_DE_TRANSPORTE.Vehiculos;
using static System.Collections.Specialized.BitVector32;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace PGII_CONTROL_DE_TRANSPORTE
{
    public partial class FrmUsuario : Form
    {
        private PanelCrearReconocimiento panelReconocimiento;
        private bool panelVisible = false;
        clsUsuario_CN negocio= new clsUsuario_CN();
        private int idInspector;
        public FrmUsuario()
        {
            InitializeComponent();
            this.Load += FrmUsuario_Load;

            // Inicialización temprana del panel
            panelReconocimiento = new PanelCrearReconocimiento();
            panelReconocimiento.Size = new Size(368, 419);
            panelReconocimiento.Visible = false;
            this.Controls.Add(panelReconocimiento);
            panelReconocimiento.BringToFront();
        }

        private void FrmUsuario_Load(object sender, EventArgs e)
        {

            this.WindowState = FormWindowState.Maximized;
            pnlinterfaz.Dock = DockStyle.Left;
            pnltop.Dock = DockStyle.Top;
            pnlfondo.Dock = DockStyle.Fill;
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
            this.UpdateStyles();

            txtcorreo.Text = clsSesion.Correo;
            txtcargo.Text = clsSesion.Cargo;
            txtPassword.Text = clsSesion.Password;
            txtUsuario.Text = clsSesion.Usuario;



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
            lblCargo.Click += pnlTarjeta_Click;
            picUsuario.Click += pnlTarjeta_Click;
            // CLICK EN USUARIO ---------------- FIN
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

        private void FrmUsuario_Resize(object sender, EventArgs e)
        {
            // Tamaño máximo del pnlpantalla
            int maxWidth = 800;
            int maxHeight = 600;

            // Calcula el área disponible dentro de pnlfondo
            int topHeight = pnltop.Height;
            int leftWidth = pnlinterfaz.Width;

            int availableWidth = pnlfondo.ClientSize.Width - leftWidth;
            int availableHeight = pnlfondo.ClientSize.Height - topHeight;

            // Nuevo tamaño de pnlpantalla (ajustado a disponible y al máximo)
            int newWidth = Math.Min(availableWidth - 40, maxWidth);
            int newHeight = Math.Min(availableHeight - 40, maxHeight);

            // Asigna tamaño
            pnlpantalla.Size = new Size(newWidth, newHeight);

            // Centra dentro de pnlfondo, considerando los otros paneles
            pnlpantalla.Location = new Point(
                leftWidth + (availableWidth - newWidth) / 2,
                topHeight + (availableHeight - newHeight) / 2
            );

            // Asegura que esté al frente
            pnlpantalla.BringToFront();
        }

        private void lblcerrar_Click_2(object sender, EventArgs e)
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

        private void btneditar_Click(object sender, EventArgs e)
        {
            if (
          string.IsNullOrWhiteSpace(txtUsuario.Text) ||
          string.IsNullOrWhiteSpace(txtPassword.Text) ||
          string.IsNullOrWhiteSpace(txtcorreo.Text) ||
          string.IsNullOrWhiteSpace(txtcargo.Text))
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
                    id_inspector = clsSesion.IdInspector,
                    Usuario = txtUsuario.Text,
                    Password = txtPassword.Text,
                    Correo = txtcorreo.Text,
                    Cargo = txtcargo.Text,
                    VigenciaLicencia = clsSesion.VigenciaLicencia,
                    Estado = clsSesion.Estado
                };

                negocio.mtdModificarUsuario(usuario);

                MessageBox.Show("Usuario modificado con éxito.");

                clsSesion.iduser = usuario.id_User;
                clsSesion.IdInspector = usuario.id_inspector;
                clsSesion.Usuario = usuario.Usuario;
                clsSesion.Password = usuario.Password;
                clsSesion.Correo = usuario.Correo;
                clsSesion.Cargo = usuario.Cargo;
                clsSesion.VigenciaLicencia = usuario.VigenciaLicencia;
                clsSesion.Estado = usuario.Estado;


            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al modificar el usuario: " + ex.Message);
            }

            FrmMenusPrincipal frm = new FrmMenusPrincipal();
            this.Hide();
            frm.ShowDialog();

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

        private void lblsoporte_Click(object sender, EventArgs e)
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

        private void pictureBox3_MouseEnter(object sender, EventArgs e)
        {
            lblsoporte.ForeColor = Color.FromArgb(68, 127, 145);
        }

        private void pictureBox3_MouseLeave(object sender, EventArgs e)
        {
            lblsoporte.ForeColor = System.Drawing.Color.White;
        }

        private void lblsoporte_MouseEnter(object sender, EventArgs e)
        {
            lblsoporte.ForeColor = Color.FromArgb(68, 127, 145);
        }

        private void lblsoporte_MouseLeave(object sender, EventArgs e)
        {
            lblsoporte.ForeColor = System.Drawing.Color.White;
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

        private void lblEstadisticaRe_Click(object sender, EventArgs e)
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

        private void pnlestadistica_Click(object sender, EventArgs e)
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


        private void pnlTarjeta_Click(object sender, EventArgs e)
        {
            FrmUsuario frm = new FrmUsuario();
            this.Hide();
            frm.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FrmGuardarFacial frm = new FrmGuardarFacial();
            this.Hide();
            frm.ShowDialog();
        }


        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            panelReconocimiento?.DetenerCamara();
            panelReconocimiento?.Dispose();
            base.OnFormClosing(e);
        }
        private void PosicionarPanelReconocimiento()
        {
            if (panelReconocimiento == null || !panelReconocimiento.Visible) return;

            // Obtener posición absoluta del botón considerando todos los contenedores padres
            Point buttonPos = buttonBiometrico.Parent.PointToScreen(buttonBiometrico.Location);
            Point relativePos = this.PointToClient(buttonPos);

            // Calcular nueva posición (derecha del botón)
            int newX = relativePos.X + buttonBiometrico.Width + 10;
            int newY = relativePos.Y;

            // Ajustar si se sale por la derecha
            if (newX + panelReconocimiento.Width > this.ClientSize.Width)
            {
                newX = relativePos.X - panelReconocimiento.Width - 10;
                if (newX < 0) newX = 10; // Margen mínimo
            }

            // Ajustar si se sale por abajo
            if (newY + panelReconocimiento.Height > this.ClientSize.Height)
            {
                newY = this.ClientSize.Height - panelReconocimiento.Height - 10;
            }

            // Aplicar posición y asegurar visibilidad
            panelReconocimiento.Location = new Point(newX, newY);
            panelReconocimiento.BringToFront();

            // Forzar actualización
            panelReconocimiento.Refresh();
        }

        private void buttonBiometrico_Click(object sender, EventArgs e)
        {
            buttonBiometrico.Enabled = false;

            try
            {
                if (panelReconocimiento == null)
                {
                    panelReconocimiento = new PanelCrearReconocimiento();
                    panelReconocimiento.Size = new Size(368, 419);
                    this.Controls.Add(panelReconocimiento);
                    panelReconocimiento.BringToFront();
                }

                if (panelReconocimiento.Visible)
                {
                    buttonBiometrico.Text = "BIOMÉTRICO";
                    panelReconocimiento.Hide();
                    panelReconocimiento.DetenerCamara();
                }
                else
                {
                    buttonBiometrico.Text = "▼ BIOMÉTRICO ▼";
                    panelReconocimiento.Show();
                    PosicionarPanelReconocimiento();
                    panelReconocimiento.IniciarCamara();
                }
            }
            finally
            {
                buttonBiometrico.Enabled = true;
            }
        }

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
    }
}
