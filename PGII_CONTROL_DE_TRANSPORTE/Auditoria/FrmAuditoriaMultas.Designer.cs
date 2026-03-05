namespace PGII_CONTROL_DE_TRANSPORTE.FrmInspector
{
    partial class FrmAuditoriaMultas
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmAuditoriaMultas));
            this.lblregistro = new System.Windows.Forms.Label();
            this.dgvAuditoriasMultas = new System.Windows.Forms.DataGridView();
            this.btnCerrar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAuditoriasMultas)).BeginInit();
            this.SuspendLayout();
            // 
            // lblregistro
            // 
            this.lblregistro.AutoSize = true;
            this.lblregistro.BackColor = System.Drawing.Color.Transparent;
            this.lblregistro.Font = new System.Drawing.Font("Yu Gothic", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblregistro.Location = new System.Drawing.Point(15, 19);
            this.lblregistro.Name = "lblregistro";
            this.lblregistro.Size = new System.Drawing.Size(208, 25);
            this.lblregistro.TabIndex = 156;
            this.lblregistro.Text = "AUDITORIA MULTAS";
            // 
            // dgvAuditoriasMultas
            // 
            this.dgvAuditoriasMultas.AllowUserToAddRows = false;
            this.dgvAuditoriasMultas.AllowUserToDeleteRows = false;
            this.dgvAuditoriasMultas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAuditoriasMultas.Location = new System.Drawing.Point(20, 57);
            this.dgvAuditoriasMultas.Margin = new System.Windows.Forms.Padding(2);
            this.dgvAuditoriasMultas.Name = "dgvAuditoriasMultas";
            this.dgvAuditoriasMultas.ReadOnly = true;
            this.dgvAuditoriasMultas.RowHeadersWidth = 51;
            this.dgvAuditoriasMultas.RowTemplate.Height = 24;
            this.dgvAuditoriasMultas.Size = new System.Drawing.Size(1343, 380);
            this.dgvAuditoriasMultas.TabIndex = 157;
            // 
            // btnCerrar
            // 
            this.btnCerrar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(199)))), ((int)(((byte)(184)))));
            this.btnCerrar.Font = new System.Drawing.Font("Yu Gothic", 8.25F);
            this.btnCerrar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCerrar.Location = new System.Drawing.Point(1280, 450);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(83, 29);
            this.btnCerrar.TabIndex = 158;
            this.btnCerrar.Text = "Cerrar";
            this.btnCerrar.UseVisualStyleBackColor = false;
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);
            // 
            // FrmAuditoriaMultas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(228)))));
            this.ClientSize = new System.Drawing.Size(1385, 491);
            this.Controls.Add(this.btnCerrar);
            this.Controls.Add(this.dgvAuditoriasMultas);
            this.Controls.Add(this.lblregistro);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FrmAuditoriaMultas";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.FrmAuditoriaMultas_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAuditoriasMultas)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblregistro;
        private System.Windows.Forms.DataGridView dgvAuditoriasMultas;
        private System.Windows.Forms.Button btnCerrar;
    }
}