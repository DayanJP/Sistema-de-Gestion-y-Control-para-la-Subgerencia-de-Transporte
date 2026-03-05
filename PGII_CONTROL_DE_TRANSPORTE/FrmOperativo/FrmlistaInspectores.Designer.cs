namespace PGII_CONTROL_DE_TRANSPORTE.FrmOperativo
{
    partial class FrmlistaInspectores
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmlistaInspectores));
            this.dgvInspectores = new System.Windows.Forms.DataGridView();
            this.id_inspector = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.categoria = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInspectores)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvInspectores
            // 
            this.dgvInspectores.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvInspectores.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.id_inspector,
            this.categoria});
            this.dgvInspectores.Location = new System.Drawing.Point(9, 10);
            this.dgvInspectores.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dgvInspectores.Name = "dgvInspectores";
            this.dgvInspectores.RowHeadersWidth = 51;
            this.dgvInspectores.RowTemplate.Height = 24;
            this.dgvInspectores.Size = new System.Drawing.Size(637, 246);
            this.dgvInspectores.TabIndex = 0;
            this.dgvInspectores.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvInspectores_CellDoubleClick);
            this.dgvInspectores.DoubleClick += new System.EventHandler(this.dgvInspectores_DoubleClick);
            // 
            // id_inspector
            // 
            this.id_inspector.DataPropertyName = "id_inspector";
            this.id_inspector.HeaderText = "ID";
            this.id_inspector.MinimumWidth = 6;
            this.id_inspector.Name = "id_inspector";
            this.id_inspector.Width = 125;
            // 
            // categoria
            // 
            this.categoria.DataPropertyName = "categoria";
            this.categoria.HeaderText = "categoria";
            this.categoria.MinimumWidth = 6;
            this.categoria.Name = "categoria";
            this.categoria.Width = 125;
            // 
            // FrmlistaInspectores
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(234)))), ((int)(((byte)(224)))));
            this.ClientSize = new System.Drawing.Size(662, 271);
            this.Controls.Add(this.dgvInspectores);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "FrmlistaInspectores";
            this.Load += new System.EventHandler(this.FrmlistaInspectores_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvInspectores)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvInspectores;
        private System.Windows.Forms.DataGridViewTextBoxColumn id_inspector;
        private System.Windows.Forms.DataGridViewTextBoxColumn categoria;
    }
}