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
using clsNegocio;
using static System.Collections.Specialized.BitVector32;

namespace PGII_CONTROL_DE_TRANSPORTE
{
    public partial class FrmAcceso : Form
    {
        private PanelCamaraFlotante panelCamara;
        public FrmAcceso()
        {
            InitializeComponent();
            ConfigurarPanelCamara();
            btninciar.UseVisualStyleBackColor = false;

            btninciar.MouseEnter += btninciar_MouseEnter;
            btninciar.MouseLeave += btninciar_MouseLeave;
        }

        // CAMARA FACE ID ------------------------------- INICIO
        private void ConfigurarPanelCamara()
        {
            panelCamara = new PanelCamaraFlotante
            {
                Size = new Size(368, 419),
                Visible = false
            };

            // Posicionamiento relativo al panel de inicio
            panelCamara.Location = new Point(
                pnliniciogrupo.Right + 20,  // 20px a la derecha del panel
                pnliniciogrupo.Top);         // Misma altura que el panel

            // Ajuste para no salirse de la pantalla
            if (panelCamara.Right > this.ClientSize.Width)
            {
                panelCamara.Left = pnliniciogrupo.Left - panelCamara.Width - 20;
            }

            panelCamara.ReconocimientoExitoso += (s, e) =>
            {
                var principal = new FrmMenusPrincipal();
                this.Hide();
                principal.ShowDialog();
                this.Close();
            };

            panelCamara.ErrorOcurrido += (s, msg) =>
                MessageBox.Show(msg, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            this.Controls.Add(panelCamara);
        }

        private void ReubicarPanelCamara()
        {
            if (panelCamara != null && pnliniciogrupo != null)
            {
                panelCamara.Location = new Point(
                    pnliniciogrupo.Right + 20,
                    pnliniciogrupo.Top);

                if (panelCamara.Right > this.ClientSize.Width)
                {
                    panelCamara.Left = pnliniciogrupo.Left - panelCamara.Width - 20;
                }
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            panelCamara?.DetenerCamara();
            base.OnFormClosing(e);
        }

        // CAMARA FACE ID ------------------------------- FIN


        private string GenerarCaptcha()
        {
            Random rnd = new Random();
            return rnd.Next(100000, 999999).ToString(); // Número aleatorio de 6 dígitos
        }


        private void lblcrearcuenta_Click(object sender, EventArgs e)
        {
            FrmCrearCuenta frm = new FrmCrearCuenta();
            this.Hide();
            frm.ShowDialog();

            txtcaptchaValor.Text = GenerarCaptcha();

        }

        private void FrmAcceso_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            txtcaptchaValor.Text = GenerarCaptcha();
            CentrarPanel();

            txtpassword.PasswordChar = '*';
        }

        private void CentrarPanel()
        {
            pnliniciogrupo.Left = (this.ClientSize.Width - pnliniciogrupo.Width) / 2;
            pnliniciogrupo.Top = (this.ClientSize.Height - pnliniciogrupo.Height) / 2;
        }
        private void button2_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }

        private void piccrear_Click(object sender, EventArgs e)
        {
            FrmCrearCuenta frm = new FrmCrearCuenta();
            this.Hide();
            frm.ShowDialog();

            txtcaptchaValor.Text = GenerarCaptcha();
        }

