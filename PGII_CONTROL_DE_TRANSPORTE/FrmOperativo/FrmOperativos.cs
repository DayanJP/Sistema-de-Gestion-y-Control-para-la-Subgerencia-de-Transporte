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
using Org.BouncyCastle.Asn1.X509;
using PGII_CONTROL_DE_TRANSPORTE.Auditoria;
using PGII_CONTROL_DE_TRANSPORTE.Estadistica;
using PGII_CONTROL_DE_TRANSPORTE.FrmOperativo;
using PGII_CONTROL_DE_TRANSPORTE.FrmUsuarios;
using PGII_CONTROL_DE_TRANSPORTE.Vehiculos;

namespace PGII_CONTROL_DE_TRANSPORTE
{
    public partial class FrmOperativos : Form
    {
        private clsOperativo_CN negocio = new clsOperativo_CN();
        public FrmOperativos()
        {
            InitializeComponent();
            this.Load += FrmOperativos_Load;
        }

        private void FrmOperativos_Load(object sender, EventArgs e)
        {
            if (dgvOperativos.Columns["ID"] != null)
            {
                dgvOperativos.Columns["ID"].Visible = false;
            }
            if (dgvInspectores.Columns["id_Operativo"] != null)
            {
                dgvInspectores.Columns["id_Operativo"].Visible = false;
            }

            txtid.Text = negocio.ObtenerIDDisponible().ToString();

            this.WindowState = FormWindowState.Maximized;
            dgvOperativos.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlinterfaz.Dock = DockStyle.Left;
            pnltop.Dock = DockStyle.Top;
            pnlfondo.Dock = DockStyle.Fill;
            pnlregistro.Dock = DockStyle.Right;
            pnlfondo.Dock = DockStyle.Fill;

            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
            this.UpdateStyles();

            PersonalizarDataGridView(dgvOperativos);
            PersonalizarDataGridView(dgvInspectores);
            CentrarYReducirPanel();

            // -------------------LOAD - INTERFAZ

            AsignarEventos(pnlinicio, lblinicio, pic1, () => { AbrirFormulario(new FrmMenusPrincipal()); });
            AsignarEventos(pnlconductores, lblconductores, pic2, () => { AbrirFormulario(new FrmConductores()); });
            AsignarEventos(pnlvehiculos, lblvehiculos, pic3, () => { AbrirFormulario(new FrmVehiculos()); });
            AsignarEventos(pnlmultas, lblmultas, pic4, () => { AbrirFormulario(new FrmMultass()); });
            AsignarEventos(pnlreportes, lblreportes, pic6, () => { AbrirFormulario(new FrmReportes()); });
            AsignarEventos(pnlinspectores, lblinspectores, pic7, () => { AbrirFormulario(new FrmInspectores()); });

            dgvOperativos.DataSource = negocio.mtdObtenerOperativos();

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

        private void lblfecha_registro_Click(object sender, EventArgs e)
        {

        }

        private void txtplaca_TextChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }


        private void btnbusqueda_Click(object sender, EventArgs e)
        {
            FrmlistaInspectores frm = new FrmlistaInspectores();

            if (frm.ShowDialog() == DialogResult.OK)
            {
                int id = frm.InspectorID;
                string cargo = frm.InspectorCargo;

                // Puedes usar los datos como desees:
                txtidIn.Text = id.ToString();
                txtCargoins.Text = cargo;
            }
        }

