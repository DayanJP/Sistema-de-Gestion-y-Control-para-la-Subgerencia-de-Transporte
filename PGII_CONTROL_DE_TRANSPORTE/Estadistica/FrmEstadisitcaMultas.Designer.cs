namespace PGII_CONTROL_DE_TRANSPORTE.Estadistica
{
    partial class FrmEstadisitcaMultas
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmEstadisitcaMultas));
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.btnMes = new System.Windows.Forms.Button();
            this.dtpFecha = new System.Windows.Forms.DateTimePicker();
            this.btnAño = new System.Windows.Forms.Button();
            this.btnhoy = new System.Windows.Forms.Button();
            this.dtpFechaAño = new System.Windows.Forms.DateTimePicker();
            this.pnlInterfaz = new System.Windows.Forms.Panel();
            this.button1 = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.pnlInterfaz.SuspendLayout();
            this.SuspendLayout();
            // 
            // reportViewer1
            // 
            this.reportViewer1.Location = new System.Drawing.Point(208, 1);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.ServerReport.BearerToken = null;
            this.reportViewer1.Size = new System.Drawing.Size(827, 1005);
            this.reportViewer1.TabIndex = 0;
            // 
            // btnMes
            // 
            this.btnMes.Location = new System.Drawing.Point(43, 231);
            this.btnMes.Name = "btnMes";
            this.btnMes.Size = new System.Drawing.Size(104, 44);
            this.btnMes.TabIndex = 1;
            this.btnMes.Text = "Busqueda";
            this.btnMes.UseVisualStyleBackColor = true;
            this.btnMes.Click += new System.EventHandler(this.btnMes_Click);
            // 
            // dtpFecha
            // 
            this.dtpFecha.Location = new System.Drawing.Point(43, 205);
            this.dtpFecha.Name = "dtpFecha";
            this.dtpFecha.Size = new System.Drawing.Size(104, 20);
            this.dtpFecha.TabIndex = 2;
            // 
            // btnAño
            // 
            this.btnAño.Location = new System.Drawing.Point(43, 352);
            this.btnAño.Name = "btnAño";
            this.btnAño.Size = new System.Drawing.Size(104, 44);
            this.btnAño.TabIndex = 3;
            this.btnAño.Text = "Busqueda";
            this.btnAño.UseVisualStyleBackColor = true;
            this.btnAño.Click += new System.EventHandler(this.btnAño_Click);
            // 
            // btnhoy
            // 
            this.btnhoy.Location = new System.Drawing.Point(43, 106);
            this.btnhoy.Name = "btnhoy";
            this.btnhoy.Size = new System.Drawing.Size(104, 44);
            this.btnhoy.TabIndex = 4;
            this.btnhoy.Text = "Dia de Hoy";
            this.btnhoy.UseVisualStyleBackColor = true;
            this.btnhoy.Click += new System.EventHandler(this.btnhoy_Click);
            // 
            // dtpFechaAño
            // 
            this.dtpFechaAño.Location = new System.Drawing.Point(43, 326);
            this.dtpFechaAño.Name = "dtpFechaAño";
            this.dtpFechaAño.Size = new System.Drawing.Size(104, 20);
            this.dtpFechaAño.TabIndex = 5;
            // 
            // pnlInterfaz
            // 
            this.pnlInterfaz.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(72)))), ((int)(((byte)(109)))));
            this.pnlInterfaz.Controls.Add(this.button1);
            this.pnlInterfaz.Controls.Add(this.label2);
            this.pnlInterfaz.Controls.Add(this.label1);
            this.pnlInterfaz.Controls.Add(this.btnMes);
            this.pnlInterfaz.Controls.Add(this.dtpFechaAño);
            this.pnlInterfaz.Controls.Add(this.dtpFecha);
            this.pnlInterfaz.Controls.Add(this.btnhoy);
            this.pnlInterfaz.Controls.Add(this.btnAño);
            this.pnlInterfaz.Location = new System.Drawing.Point(2, 12);
            this.pnlInterfaz.Name = "pnlInterfaz";
            this.pnlInterfaz.Size = new System.Drawing.Size(200, 819);
            this.pnlInterfaz.TabIndex = 6;
            this.pnlInterfaz.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(43, 440);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(104, 44);
            this.button1.TabIndex = 10;
            this.button1.Text = "Menu";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label2.Location = new System.Drawing.Point(40, 177);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(101, 16);
            this.label2.TabIndex = 8;
            this.label2.Text = "Ingrese el  Mes:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label1.Location = new System.Drawing.Point(40, 298);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(96, 16);
            this.label1.TabIndex = 7;
            this.label1.Text = "Ingrese el Año:";
            // 
            // FrmEstadisitcaMultas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1035, 995);
            this.Controls.Add(this.pnlInterfaz);
            this.Controls.Add(this.reportViewer1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FrmEstadisitcaMultas";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Estadistias Multas";
            this.Load += new System.EventHandler(this.FrmEstadisitcaMultas_Load);
            this.pnlInterfaz.ResumeLayout(false);
            this.pnlInterfaz.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private System.Windows.Forms.Button btnMes;
        private System.Windows.Forms.DateTimePicker dtpFecha;
        private System.Windows.Forms.Button btnAño;
        private System.Windows.Forms.Button btnhoy;
        private System.Windows.Forms.DateTimePicker dtpFechaAño;
        private System.Windows.Forms.Panel pnlInterfaz;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button1;
    }
}