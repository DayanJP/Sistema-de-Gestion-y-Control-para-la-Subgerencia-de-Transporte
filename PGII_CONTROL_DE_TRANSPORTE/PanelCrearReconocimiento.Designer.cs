namespace PGII_CONTROL_DE_TRANSPORTE
{
    partial class PanelCrearReconocimiento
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
                // Tu lógica personalizada
                DetenerCamara();
                if (_reconocedor != null)
                {
                    _reconocedor.Dispose();
                    _reconocedor = null;
                }
                if (_detector != null)
                {
                    _detector.Dispose();
                    _detector = null;
                }

                // Limpieza de componentes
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PanelCrearReconocimiento));
            this.pnliniciogrupo = new Guna.UI2.WinForms.Guna2Panel();
            this.lblAyuda = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pnlbottomgrupo = new Guna.UI2.WinForms.Guna2Panel();
            this.pnltopgrupo = new Guna.UI2.WinForms.Guna2Panel();
            this.txttitulo = new System.Windows.Forms.Label();
            this.piclogo = new System.Windows.Forms.PictureBox();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.pnliniciogrupo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.pnltopgrupo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.piclogo)).BeginInit();
            this.SuspendLayout();
            // 
            // pnliniciogrupo
            // 
            this.pnliniciogrupo.BackColor = System.Drawing.Color.Transparent;
            this.pnliniciogrupo.BorderRadius = 30;
            this.pnliniciogrupo.Controls.Add(this.lblAyuda);
            this.pnliniciogrupo.Controls.Add(this.pictureBox1);
            this.pnliniciogrupo.Controls.Add(this.pnlbottomgrupo);
            this.pnliniciogrupo.Controls.Add(this.pnltopgrupo);
            this.pnliniciogrupo.Controls.Add(this.piclogo);
            this.pnliniciogrupo.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(234)))), ((int)(((byte)(224)))));
            this.pnliniciogrupo.Location = new System.Drawing.Point(0, 0);
            this.pnliniciogrupo.Margin = new System.Windows.Forms.Padding(4);
            this.pnliniciogrupo.Name = "pnliniciogrupo";
            this.pnliniciogrupo.Size = new System.Drawing.Size(491, 516);
            this.pnliniciogrupo.TabIndex = 23;
            this.pnliniciogrupo.UseTransparentBackground = true;
            this.pnliniciogrupo.Paint += new System.Windows.Forms.PaintEventHandler(this.pnliniciogrupo_Paint);
            // 
            // lblAyuda
            // 
            this.lblAyuda.AutoSize = true;
            this.lblAyuda.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAyuda.Location = new System.Drawing.Point(76, 92);
            this.lblAyuda.Name = "lblAyuda";
            this.lblAyuda.Size = new System.Drawing.Size(44, 16);
            this.lblAyuda.TabIndex = 17;
            this.lblAyuda.Text = "label1";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.PapayaWhip;
            this.pictureBox1.Location = new System.Drawing.Point(60, 137);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(371, 251);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 16;
            this.pictureBox1.TabStop = false;
            // 
            // pnlbottomgrupo
            // 
            this.pnlbottomgrupo.BorderRadius = 25;
            this.pnlbottomgrupo.CustomizableEdges.TopLeft = false;
            this.pnlbottomgrupo.CustomizableEdges.TopRight = false;
            this.pnlbottomgrupo.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(49)))), ((int)(((byte)(72)))));
            this.pnlbottomgrupo.Location = new System.Drawing.Point(-1, 459);
            this.pnlbottomgrupo.Margin = new System.Windows.Forms.Padding(4);
            this.pnlbottomgrupo.Name = "pnlbottomgrupo";
            this.pnlbottomgrupo.Size = new System.Drawing.Size(492, 57);
            this.pnlbottomgrupo.TabIndex = 1;
            // 
            // pnltopgrupo
            // 
            this.pnltopgrupo.BorderRadius = 25;
            this.pnltopgrupo.Controls.Add(this.txttitulo);
            this.pnltopgrupo.CustomizableEdges.BottomLeft = false;
            this.pnltopgrupo.CustomizableEdges.BottomRight = false;
            this.pnltopgrupo.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(49)))), ((int)(((byte)(72)))));
            this.pnltopgrupo.Location = new System.Drawing.Point(-1, 0);
            this.pnltopgrupo.Margin = new System.Windows.Forms.Padding(4);
            this.pnltopgrupo.Name = "pnltopgrupo";
            this.pnltopgrupo.Size = new System.Drawing.Size(492, 58);
            this.pnltopgrupo.TabIndex = 0;
            // 
            // txttitulo
            // 
            this.txttitulo.AutoSize = true;
            this.txttitulo.Font = new System.Drawing.Font("Yu Gothic", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txttitulo.ForeColor = System.Drawing.Color.Transparent;
            this.txttitulo.Location = new System.Drawing.Point(68, 15);
            this.txttitulo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.txttitulo.Name = "txttitulo";
            this.txttitulo.Size = new System.Drawing.Size(346, 31);
            this.txttitulo.TabIndex = 9;
            this.txttitulo.Text = "¡MUESTRA TU MEJOR CARA!";
            // 
            // piclogo
            // 
            this.piclogo.Image = ((System.Drawing.Image)(resources.GetObject("piclogo.Image")));
            this.piclogo.Location = new System.Drawing.Point(3, 59);
            this.piclogo.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.piclogo.Name = "piclogo";
            this.piclogo.Size = new System.Drawing.Size(67, 62);
            this.piclogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.piclogo.TabIndex = 15;
            this.piclogo.TabStop = false;
            // 
            // PanelCrearReconocimiento
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(49)))), ((int)(((byte)(72)))));
            this.Controls.Add(this.pnliniciogrupo);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "PanelCrearReconocimiento";
            this.Size = new System.Drawing.Size(491, 516);
            this.pnliniciogrupo.ResumeLayout(false);
            this.pnliniciogrupo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.pnltopgrupo.ResumeLayout(false);
            this.pnltopgrupo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.piclogo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel pnliniciogrupo;
        private System.Windows.Forms.PictureBox pictureBox1;
        private Guna.UI2.WinForms.Guna2Panel pnlbottomgrupo;
        private Guna.UI2.WinForms.Guna2Panel pnltopgrupo;
        private System.Windows.Forms.Label txttitulo;
        private System.Windows.Forms.PictureBox piclogo;
        private System.Windows.Forms.Label lblAyuda;
        private System.Windows.Forms.Timer timer1;
    }
}