        private void btnagregarIns_Click(object sender, EventArgs e)
        {
            // Validar campos vacíos si deseas
            if (string.IsNullOrWhiteSpace(txtid.Text) ||
                string.IsNullOrWhiteSpace(txtidIn.Text) ||
                string.IsNullOrWhiteSpace(txtCargoins.Text) ||
                string.IsNullOrWhiteSpace(txthorains.Text))
            {
                MessageBox.Show("Completa todos los campos antes de agregar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!decimal.TryParse(txthorains.Text.Trim(), out decimal horasTrabajadas))
            {
                MessageBox.Show("Por favor, ingresa un número válido para Horas Trabajadas.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string nuevoIdInspector = txtidIn.Text.Trim();

            // Validar si ya existe el id_inspector en el DataGridView
            foreach (DataGridViewRow fila in dgvInspectores.Rows)
            {
                if (fila.Cells["id_inspector"].Value != null &&
                    fila.Cells["id_inspector"].Value.ToString() == nuevoIdInspector)
                {
                    MessageBox.Show("El inspector ya está agregado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return; // Sale del método sin agregar
                }
            }

            // Agregar fila al DataGridView
            dgvInspectores.Rows.Add(
                txtid.Text,
                txtidIn.Text,
                txtCargoins.Text,
                txthorains.Text
            );
            ActualizarCantidadInspectores();
        }

        private void btnEliminarIns_Click(object sender, EventArgs e)
        {
            if (dgvInspectores.SelectedRows.Count > 0)
            {
                // Confirmar eliminación (opcional)
                var result = MessageBox.Show("¿Desea eliminar el inspector seleccionado?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    foreach (DataGridViewRow row in dgvInspectores.SelectedRows)
                    {
                        dgvInspectores.Rows.Remove(row);
                    }
                    ActualizarCantidadInspectores();
                }
            }
            else
            {
                MessageBox.Show("Seleccione una fila para eliminar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void ActualizarCantidadInspectores()
        {
            // Resta una fila si la propiedad AllowUserToAddRows está activada (fila nueva)
            int totalInspectores = dgvInspectores.AllowUserToAddRows ? dgvInspectores.Rows.Count - 1 : dgvInspectores.Rows.Count;
            txtCinspectores.Text = totalInspectores.ToString();
        }


        private void btnagregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtid.Text) ||
        string.IsNullOrWhiteSpace(txtFecha.Text) ||
        string.IsNullOrWhiteSpace(txtHini.Text) ||
        string.IsNullOrWhiteSpace(txtHfin.Text) ||
        string.IsNullOrWhiteSpace(txtpolicias.Text) ||
        string.IsNullOrWhiteSpace(txtCinspectores.Text) ||
        string.IsNullOrWhiteSpace(txtdirrecion.Text) ||
        string.IsNullOrWhiteSpace(txtmotivo.Text) ||
        string.IsNullOrWhiteSpace(txtresultado.Text))
            {
                MessageBox.Show("Por favor, completa todos los campos antes de agregar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtpolicias.Text.Trim(), out int cantidadPolicias))
            {
                MessageBox.Show("Por favor, ingresa un número entero válido para Cantidad de Policías.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!TimeSpan.TryParse(txtHini.Text, out TimeSpan horaInicio) ||
       !TimeSpan.TryParse(txtHfin.Text, out TimeSpan horaFin))
            {
                MessageBox.Show("Por favor, ingresa horas válidas en los campos Hora Inicio y Hora Fin.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (horaInicio > horaFin)
            {
                MessageBox.Show("La Hora de Inicio no puede ser mayor que la Hora Final.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 1. Crear el objeto del operativo
            clsOperativo_CE operativo = new clsOperativo_CE
            {
                IdOperativo = int.Parse(txtid.Text),
                FechaOperativo = DateTime.Parse(txtFecha.Text),
                HoraInicio = TimeSpan.Parse(txtHini.Text),
                HoraFin = TimeSpan.Parse(txtHfin.Text),
                CantidadPolicias = int.Parse(txtpolicias.Text),
                CantidadInspectores = int.Parse(txtCinspectores.Text),
                Direccion = txtdirrecion.Text,
                MotivoOperativo = txtmotivo.Text,
                Resultado = txtresultado.Text
            };

            // 2. Insertar el operativo
            negocio.mtdAgregarOperativo(operativo);

            // 3. Insertar inspectores asociados
            foreach (DataGridViewRow fila in dgvInspectores.Rows)
            {
                if (fila.IsNewRow) continue; // Evita procesar la fila vacía del final

                clsOperativo_CE inspector = new clsOperativo_CE
                {
                    IdOperativo = operativo.IdOperativo,
                    IdInspector = int.Parse(fila.Cells["id_inspector"].Value.ToString()),
                    Rol = fila.Cells["Rol"].Value.ToString(),
                    HorasTrabajadas = decimal.Parse(fila.Cells["Horas_Trabajadas"].Value?.ToString())
                };

                negocio.mtdAgregarInspectorAlOperativo(inspector);
            }

            MessageBox.Show("Operativo e inspectores registrados correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            dgvOperativos.DataSource = negocio.mtdObtenerOperativos();

        }

        private void btneditar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtid.Text) ||
        string.IsNullOrWhiteSpace(txtFecha.Text) ||
        string.IsNullOrWhiteSpace(txtHini.Text) ||
        string.IsNullOrWhiteSpace(txtHfin.Text) ||
        string.IsNullOrWhiteSpace(txtpolicias.Text) ||
        string.IsNullOrWhiteSpace(txtCinspectores.Text) ||
        string.IsNullOrWhiteSpace(txtdirrecion.Text) ||
        string.IsNullOrWhiteSpace(txtmotivo.Text) ||
        string.IsNullOrWhiteSpace(txtresultado.Text))
                {
                    MessageBox.Show("Por favor, completa todos los campos antes de agregar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                // Validar que haya un operativo seleccionado para editar
                if (string.IsNullOrWhiteSpace(txtid.Text))
                {
                    MessageBox.Show("Seleccione un operativo válido para editar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!int.TryParse(txtpolicias.Text.Trim(), out int cantidadPolicias))
                {
                    MessageBox.Show("Por favor, ingresa un número entero válido para Cantidad de Policías.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (!TimeSpan.TryParse(txtHini.Text, out TimeSpan horaInicio) ||
       !TimeSpan.TryParse(txtHfin.Text, out TimeSpan horaFin))
                {
                    MessageBox.Show("Por favor, ingresa horas válidas en los campos Hora Inicio y Hora Fin.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (horaInicio > horaFin)
                {
                    MessageBox.Show("La Hora de Inicio no puede ser mayor que la Hora Final.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }


                // Crear objeto con datos actualizados
                clsOperativo_CE operativoActualizado = new clsOperativo_CE
                {
                    IdOperativo = int.Parse(txtid.Text),
                    FechaOperativo = DateTime.Parse(txtFecha.Text),
                    HoraInicio = TimeSpan.Parse(txtHini.Text),
                    HoraFin = TimeSpan.Parse(txtHfin.Text),
                    CantidadPolicias = int.Parse(txtpolicias.Text),
                    CantidadInspectores = int.Parse(txtCinspectores.Text),
                    Direccion = txtdirrecion.Text,
                    MotivoOperativo = txtmotivo.Text,
                    Resultado = txtresultado.Text
                };

                // Llamar a la capa negocio para actualizar el operativo
                negocio.mtdActualizarOperativo(operativoActualizado);

                // Opcional: actualizar la lista en el DataGridView
                dgvOperativos.DataSource = negocio.mtdObtenerOperativos();

                MessageBox.Show("Operativo actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar operativo: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvOperativos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow fila = dgvOperativos.Rows[e.RowIndex];

            // Asumiendo que los nombres de las columnas en el dgvOperativos coinciden con los campos:
            txtid.Text = fila.Cells["ID"].Value?.ToString() ?? "";
            txtFecha.Text = fila.Cells["Fecha_operativo"].Value?.ToString() ?? "";
            txtHini.Text = fila.Cells["hora_ini"].Value?.ToString() ?? "";
            txtHfin.Text = fila.Cells["hora_fin"].Value?.ToString() ?? "";
            txtpolicias.Text = fila.Cells["cantidad_policias"].Value?.ToString() ?? "";
            txtCinspectores.Text = fila.Cells["cant_inspectores"].Value?.ToString() ?? "";
            txtdirrecion.Text = fila.Cells["direccion"].Value?.ToString() ?? "";
            txtmotivo.Text = fila.Cells["Motivo_Operativo"].Value?.ToString() ?? "";
            txtresultado.Text = fila.Cells["Resultado"].Value?.ToString() ?? "";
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

        private void pnlTarjeta_Paint(object sender, PaintEventArgs e)
        {
            
        }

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

        private void pnlfondo_Paint(object sender, PaintEventArgs e)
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
