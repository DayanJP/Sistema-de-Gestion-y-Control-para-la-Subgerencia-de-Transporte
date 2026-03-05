using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PGII_CONTROL_DE_TRANSPORTE
{
    public partial class TarjetaUsuario : UserControl
    {
        public TarjetaUsuario()
        {
            InitializeComponent();
        }

        private void TarjetaUsuario_Load(object sender, EventArgs e)
        {

        }

        private void lblNombre_Click(object sender, EventArgs e)
        {

        }

        public string NombreUsuario
        {
            get => lblNombre.Text;
            set => lblNombre.Text = value;
        }

        public string CorreoUsuario
        {
            get => lblCorreo.Text;
            set => lblCorreo.Text = value;
        }

        public Image ImagenUsuario
        {
            get => picUsuario.Image;
            set => picUsuario.Image = value;
        }
    }
}
