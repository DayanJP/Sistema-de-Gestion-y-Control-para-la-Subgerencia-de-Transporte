namespace PGII_CONTROL_DE_TRANSPORTE
{
    partial class FrmCrearCuenta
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmCrearCuenta));
            this.btncrear = new System.Windows.Forms.Button();
            this.btncancelar = new System.Windows.Forms.Button();
            this.txtvigencia = new System.Windows.Forms.MaskedTextBox();
            this.lblcargo = new System.Windows.Forms.Label();
            this.lblclave = new System.Windows.Forms.Label();
            this.lblvigencia = new System.Windows.Forms.Label();
            this.txtcargo = new System.Windows.Forms.ComboBox();
            this.gpdatos = new System.Windows.Forms.GroupBox();
            this.txtdni = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lblnomcorreo = new System.Windows.Forms.Label();
            this.lblnomcontra = new System.Windows.Forms.Label();
            this.lblnomuser = new System.Windows.Forms.Label();
            this.lblnomisp = new System.Windows.Forms.Label();
            this.txtusuario = new System.Windows.Forms.TextBox();
            this.piccontrasenia = new System.Windows.Forms.PictureBox();
            this.piccorreo = new System.Windows.Forms.PictureBox();
            this.picdni = new System.Windows.Forms.PictureBox();
            this.picusuario = new System.Windows.Forms.PictureBox();
            this.txtcorreo = new System.Windows.Forms.TextBox();
            this.txtID = new System.Windows.Forms.TextBox();
            this.txtpassword = new System.Windows.Forms.TextBox();
            this.txtclave = new System.Windows.Forms.TextBox();
            this.pnliniciogrupo = new Guna.UI2.WinForms.Guna2Panel();
            this.pnlbottomgrupo = new Guna.UI2.WinForms.Guna2Panel();
            this.picsoporte = new System.Windows.Forms.PictureBox();
            this.lblsoporte = new System.Windows.Forms.Label();
            this.picpin = new System.Windows.Forms.PictureBox();
            this.pnltopgrupo = new Guna.UI2.WinForms.Guna2Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.piccargo = new System.Windows.Forms.PictureBox();
            this.picvigencia = new System.Windows.Forms.PictureBox();
            this.piclogo = new System.Windows.Forms.PictureBox();
            this.pictureBox8 = new System.Windows.Forms.PictureBox();
            this.gpdatos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.piccontrasenia)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.piccorreo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picdni)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picusuario)).BeginInit();
            this.pnliniciogrupo.SuspendLayout();
            this.pnlbottomgrupo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picsoporte)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picpin)).BeginInit();
            this.pnltopgrupo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.piccargo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picvigencia)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.piclogo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox8)).BeginInit();
            this.SuspendLayout();
            // 
            // btncrear
            // 
            this.btncrear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(199)))), ((int)(((byte)(184)))));
            this.btncrear.Font = new System.Drawing.Font("Yu Gothic", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btncrear.Location = new System.Drawing.Point(7, 245);
            this.btncrear.Name = "btncrear";
            this.btncrear.Size = new System.Drawing.Size(144, 68);
            this.btncrear.TabIndex = 4;
            this.btncrear.Text = "CREAR CUENTA";
            this.btncrear.UseVisualStyleBackColor = false;
            this.btncrear.Click += new System.EventHandler(this.btncrear_Click);
            this.btncrear.MouseEnter += new System.EventHandler(this.btncrear_MouseEnter);
            this.btncrear.MouseLeave += new System.EventHandler(this.btncrear_MouseLeave);
            // 
            // btncancelar
            // 
            this.btncancelar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(199)))), ((int)(((byte)(184)))));
            this.btncancelar.Font = new System.Drawing.Font("Yu Gothic", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btncancelar.Location = new System.Drawing.Point(7, 319);
            this.btncancelar.Name = "btncancelar";
            this.btncancelar.Size = new System.Drawing.Size(144, 68);
            this.btncancelar.TabIndex = 5;
            this.btncancelar.Text = "CANCELAR";
            this.btncancelar.UseVisualStyleBackColor = false;
            this.btncancelar.Click += new System.EventHandler(this.button3_Click);
            this.btncancelar.MouseEnter += new System.EventHandler(this.btncancelar_MouseEnter);
            this.btncancelar.MouseLeave += new System.EventHandler(this.btncancelar_MouseLeave);
            // 
            // txtvigencia
            // 
            this.txtvigencia.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(199)))), ((int)(((byte)(184)))));
            this.txtvigencia.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtvigencia.Location = new System.Drawing.Point(231, 282);
            this.txtvigencia.Margin = new System.Windows.Forms.Padding(2);
            this.txtvigencia.Mask = "00-00-0000";
            this.txtvigencia.Name = "txtvigencia";
            this.txtvigencia.Size = new System.Drawing.Size(103, 20);
            this.txtvigencia.TabIndex = 160;
            // 
            // lblcargo
            // 
            this.lblcargo.AutoSize = true;
            this.lblcargo.Font = new System.Drawing.Font("Yu Gothic", 8.25F);
            this.lblcargo.Location = new System.Drawing.Point(228, 306);
            this.lblcargo.Name = "lblcargo";
            this.lblcargo.Size = new System.Drawing.Size(37, 14);
            this.lblcargo.TabIndex = 116;
            this.lblcargo.Text = "Cargo";
            // 
            // lblclave
            // 
            this.lblclave.AutoSize = true;
            this.lblclave.Font = new System.Drawing.Font("Yu Gothic", 8.25F);
            this.lblclave.Location = new System.Drawing.Point(230, 347);
            this.lblclave.Name = "lblclave";
            this.lblclave.Size = new System.Drawing.Size(35, 14);
            this.lblclave.TabIndex = 115;
            this.lblclave.Text = "Clave";
            // 
            // lblvigencia
            // 
            this.lblvigencia.AutoSize = true;
            this.lblvigencia.Font = new System.Drawing.Font("Yu Gothic", 8.25F);
            this.lblvigencia.Location = new System.Drawing.Point(228, 266);
            this.lblvigencia.Name = "lblvigencia";
            this.lblvigencia.Size = new System.Drawing.Size(50, 14);
            this.lblvigencia.TabIndex = 114;
            this.lblvigencia.Text = "Vigencia";
            // 
            // txtcargo
            // 
            this.txtcargo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(199)))), ((int)(((byte)(184)))));
            this.txtcargo.FormattingEnabled = true;
            this.txtcargo.Items.AddRange(new object[] {
            "Supervisor"});
            this.txtcargo.Location = new System.Drawing.Point(231, 323);
            this.txtcargo.Name = "txtcargo";
            this.txtcargo.Size = new System.Drawing.Size(100, 21);
            this.txtcargo.TabIndex = 113;
            // 
            // gpdatos
            // 
            this.gpdatos.BackColor = System.Drawing.Color.Transparent;
            this.gpdatos.Controls.Add(this.txtdni);
            this.gpdatos.Controls.Add(this.label1);
            this.gpdatos.Controls.Add(this.lblnomcorreo);
            this.gpdatos.Controls.Add(this.lblnomcontra);
            this.gpdatos.Controls.Add(this.lblnomuser);
            this.gpdatos.Controls.Add(this.lblnomisp);
            this.gpdatos.Controls.Add(this.txtusuario);
            this.gpdatos.Controls.Add(this.piccontrasenia);
            this.gpdatos.Controls.Add(this.piccorreo);
            this.gpdatos.Controls.Add(this.picdni);
            this.gpdatos.Controls.Add(this.picusuario);
            this.gpdatos.Controls.Add(this.txtcorreo);
            this.gpdatos.Controls.Add(this.txtID);
            this.gpdatos.Controls.Add(this.txtpassword);
            this.gpdatos.Font = new System.Drawing.Font("Yu Gothic", 8.25F);
            this.gpdatos.Location = new System.Drawing.Point(163, 52);
            this.gpdatos.Name = "gpdatos";
            this.gpdatos.Size = new System.Drawing.Size(200, 211);
            this.gpdatos.TabIndex = 111;
            this.gpdatos.TabStop = false;
            this.gpdatos.Text = "Datos Importantes";
            // 
            // txtdni
            // 
            this.txtdni.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(199)))), ((int)(((byte)(184)))));
            this.txtdni.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtdni.Font = new System.Drawing.Font("Yu Gothic", 8.25F);
            this.txtdni.Location = new System.Drawing.Point(68, 39);
            this.txtdni.Margin = new System.Windows.Forms.Padding(2);
            this.txtdni.MaxLength = 8;
            this.txtdni.Name = "txtdni";
            this.txtdni.Size = new System.Drawing.Size(100, 25);
            this.txtdni.TabIndex = 46;
            this.txtdni.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtdni.Leave += new System.EventHandler(this.txtdni_Leave_Leave);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Yu Gothic", 8.25F);
            this.label1.Location = new System.Drawing.Point(174, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(21, 14);
            this.label1.TabIndex = 46;
            this.label1.Text = "ID ";
            // 
            // lblnomcorreo
            // 
            this.lblnomcorreo.AutoSize = true;
            this.lblnomcorreo.Font = new System.Drawing.Font("Yu Gothic", 8.25F);
            this.lblnomcorreo.Location = new System.Drawing.Point(65, 157);
            this.lblnomcorreo.Name = "lblnomcorreo";
            this.lblnomcorreo.Size = new System.Drawing.Size(49, 14);
            this.lblnomcorreo.TabIndex = 45;
            this.lblnomcorreo.Text = "Correo *";
            // 
            // lblnomcontra
            // 
            this.lblnomcontra.AutoSize = true;
            this.lblnomcontra.Font = new System.Drawing.Font("Yu Gothic", 8.25F);
            this.lblnomcontra.Location = new System.Drawing.Point(65, 112);
            this.lblnomcontra.Name = "lblnomcontra";
            this.lblnomcontra.Size = new System.Drawing.Size(73, 14);
            this.lblnomcontra.TabIndex = 44;
            this.lblnomcontra.Text = "Contraseña *";
            // 
            // lblnomuser
            // 
            this.lblnomuser.AutoSize = true;
            this.lblnomuser.Font = new System.Drawing.Font("Yu Gothic", 8.25F);
            this.lblnomuser.Location = new System.Drawing.Point(65, 67);
            this.lblnomuser.Name = "lblnomuser";
            this.lblnomuser.Size = new System.Drawing.Size(54, 14);
            this.lblnomuser.TabIndex = 43;
            this.lblnomuser.Text = "Usuario *";
            // 
            // lblnomisp
            // 
            this.lblnomisp.AutoSize = true;
            this.lblnomisp.Font = new System.Drawing.Font("Yu Gothic", 8.25F);
            this.lblnomisp.Location = new System.Drawing.Point(65, 24);
            this.lblnomisp.Name = "lblnomisp";
            this.lblnomisp.Size = new System.Drawing.Size(90, 14);
            this.lblnomisp.TabIndex = 42;
            this.lblnomisp.Text = "DNI Trabajador *";
            // 
            // txtusuario
            // 
            this.txtusuario.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(199)))), ((int)(((byte)(184)))));
            this.txtusuario.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtusuario.Font = new System.Drawing.Font("Yu Gothic", 8.25F);
            this.txtusuario.Location = new System.Drawing.Point(68, 84);
            this.txtusuario.MaxLength = 10;
            this.txtusuario.Name = "txtusuario";
            this.txtusuario.Size = new System.Drawing.Size(100, 25);
            this.txtusuario.TabIndex = 23;
            this.txtusuario.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // piccontrasenia
            // 
            this.piccontrasenia.Image = global::PGII_CONTROL_DE_TRANSPORTE.Properties.Resources.bloquear;
            this.piccontrasenia.Location = new System.Drawing.Point(18, 129);
            this.piccontrasenia.Name = "piccontrasenia";
            this.piccontrasenia.Size = new System.Drawing.Size(24, 24);
            this.piccontrasenia.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.piccontrasenia.TabIndex = 30;
            this.piccontrasenia.TabStop = false;
            // 
            // piccorreo
            // 
            this.piccorreo.Image = global::PGII_CONTROL_DE_TRANSPORTE.Properties.Resources.correo;
            this.piccorreo.Location = new System.Drawing.Point(18, 174);
            this.piccorreo.Name = "piccorreo";
            this.piccorreo.Size = new System.Drawing.Size(24, 24);
            this.piccorreo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.piccorreo.TabIndex = 31;
            this.piccorreo.TabStop = false;
            // 
            // picdni
            // 
            this.picdni.Image = global::PGII_CONTROL_DE_TRANSPORTE.Properties.Resources.tarjeta_de_identificacion;
            this.picdni.Location = new System.Drawing.Point(18, 40);
            this.picdni.Name = "picdni";
            this.picdni.Size = new System.Drawing.Size(24, 24);
            this.picdni.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picdni.TabIndex = 41;
            this.picdni.TabStop = false;
            // 
            // picusuario
            // 
            this.picusuario.Image = global::PGII_CONTROL_DE_TRANSPORTE.Properties.Resources.nueva_cuenta;
            this.picusuario.Location = new System.Drawing.Point(18, 84);
            this.picusuario.Name = "picusuario";
            this.picusuario.Size = new System.Drawing.Size(24, 24);
            this.picusuario.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picusuario.TabIndex = 29;
            this.picusuario.TabStop = false;
            // 
            // txtcorreo
            // 
            this.txtcorreo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(199)))), ((int)(((byte)(184)))));
            this.txtcorreo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtcorreo.Font = new System.Drawing.Font("Yu Gothic", 8.25F);
            this.txtcorreo.Location = new System.Drawing.Point(68, 174);
            this.txtcorreo.MaxLength = 250;
            this.txtcorreo.Name = "txtcorreo";
            this.txtcorreo.Size = new System.Drawing.Size(100, 25);
            this.txtcorreo.TabIndex = 25;
            this.txtcorreo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtID
            // 
            this.txtID.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(199)))), ((int)(((byte)(184)))));
            this.txtID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtID.Enabled = false;
            this.txtID.Font = new System.Drawing.Font("Yu Gothic", 8.25F);
            this.txtID.Location = new System.Drawing.Point(172, 39);
            this.txtID.Margin = new System.Windows.Forms.Padding(2);
            this.txtID.MaxLength = 200;
            this.txtID.Name = "txtID";
            this.txtID.Size = new System.Drawing.Size(23, 25);
            this.txtID.TabIndex = 38;
            this.txtID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtpassword
            // 
            this.txtpassword.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(199)))), ((int)(((byte)(184)))));
            this.txtpassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtpassword.Font = new System.Drawing.Font("Yu Gothic", 8.25F);
            this.txtpassword.Location = new System.Drawing.Point(68, 129);
            this.txtpassword.MaxLength = 10;
            this.txtpassword.Name = "txtpassword";
            this.txtpassword.Size = new System.Drawing.Size(100, 25);
            this.txtpassword.TabIndex = 24;
            this.txtpassword.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtclave
            // 
            this.txtclave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(199)))), ((int)(((byte)(184)))));
            this.txtclave.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtclave.Font = new System.Drawing.Font("Yu Gothic", 8.25F);
            this.txtclave.Location = new System.Drawing.Point(231, 363);
            this.txtclave.Name = "txtclave";
            this.txtclave.Size = new System.Drawing.Size(100, 25);
            this.txtclave.TabIndex = 28;
            this.txtclave.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtclave.Leave += new System.EventHandler(this.txtclave_Leave);
            // 
            // pnliniciogrupo
            // 
            this.pnliniciogrupo.BackColor = System.Drawing.Color.Transparent;
            this.pnliniciogrupo.BorderRadius = 30;
            this.pnliniciogrupo.Controls.Add(this.lblclave);
            this.pnliniciogrupo.Controls.Add(this.txtvigencia);
            this.pnliniciogrupo.Controls.Add(this.pnlbottomgrupo);
            this.pnliniciogrupo.Controls.Add(this.lblcargo);
            this.pnliniciogrupo.Controls.Add(this.picpin);
            this.pnliniciogrupo.Controls.Add(this.pnltopgrupo);
            this.pnliniciogrupo.Controls.Add(this.gpdatos);
            this.pnliniciogrupo.Controls.Add(this.lblvigencia);
            this.pnliniciogrupo.Controls.Add(this.piccargo);
            this.pnliniciogrupo.Controls.Add(this.txtcargo);
            this.pnliniciogrupo.Controls.Add(this.txtclave);
            this.pnliniciogrupo.Controls.Add(this.btncrear);
            this.pnliniciogrupo.Controls.Add(this.picvigencia);
            this.pnliniciogrupo.Controls.Add(this.btncancelar);
            this.pnliniciogrupo.Controls.Add(this.piclogo);
            this.pnliniciogrupo.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(234)))), ((int)(((byte)(224)))));
            this.pnliniciogrupo.Location = new System.Drawing.Point(219, 142);
            this.pnliniciogrupo.Name = "pnliniciogrupo";
            this.pnliniciogrupo.Size = new System.Drawing.Size(368, 458);
            this.pnliniciogrupo.TabIndex = 23;
            this.pnliniciogrupo.UseTransparentBackground = true;
            // 
            // pnlbottomgrupo
            // 
            this.pnlbottomgrupo.BorderRadius = 25;
            this.pnlbottomgrupo.Controls.Add(this.picsoporte);
            this.pnlbottomgrupo.Controls.Add(this.lblsoporte);
            this.pnlbottomgrupo.CustomizableEdges.TopLeft = false;
            this.pnlbottomgrupo.CustomizableEdges.TopRight = false;
            this.pnlbottomgrupo.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(49)))), ((int)(((byte)(72)))));
            this.pnlbottomgrupo.Location = new System.Drawing.Point(-1, 412);
            this.pnlbottomgrupo.Name = "pnlbottomgrupo";
            this.pnlbottomgrupo.Size = new System.Drawing.Size(369, 46);
            this.pnlbottomgrupo.TabIndex = 1;
            // 
            // picsoporte
            // 
            this.picsoporte.Image = global::PGII_CONTROL_DE_TRANSPORTE.Properties.Resources.SOPORTEIMAGEN;
            this.picsoporte.Location = new System.Drawing.Point(9, 8);
            this.picsoporte.Name = "picsoporte";
            this.picsoporte.Size = new System.Drawing.Size(30, 30);
            this.picsoporte.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picsoporte.TabIndex = 12;
            this.picsoporte.TabStop = false;
            this.picsoporte.Click += new System.EventHandler(this.picsoporte_Click_1);
            this.picsoporte.MouseEnter += new System.EventHandler(this.picsoporte_MouseEnter);
            this.picsoporte.MouseLeave += new System.EventHandler(this.picsoporte_MouseLeave);
            // 
            // lblsoporte
            // 
            this.lblsoporte.AutoSize = true;
            this.lblsoporte.Font = new System.Drawing.Font("Yu Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblsoporte.ForeColor = System.Drawing.Color.Transparent;
            this.lblsoporte.Location = new System.Drawing.Point(45, 15);
            this.lblsoporte.Name = "lblsoporte";
            this.lblsoporte.Size = new System.Drawing.Size(70, 17);
            this.lblsoporte.TabIndex = 11;
            this.lblsoporte.Text = "SOPORTE";
            this.lblsoporte.Click += new System.EventHandler(this.lblsoporte_Click);
            this.lblsoporte.MouseEnter += new System.EventHandler(this.lblsoporte_MouseEnter_1);
            this.lblsoporte.MouseLeave += new System.EventHandler(this.lblsoporte_MouseLeave_1);
            // 
            // picpin
            // 
            this.picpin.Image = global::PGII_CONTROL_DE_TRANSPORTE.Properties.Resources.llave;
            this.picpin.Location = new System.Drawing.Point(181, 363);
            this.picpin.Name = "picpin";
            this.picpin.Size = new System.Drawing.Size(24, 24);
            this.picpin.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picpin.TabIndex = 34;
            this.picpin.TabStop = false;
            // 
            // pnltopgrupo
            // 
            this.pnltopgrupo.BorderRadius = 25;
            this.pnltopgrupo.Controls.Add(this.label3);
            this.pnltopgrupo.CustomizableEdges.BottomLeft = false;
            this.pnltopgrupo.CustomizableEdges.BottomRight = false;
            this.pnltopgrupo.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(49)))), ((int)(((byte)(72)))));
            this.pnltopgrupo.Location = new System.Drawing.Point(-1, 0);
            this.pnltopgrupo.Name = "pnltopgrupo";
            this.pnltopgrupo.Size = new System.Drawing.Size(369, 47);
            this.pnltopgrupo.TabIndex = 0;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Yu Gothic", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Transparent;
            this.label3.Location = new System.Drawing.Point(9, 12);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(349, 25);
            this.label3.TabIndex = 9;
            this.label3.Text = "GREGORIO ALBARRACION LANCHIPA";
            // 
            // piccargo
            // 
            this.piccargo.Image = global::PGII_CONTROL_DE_TRANSPORTE.Properties.Resources.Cargo;
            this.piccargo.Location = new System.Drawing.Point(181, 323);
            this.piccargo.Name = "piccargo";
            this.piccargo.Size = new System.Drawing.Size(24, 24);
            this.piccargo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.piccargo.TabIndex = 33;
            this.piccargo.TabStop = false;
            // 
            // picvigencia
            // 
            this.picvigencia.Image = global::PGII_CONTROL_DE_TRANSPORTE.Properties.Resources.calendario;
            this.picvigencia.Location = new System.Drawing.Point(181, 283);
            this.picvigencia.Name = "picvigencia";
            this.picvigencia.Size = new System.Drawing.Size(24, 24);
            this.picvigencia.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picvigencia.TabIndex = 40;
            this.picvigencia.TabStop = false;
            // 
            // piclogo
            // 
            this.piclogo.Image = ((System.Drawing.Image)(resources.GetObject("piclogo.Image")));
            this.piclogo.Location = new System.Drawing.Point(7, 63);
            this.piclogo.Margin = new System.Windows.Forms.Padding(2);
            this.piclogo.Name = "piclogo";
            this.piclogo.Size = new System.Drawing.Size(144, 144);
            this.piclogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.piclogo.TabIndex = 15;
            this.piclogo.TabStop = false;
            // 
            // pictureBox8
            // 
            this.pictureBox8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox8.Image = global::PGII_CONTROL_DE_TRANSPORTE.Properties.Resources.FONDOCATEDRALAZUL;
            this.pictureBox8.Location = new System.Drawing.Point(0, 0);
            this.pictureBox8.Name = "pictureBox8";
            this.pictureBox8.Size = new System.Drawing.Size(784, 761);
            this.pictureBox8.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox8.TabIndex = 21;
            this.pictureBox8.TabStop = false;
            // 
            // FrmCrearCuenta
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 761);
            this.Controls.Add(this.pnliniciogrupo);
            this.Controls.Add(this.pictureBox8);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FrmCrearCuenta";
            this.Load += new System.EventHandler(this.FrmCrearCuenta_Load);
            this.Shown += new System.EventHandler(this.FrmCrearCuenta_Shown);
            this.Resize += new System.EventHandler(this.FrmCrearCuenta_Resize);
            this.gpdatos.ResumeLayout(false);
            this.gpdatos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.piccontrasenia)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.piccorreo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picdni)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picusuario)).EndInit();
            this.pnliniciogrupo.ResumeLayout(false);
            this.pnliniciogrupo.PerformLayout();
            this.pnlbottomgrupo.ResumeLayout(false);
            this.pnlbottomgrupo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picsoporte)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picpin)).EndInit();
            this.pnltopgrupo.ResumeLayout(false);
            this.pnltopgrupo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.piccargo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picvigencia)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.piclogo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox8)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.PictureBox pictureBox8;
        private System.Windows.Forms.Button btncrear;
        private System.Windows.Forms.Button btncancelar;
        private System.Windows.Forms.PictureBox piclogo;
        private System.Windows.Forms.TextBox txtusuario;
        private System.Windows.Forms.TextBox txtpassword;
        private System.Windows.Forms.TextBox txtcorreo;
        private System.Windows.Forms.TextBox txtclave;
        private System.Windows.Forms.PictureBox picusuario;
        private System.Windows.Forms.PictureBox picpin;
        private System.Windows.Forms.PictureBox piccorreo;
        private System.Windows.Forms.PictureBox piccontrasenia;
        private System.Windows.Forms.TextBox txtID;
        private System.Windows.Forms.PictureBox picvigencia;
        private System.Windows.Forms.PictureBox picdni;
        private System.Windows.Forms.GroupBox gpdatos;
        private System.Windows.Forms.Label lblnomcorreo;
        private System.Windows.Forms.Label lblnomcontra;
        private System.Windows.Forms.Label lblnomuser;
        private System.Windows.Forms.Label lblnomisp;
        private System.Windows.Forms.Label lblclave;
        private System.Windows.Forms.Label lblvigencia;
        private System.Windows.Forms.MaskedTextBox txtvigencia;
        private System.Windows.Forms.TextBox txtdni;
        private System.Windows.Forms.Label lblcargo;
        private System.Windows.Forms.ComboBox txtcargo;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox piccargo;
        private Guna.UI2.WinForms.Guna2Panel pnliniciogrupo;
        private Guna.UI2.WinForms.Guna2Panel pnlbottomgrupo;
        private System.Windows.Forms.PictureBox picsoporte;
        private System.Windows.Forms.Label lblsoporte;
        private Guna.UI2.WinForms.Guna2Panel pnltopgrupo;
        private System.Windows.Forms.Label label3;
    }
}