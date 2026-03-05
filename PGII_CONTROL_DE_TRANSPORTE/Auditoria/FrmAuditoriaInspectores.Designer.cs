namespace PGII_CONTROL_DE_TRANSPORTE.Auditoria
{
    partial class FrmAuditoriaInspectores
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmAuditoriaInspectores));
            this.btnCerrar = new System.Windows.Forms.Button();
            this.dgvAuditoriaInspectores = new System.Windows.Forms.DataGridView();
            this.lblregistro = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAuditoriaInspectores)).BeginInit();
            this.SuspendLayout();
            // 
            // btnCerrar
            // 
            this.btnCerrar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(199)))), ((int)(((byte)(184)))));
            this.btnCerrar.Font = new System.Drawing.Font("Yu Gothic", 8.25F);
            this.btnCerrar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCerrar.Location = new System.Drawing.Point(1292, 451);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(71, 28);
            this.btnCerrar.TabIndex = 153;
            this.btnCerrar.Text = "Cerrar";
            this.btnCerrar.UseVisualStyleBackColor = false;
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);
            // 
            // dgvAuditoriaInspectores
            // 
            this.dgvAuditoriaInspectores.AllowUserToAddRows = false;
            this.dgvAuditoriaInspectores.AllowUserToDeleteRows = false;
            this.dgvAuditoriaInspectores.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAuditoriaInspectores.Location = new System.Drawing.Point(20, 57);
            this.dgvAuditoriaInspectores.Margin = new System.Windows.Forms.Padding(2);
            this.dgvAuditoriaInspectores.Name = "dgvAuditoriaInspectores";
            this.dgvAuditoriaInspectores.ReadOnly = true;
            this.dgvAuditoriaInspectores.RowHeadersWidth = 51;
            this.dgvAuditoriaInspectores.RowTemplate.Height = 24;
            this.dgvAuditoriaInspectores.Size = new System.Drawing.Size(1343, 380);
            this.dgvAuditoriaInspectores.TabIndex = 154;
            // 
            // lblregistro
            // 
            this.lblregistro.AutoSize = true;
            this.lblregistro.BackColor = System.Drawing.Color.Transparent;
            this.lblregistro.Font = new System.Drawing.Font("Yu Gothic", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblregistro.Location = new System.Drawing.Point(15, 19);
            this.lblregistro.Name = "lblregistro";
            this.lblregistro.Size = new System.Drawing.Size(265, 25);
            this.lblregistro.TabIndex = 155;
            this.lblregistro.Text = "AUDITORIA INSPECTORES";
            // 
            // FrmAuditoriaInspectores
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(228)))));
            this.ClientSize = new System.Drawing.Size(1385, 491);
            this.Controls.Add(this.lblregistro);
            this.Controls.Add(this.dgvAuditoriaInspectores);
            this.Controls.Add(this.btnCerrar);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "FrmAuditoriaInspectores";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.FrmAuditoriaInspectores_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAuditoriaInspectores)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.DataGridView dgvAuditoriaInspectores;
        private System.Windows.Forms.Label lblregistro;
    }
}