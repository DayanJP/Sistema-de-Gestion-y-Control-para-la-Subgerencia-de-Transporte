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

namespace PGII_CONTROL_DE_TRANSPORTE
{
    public partial class FrmCrearCuenta : Form
    {
        clsUsuario_CN logica = new clsUsuario_CN();

        public FrmCrearCuenta()
        {
            InitializeComponent();
        }


        private void button3_Click(object sender, EventArgs e)
        {
            FrmAcceso frm = new FrmAcceso();
            this.Hide();
            frm.ShowDialog();
        }

        private void btncrear_Click(object sender, EventArgs e)
        {
            if (
            string.IsNullOrWhiteSpace(txtID.Text) ||
            string.IsNullOrWhiteSpace(txtusuario.Text) ||
            string.IsNullOrWhiteSpace(txtpassword.Text) ||
            string.IsNullOrWhiteSpace(txtcorreo.Text) ||
            string.IsNullOrWhiteSpace(txtclave.Text)) 
            // Asegurar que se ingresó la clave
            {
            MessageBox.Show("Por favor complete todos los campos obligatorios, incluida la clave.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
            }
                string[] dominiosValidos = { "@gmail.com", "@upt.pe", "@hotmail.com", "@outlook.com" };
                string correoIngresado = txtcorreo.Text.Trim();

                if (!dominiosValidos.Any(d => correoIngresado.EndsWith(d, StringComparison.OrdinalIgnoreCase)))
                {
                    MessageBox.Show("El correo debe terminar en @gmail.com, @upt.pe, @hotmail.com o @outlook.com", "Correo inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string rutaClave = "clave.txt";

                // Verificar que el archivo con la clave exista
                if (!System.IO.File.Exists(rutaClave))
                {
                    MessageBox.Show("No se encontró ninguna clave generada. Solicite una clave antes de continuar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (!string.IsNullOrWhiteSpace(txtcargo.Text))
                {
                    string texto = txtcargo.Text.Trim().ToLower();
                    txtcargo.Text = char.ToUpper(texto[0]) + texto.Substring(1);
                }
                else
                {
                    MessageBox.Show("Por favor, ingrese el cargo.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Leer todas las claves del archivo
                string[] clavesGuardadas = System.IO.File.ReadAllLines(rutaClave);

                // Verificar la clave ingresada (txtclave.Text) que exista en el archivo
                if (!clavesGuardadas.Contains(txtclave.Text.Trim()))
                {
                    MessageBox.Show("La clave ingresada no es válida.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (logica.ExisteUsuarioPorInspectorID(int.Parse(txtID.Text.Trim())))
                {
                    MessageBox.Show("Ya existe un usuario con ese ID de inspector. Usa otro ID.", "ID duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int idInspector = logica.ObtenerIDInspectorPorDNI(txtdni.Text.Trim());
                if (idInspector == -1)
                {
                    MessageBox.Show("Inspector no encontrado.");
                    return;
                }

                if (logica.ExisteCorreo(txtcorreo.Text.Trim()))
                {
                    MessageBox.Show("El correo ya está registrado. Usa uno diferente.", "Correo duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }


                string cargoInspector = logica.ObtenerCargoInspector(idInspector);
                if (cargoInspector.Trim().ToLower() == "inspector")
                {
                    MessageBox.Show("No se puede crear una cuenta para un inspector con cargo 'Inspector'.");
                    return;
                }

                try
                {
                    clsUsuario_CE nuevoUsuario = new clsUsuario_CE()
                    {
                        id_inspector = int.Parse(txtID.Text.Trim()),
                        VigenciaLicencia = txtvigencia.Text.Trim(),
                        Usuario = txtusuario.Text.Trim(),
                        Password = txtpassword.Text.Trim(),
                        Cargo = txtcargo.Text.Trim(),
                        Correo = txtcorreo.Text.Trim(),
                        Estado = "Activo"
                    };

                    clsUsuario_CN logica = new clsUsuario_CN();
                    logica.mtdAgregarUsuario(nuevoUsuario);

                    // Borrar la clave después de usarla
                    System.IO.File.Delete(rutaClave);

                    MessageBox.Show("Usuario creado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();

                    FrmAcceso frm = new FrmAcceso();
                    this.Hide();
                    frm.ShowDialog();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al crear usuario: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

        }

        private void FrmCrearCuenta_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            CentrarPanel();
        }
        private void CentrarPanel()
        {
            pnliniciogrupo.Left = (this.ClientSize.Width - pnliniciogrupo.Width) / 2;
            pnliniciogrupo.Top = (this.ClientSize.Height - pnliniciogrupo.Height) / 2;
        }

        private void FrmCrearCuenta_Resize(object sender, EventArgs e)
        {
            CentrarPanel();
        }

        private void FrmCrearCuenta_Shown(object sender, EventArgs e)
        {
            CentrarPanel();
        }

        private void btncrear_MouseEnter(object sender, EventArgs e)
        {
            btncrear.BackColor = Color.FromArgb(34, 49, 72);
            btncrear.ForeColor = Color.White;
        }

        private void btncrear_MouseLeave(object sender, EventArgs e)
        {
            btncrear.BackColor = Color.FromArgb(210, 199, 184);
            btncrear.ForeColor = Color.Black;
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

        private void txtclave_Leave(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtcargo.Text))
            {
                string texto = txtcargo.Text.Trim().ToLower();
                txtcargo.Text = char.ToUpper(texto[0]) + texto.Substring(1);
            }
        }

        private void txtdni_Leave_Leave(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtdni.Text)) 
            {
                try
                {
                    int idInspector = logica.ObtenerIDInspectorPorDNI(txtdni.Text.Trim());
                    if (idInspector > 0)
                    {
                        txtID.Text = idInspector.ToString();
                    }
                    else
                    {
                        MessageBox.Show("No se encontró un inspector con ese DNI.", "DNI no encontrado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtID.Clear();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al buscar el ID del inspector: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void lblsoporte_MouseEnter_1(object sender, EventArgs e)
        {
            lblsoporte.ForeColor = Color.FromArgb(68, 127, 145);
        }

        private void lblsoporte_MouseLeave_1(object sender, EventArgs e)
        {
            lblsoporte.ForeColor = Color.White;
        }

        private void lblsoporte_Click(object sender, EventArgs e)
        {
            FrmSoporte frm = new FrmSoporte();
            this.Hide();
            frm.ShowDialog();
        }

        private void picsoporte_Click_1(object sender, EventArgs e)
        {
            FrmSoporte frm = new FrmSoporte();
            this.Hide();
            frm.ShowDialog();
        }

        private void picsoporte_MouseEnter(object sender, EventArgs e)
        {
            lblsoporte.ForeColor = Color.FromArgb(68, 127, 145);
        }

        private void picsoporte_MouseLeave(object sender, EventArgs e)
        {
            lblsoporte.ForeColor = Color.White;
        }
    }
}
