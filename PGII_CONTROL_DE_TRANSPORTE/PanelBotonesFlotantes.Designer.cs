namespace PGII_CONTROL_DE_TRANSPORTE
{
    partial class PanelBotonesFlotantes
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
            if (disposing)
            {
                // Limpiar eventos
                BotonOpcion1Click = null;
                BotonOpcion2Click = null;

                if (components != null)
                {
                    components.Dispose();
                }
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
            this.pnlbotonesflotantes = new Guna.UI2.WinForms.Guna2Panel();
            this.btnOpcion1 = new Guna.UI2.WinForms.Guna2Button();
            this.btnOpcion2 = new Guna.UI2.WinForms.Guna2Button();
            this.pnlbotonesflotantes.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlbotonesflotantes
            // 
            this.pnlbotonesflotantes.BackColor = System.Drawing.Color.Transparent;
            this.pnlbotonesflotantes.BorderRadius = 25;
            this.pnlbotonesflotantes.Controls.Add(this.btnOpcion1);
            this.pnlbotonesflotantes.Controls.Add(this.btnOpcion2);
            this.pnlbotonesflotantes.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(72)))), ((int)(((byte)(109)))));
            this.pnlbotonesflotantes.Location = new System.Drawing.Point(4, 5);
            this.pnlbotonesflotantes.Name = "pnlbotonesflotantes";
            this.pnlbotonesflotantes.ShadowDecoration.BorderRadius = 20;
            this.pnlbotonesflotantes.ShadowDecoration.Enabled = true;
            this.pnlbotonesflotantes.ShadowDecoration.Shadow = new System.Windows.Forms.Padding(0, 0, 5, 5);
            this.pnlbotonesflotantes.Size = new System.Drawing.Size(169, 197);
            this.pnlbotonesflotantes.TabIndex = 161;
            // 
            // btnOpcion1
            // 
            this.btnOpcion1.BackColor = System.Drawing.Color.Transparent;
            this.btnOpcion1.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(160)))), ((int)(((byte)(185)))));
            this.btnOpcion1.BorderRadius = 10;
            this.btnOpcion1.BorderThickness = 2;
            this.btnOpcion1.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnOpcion1.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnOpcion1.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnOpcion1.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnOpcion1.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(234)))), ((int)(((byte)(224)))));
            this.btnOpcion1.Font = new System.Drawing.Font("Yu Gothic", 11.25F, System.Drawing.FontStyle.Bold);
            this.btnOpcion1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(49)))), ((int)(((byte)(72)))));
            this.btnOpcion1.Location = new System.Drawing.Point(3, 56);
            this.btnOpcion1.Name = "btnOpcion1";
            this.btnOpcion1.Size = new System.Drawing.Size(164, 44);
            this.btnOpcion1.TabIndex = 58;
            this.btnOpcion1.Text = "Ets. Operativos";
            // 
            // btnOpcion2
            // 
            this.btnOpcion2.BackColor = System.Drawing.Color.Transparent;
            this.btnOpcion2.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(160)))), ((int)(((byte)(185)))));
            this.btnOpcion2.BorderRadius = 10;
            this.btnOpcion2.BorderThickness = 2;
            this.btnOpcion2.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnOpcion2.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnOpcion2.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnOpcion2.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnOpcion2.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(234)))), ((int)(((byte)(224)))));
            this.btnOpcion2.Font = new System.Drawing.Font("Yu Gothic", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOpcion2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(49)))), ((int)(((byte)(72)))));
            this.btnOpcion2.Location = new System.Drawing.Point(4, 106);
            this.btnOpcion2.Name = "btnOpcion2";
            this.btnOpcion2.Size = new System.Drawing.Size(164, 44);
            this.btnOpcion2.TabIndex = 57;
            this.btnOpcion2.Text = "Est. Multas";
            // 
            // PanelBotonesFlotantes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(72)))), ((int)(((byte)(109)))));
            this.Controls.Add(this.pnlbotonesflotantes);
            this.Name = "PanelBotonesFlotantes";
            this.Size = new System.Drawing.Size(180, 208);
            this.Load += new System.EventHandler(this.PanelBotonesFlotantes_Load);
            this.pnlbotonesflotantes.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel pnlbotonesflotantes;
        private Guna.UI2.WinForms.Guna2Button btnOpcion1;
        private Guna.UI2.WinForms.Guna2Button btnOpcion2;
    }
}
