namespace PGII_CONTROL_DE_TRANSPORTE.Estadistica
{
    partial class FrmEstadistica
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmEstadistica));
            this.btnOperativos = new System.Windows.Forms.Button();
            this.btnMultas = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnOperativos
            // 
            this.btnOperativos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(199)))), ((int)(((byte)(184)))));
            this.btnOperativos.Font = new System.Drawing.Font("Yu Gothic", 8.25F, System.Drawing.FontStyle.Bold);
            this.btnOperativos.Location = new System.Drawing.Point(166, 49);
            this.btnOperativos.Margin = new System.Windows.Forms.Padding(2);
            this.btnOperativos.Name = "btnOperativos";
            this.btnOperativos.Size = new System.Drawing.Size(105, 56);
            this.btnOperativos.TabIndex = 3;
            this.btnOperativos.Text = "Operativos";
            this.btnOperativos.UseVisualStyleBackColor = false;
            this.btnOperativos.Click += new System.EventHandler(this.button2_Click);
            this.btnOperativos.MouseEnter += new System.EventHandler(this.button2_MouseEnter);
            this.btnOperativos.MouseLeave += new System.EventHandler(this.button2_MouseLeave);
            // 
            // btnMultas
            // 
            this.btnMultas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(199)))), ((int)(((byte)(184)))));
            this.btnMultas.Font = new System.Drawing.Font("Yu Gothic", 8.25F, System.Drawing.FontStyle.Bold);
            this.btnMultas.Location = new System.Drawing.Point(52, 49);
            this.btnMultas.Margin = new System.Windows.Forms.Padding(2);
            this.btnMultas.Name = "btnMultas";
            this.btnMultas.Size = new System.Drawing.Size(110, 56);
            this.btnMultas.TabIndex = 2;
            this.btnMultas.Text = "Multas";
            this.btnMultas.UseVisualStyleBackColor = false;
            this.btnMultas.Click += new System.EventHandler(this.button1_Click);
            this.btnMultas.MouseEnter += new System.EventHandler(this.button1_MouseEnter);
            this.btnMultas.MouseLeave += new System.EventHandler(this.button1_MouseLeave);
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(199)))), ((int)(((byte)(184)))));
            this.button3.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.button3.Location = new System.Drawing.Point(0, 173);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(407, 44);
            this.button3.TabIndex = 11;
            this.button3.Text = "Menu";
            this.button3.UseVisualStyleBackColor = false;
            // 
            // FrmEstadistica
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(234)))), ((int)(((byte)(224)))));
            this.ClientSize = new System.Drawing.Size(407, 217);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.btnOperativos);
            this.Controls.Add(this.btnMultas);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "FrmEstadistica";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.FrmEstadistica_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnOperativos;
        private System.Windows.Forms.Button btnMultas;
        private System.Windows.Forms.Button button3;
    }
}