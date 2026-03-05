namespace PGII_CONTROL_DE_TRANSPORTE
{
    partial class TarjetaUsuario
    {
        /// <summary> 
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de componentes

        /// <summary> 
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnl = new Guna.UI2.WinForms.Guna2Panel();
            this.lblCorreo = new System.Windows.Forms.Label();
            this.lblNombre = new System.Windows.Forms.Label();
            this.picUsuario = new Guna.UI2.WinForms.Guna2ImageButton();
            this.pnl.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl
            // 
            this.pnl.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(160)))), ((int)(((byte)(185)))));
            this.pnl.BorderRadius = 25;
            this.pnl.BorderThickness = 2;
            this.pnl.Controls.Add(this.lblCorreo);
            this.pnl.Controls.Add(this.lblNombre);
            this.pnl.Controls.Add(this.picUsuario);
            this.pnl.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(49)))), ((int)(((byte)(72)))));
            this.pnl.Location = new System.Drawing.Point(6, 33);
            this.pnl.Name = "pnl";
            this.pnl.Size = new System.Drawing.Size(180, 80);
            this.pnl.TabIndex = 52;
            // 
            // lblCorreo
            // 
            this.lblCorreo.AutoSize = true;
            this.lblCorreo.BackColor = System.Drawing.Color.Transparent;
            this.lblCorreo.Font = new System.Drawing.Font("Yu Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCorreo.ForeColor = System.Drawing.Color.White;
            this.lblCorreo.Location = new System.Drawing.Point(61, 45);
            this.lblCorreo.Name = "lblCorreo";
            this.lblCorreo.Size = new System.Drawing.Size(75, 16);
            this.lblCorreo.TabIndex = 50;
            this.lblCorreo.Text = "CargoActual";
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.BackColor = System.Drawing.Color.Transparent;
            this.lblNombre.Font = new System.Drawing.Font("Yu Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNombre.ForeColor = System.Drawing.Color.White;
            this.lblNombre.Location = new System.Drawing.Point(61, 20);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(88, 16);
            this.lblNombre.TabIndex = 49;
            this.lblNombre.Text = "Usuario Admin";
            this.lblNombre.Click += new System.EventHandler(this.lblNombre_Click);
            // 
            // picUsuario
            // 
            this.picUsuario.BackColor = System.Drawing.Color.Transparent;
            this.picUsuario.CheckedState.ImageSize = new System.Drawing.Size(64, 64);
            this.picUsuario.Dock = System.Windows.Forms.DockStyle.Left;
            this.picUsuario.HoverState.Image = global::PGII_CONTROL_DE_TRANSPORTE.Properties.Resources.USUARIOPERFILRELLENO;
            this.picUsuario.HoverState.ImageSize = new System.Drawing.Size(64, 64);
            this.picUsuario.Image = global::PGII_CONTROL_DE_TRANSPORTE.Properties.Resources.USUARIOPERFIL;
            this.picUsuario.ImageOffset = new System.Drawing.Point(0, 0);
            this.picUsuario.ImageRotate = 0F;
            this.picUsuario.Location = new System.Drawing.Point(0, 0);
            this.picUsuario.Name = "picUsuario";
            this.picUsuario.PressedState.ImageSize = new System.Drawing.Size(64, 64);
            this.picUsuario.Size = new System.Drawing.Size(64, 80);
            this.picUsuario.TabIndex = 48;
            // 
            // TarjetaUsuario
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnl);
            this.Name = "TarjetaUsuario";
            this.Size = new System.Drawing.Size(194, 150);
            this.Load += new System.EventHandler(this.TarjetaUsuario_Load);
            this.pnl.ResumeLayout(false);
            this.pnl.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel pnl;
        private Guna.UI2.WinForms.Guna2ImageButton picUsuario;
        private System.Windows.Forms.Label lblCorreo;
        private System.Windows.Forms.Label lblNombre;
    }
}
