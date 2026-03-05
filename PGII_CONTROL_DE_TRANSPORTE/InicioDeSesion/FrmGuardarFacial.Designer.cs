namespace PGII_CONTROL_DE_TRANSPORTE
{
    partial class FrmGuardarFacial
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.BtnEleminar = new System.Windows.Forms.Button();
            this.lblAyuda = new System.Windows.Forms.Label();
            this.Timer = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(93, 139);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(481, 277);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // BtnEleminar
            // 
            this.BtnEleminar.Location = new System.Drawing.Point(262, 440);
            this.BtnEleminar.Name = "BtnEleminar";
            this.BtnEleminar.Size = new System.Drawing.Size(114, 53);
            this.BtnEleminar.TabIndex = 1;
            this.BtnEleminar.Text = "Eliminar";
            this.BtnEleminar.UseVisualStyleBackColor = true;
            this.BtnEleminar.Click += new System.EventHandler(this.btnEliminarFoto_Click);
            // 
            // lblAyuda
            // 
            this.lblAyuda.AutoSize = true;
            this.lblAyuda.Font = new System.Drawing.Font("Microsoft Sans Serif", 22.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAyuda.Location = new System.Drawing.Point(86, 81);
            this.lblAyuda.Name = "lblAyuda";
            this.lblAyuda.Size = new System.Drawing.Size(118, 42);
            this.lblAyuda.TabIndex = 3;
            this.lblAyuda.Text = "label1";
            // 
            // Timer
            // 
            this.Timer.Interval = 5;
            this.Timer.Tick += new System.EventHandler(this.Timer_Tick);
            // 
            // FrmGuardarFacial
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(895, 597);
            this.Controls.Add(this.lblAyuda);
            this.Controls.Add(this.BtnEleminar);
            this.Controls.Add(this.pictureBox1);
            this.Name = "FrmGuardarFacial";
            this.Text = "FrmGuardarFacial";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FrmReconocimientoFacial_FormClosing);
            this.Load += new System.EventHandler(this.FrmGuardarFacial_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button BtnEleminar;
        private System.Windows.Forms.Label lblAyuda;
        private System.Windows.Forms.Timer Timer;
    }
}