        private void picsoporte_Click(object sender, EventArgs e)
        {
            FrmCrearCuenta frm = new FrmCrearCuenta();
            this.Hide();
            frm.ShowDialog();

            txtcaptchaValor.Text = GenerarCaptcha();
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {

        }

        private void FrmAcceso_Resize(object sender, EventArgs e)
        {
            CentrarPanel();
            ReubicarPanelCamara();
        }

        private void FrmAcceso_Shown(object sender, EventArgs e)
        {
            CentrarPanel();
            ReubicarPanelCamara();
        }

        private void lblsoporte_Click(object sender, EventArgs e)
        {
            FrmSoporte frm = new FrmSoporte();
            this.Hide();
            frm.ShowDialog();

            txtcaptchaValor.Text = GenerarCaptcha();
        }

        private void txtusuario_MouseDown(object sender, MouseEventArgs e)
        {
            
        }

        private void btninciar_MouseLeave(object sender, EventArgs e)
        {
            btninciar.BackColor = Color.FromArgb(210, 199, 184);
            btninciar.ForeColor = Color.Black;
        }

        private void btninciar_MouseEnter(object sender, EventArgs e)
        {
            btninciar.BackColor = Color.FromArgb(34, 49, 72);
            btninciar.ForeColor = Color.White;
        }

        private void btncancelar_MouseEnter(object sender, EventArgs e)
        {
            btncancelar.BackColor = Color.FromArgb(34, 49, 72);
            btncancelar.ForeColor = Color.White;
        }

        private void btncancelar_MouseLeave(object sender, EventArgs e)
        {
            btncancelar.BackColor = Color.FromArgb(210, 199, 184);
            btncancelar.ForeColor = Color.Black;
        }

        private void lblcrearcuenta_MouseEnter(object sender, EventArgs e)
        {
            lblcrearcuenta.ForeColor = Color.FromArgb(68, 127, 145);
        }

        private void lblcrearcuenta_MouseLeave(object sender, EventArgs e)
        {
            lblcrearcuenta.ForeColor = Color.White;
        }

        private void lblsoporte_MouseEnter(object sender, EventArgs e)
        {
            lblsoporte.ForeColor = Color.FromArgb(68, 127, 145);
        }

        private void lblsoporte_MouseLeave(object sender, EventArgs e)
        {
            lblsoporte.ForeColor = Color.White;
        }

        private void btniniciar_Click(object sender, EventArgs e)
        {
            string usuario = txtusuario.Text.Trim();
            string password = txtpassword.Text.Trim();
            string captchaIngresado = txtcaptcha.Text.Trim();
            string captchaGenerado = txtcaptchaValor.Text;

            if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Por favor, ingrese usuario y contraseña.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (captchaIngresado != captchaGenerado)
            {
                MessageBox.Show("Captcha incorrecto. Intente nuevamente.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtcaptchaValor.Clear();
                txtcaptchaValor.Text = GenerarCaptcha();

                return;
            }

            clsUsuario_CN negocio = new clsUsuario_CN();
            DataTable resultado = negocio.mtdAutenticarUsuario(usuario, password);

            if (resultado.Rows.Count > 0)
            {
                DataTable datosCompletos = negocio.mtdObtenerUsuarioPorNombre(usuario);

                if (datosCompletos.Rows.Count > 0)
                {
                    DataRow fila = datosCompletos.Rows[0];

                    clsUsuario_CE usuarioObj = new clsUsuario_CE()
                    {
                        id_User = Convert.ToInt32(fila["id_User"]),
                        id_inspector = Convert.ToInt32(fila["id_inspector"]),
                        Usuario = fila["Usuario"].ToString(),
                        Password = fila["Password"].ToString(),
                        Correo = fila["Correo"].ToString(),
                        Cargo = fila["Cargo"].ToString(),
                        Estado = fila["Estado"].ToString(),
                        VigenciaLicencia = fila["VigenciaLicencia"].ToString()
                    };

                    // Guardar en sesión
                    clsSesion.iduser = usuarioObj.id_User;
                    clsSesion.IdInspector = usuarioObj.id_inspector;
                    clsSesion.Usuario = usuarioObj.Usuario;
                    clsSesion.Password = usuarioObj.Password;
                    clsSesion.Correo = usuarioObj.Correo;
                    clsSesion.Cargo = usuarioObj.Cargo;
                    clsSesion.Estado = usuarioObj.Estado;
                    clsSesion.VigenciaLicencia = usuarioObj.VigenciaLicencia;

                    SesionActual.UsuarioLogueado = usuarioObj;
                    FrmMenusPrincipal frm = new FrmMenusPrincipal();
                    this.Hide();
                    frm.ShowDialog();

                }
            }

            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos.", "Error de autenticación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtcaptchaValor.Clear();
                txtcaptchaValor.Text = GenerarCaptcha(); // Regenera el captcha

            }
        }

        private void picsoporte_MouseEnter(object sender, EventArgs e)
        {
            lblsoporte.ForeColor = Color.FromArgb(68, 127, 145);
        }

        private void picsoporte_MouseLeave(object sender, EventArgs e)
        {
            lblsoporte.ForeColor = Color.White;
        }

        private void piccrear_MouseEnter(object sender, EventArgs e)
        {
            lblcrearcuenta.ForeColor = Color.FromArgb(68, 127, 145);
        }

        private void piccrear_MouseLeave(object sender, EventArgs e)
        {
            lblcrearcuenta.ForeColor = Color.White;
        }

        private async void btnFaceID_Click(object sender, EventArgs e)
        {
            btnFaceID.Enabled = false;

            if (panelCamara.Visible)
            {
                // 1. Apagar y ocultar
                btnFaceID.Text = "APAGANDO...";
                await Task.Run(() => panelCamara.DetenerCamara());
                panelCamara.Hide();
                btnFaceID.Text = "FACE ID";
            }
            else
            {
                // 2. Iniciar solo si no está activa
                btnFaceID.Text = "INICIANDO...";
                panelCamara.Show();
                panelCamara.BringToFront();

                if (!panelCamara.CamaraActiva()) // Verifica el estado interno
                {
                    await Task.Run(() => panelCamara.IniciarCamara());
                }

                btnFaceID.Text = "OCULTAR";
            }

            btnFaceID.Enabled = true;
        }
    }
}
