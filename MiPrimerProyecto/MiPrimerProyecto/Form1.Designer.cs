namespace MiPrimerProyecto
{
    partial class Form1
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

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.numPos = new System.Windows.Forms.NumericUpDown();
            this.txtCant = new System.Windows.Forms.TextBox();
            this.txtRuta = new System.Windows.Forms.TextBox();
            this.txtIdM = new System.Windows.Forms.TextBox();
            this.cboTipo = new System.Windows.Forms.ComboBox();
            this.chkPos = new System.Windows.Forms.CheckBox();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.btnAgregar = new System.Windows.Forms.Button();
            this.btnSeleccionar = new System.Windows.Forms.Button();
            this.btnResolver = new System.Windows.Forms.Button();
            this.btnModificar = new System.Windows.Forms.Button();
            this.btnInforme = new System.Windows.Forms.Button();
            this.btnAtender = new System.Windows.Forms.Button();
            this.btnCargar = new System.Windows.Forms.Button();
            this.txtIdP = new System.Windows.Forms.TextBox();
            this.lblCola = new System.Windows.Forms.Label();
            this.lblPila = new System.Windows.Forms.Label();
            this.lblLista = new System.Windows.Forms.Label();
            this.lstCola = new System.Windows.Forms.ListBox();
            this.lstPila = new System.Windows.Forms.ListBox();
            this.lstLista = new System.Windows.Forms.ListBox();
            ((System.ComponentModel.ISupportInitialize)(this.numPos)).BeginInit();
            this.SuspendLayout();
            // 
            // numPos
            // 
            this.numPos.Location = new System.Drawing.Point(186, 158);
            this.numPos.Name = "numPos";
            this.numPos.Size = new System.Drawing.Size(120, 20);
            this.numPos.TabIndex = 30;
            // 
            // txtCant
            // 
            this.txtCant.Location = new System.Drawing.Point(29, 115);
            this.txtCant.Name = "txtCant";
            this.txtCant.Size = new System.Drawing.Size(121, 20);
            this.txtCant.TabIndex = 29;
            // 
            // txtRuta
            // 
            this.txtRuta.Location = new System.Drawing.Point(29, 259);
            this.txtRuta.Name = "txtRuta";
            this.txtRuta.Size = new System.Drawing.Size(121, 20);
            this.txtRuta.TabIndex = 28;
            // 
            // txtIdM
            // 
            this.txtIdM.Location = new System.Drawing.Point(29, 76);
            this.txtIdM.Name = "txtIdM";
            this.txtIdM.Size = new System.Drawing.Size(121, 20);
            this.txtIdM.TabIndex = 27;
            // 
            // cboTipo
            // 
            this.cboTipo.FormattingEnabled = true;
            this.cboTipo.Location = new System.Drawing.Point(29, 156);
            this.cboTipo.Name = "cboTipo";
            this.cboTipo.Size = new System.Drawing.Size(121, 21);
            this.cboTipo.TabIndex = 26;
            // 
            // chkPos
            // 
            this.chkPos.AutoSize = true;
            this.chkPos.Location = new System.Drawing.Point(271, 119);
            this.chkPos.Name = "chkPos";
            this.chkPos.Size = new System.Drawing.Size(62, 17);
            this.chkPos.TabIndex = 25;
            this.chkPos.Text = "chkPos";
            this.chkPos.UseVisualStyleBackColor = true;
            // 
            // btnBuscar
            // 
            this.btnBuscar.Location = new System.Drawing.Point(186, 76);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(75, 23);
            this.btnBuscar.TabIndex = 23;
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.UseVisualStyleBackColor = true;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            // 
            // btnAgregar
            // 
            this.btnAgregar.Location = new System.Drawing.Point(186, 115);
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.Size = new System.Drawing.Size(75, 23);
            this.btnAgregar.TabIndex = 22;
            this.btnAgregar.Text = "Agregar";
            this.btnAgregar.UseVisualStyleBackColor = true;
            this.btnAgregar.Click += new System.EventHandler(this.btnAgregar_Click);
            // 
            // btnSeleccionar
            // 
            this.btnSeleccionar.Location = new System.Drawing.Point(186, 256);
            this.btnSeleccionar.Name = "btnSeleccionar";
            this.btnSeleccionar.Size = new System.Drawing.Size(75, 23);
            this.btnSeleccionar.TabIndex = 21;
            this.btnSeleccionar.Text = "Seleccionar";
            this.btnSeleccionar.UseVisualStyleBackColor = true;
            this.btnSeleccionar.Click += new System.EventHandler(this.btnSeleccionar_Click);
            // 
            // btnResolver
            // 
            this.btnResolver.Location = new System.Drawing.Point(511, 232);
            this.btnResolver.Name = "btnResolver";
            this.btnResolver.Size = new System.Drawing.Size(75, 23);
            this.btnResolver.TabIndex = 24;
            this.btnResolver.Text = "Resolver";
            this.btnResolver.UseVisualStyleBackColor = true;
            this.btnResolver.Click += new System.EventHandler(this.btnResolver_Click);
            // 
            // btnModificar
            // 
            this.btnModificar.Location = new System.Drawing.Point(29, 208);
            this.btnModificar.Name = "btnModificar";
            this.btnModificar.Size = new System.Drawing.Size(75, 23);
            this.btnModificar.TabIndex = 20;
            this.btnModificar.Text = "Modificar";
            this.btnModificar.UseVisualStyleBackColor = true;
            this.btnModificar.Click += new System.EventHandler(this.btnModificar_Click);
            // 
            // btnInforme
            // 
            this.btnInforme.Location = new System.Drawing.Point(129, 208);
            this.btnInforme.Name = "btnInforme";
            this.btnInforme.Size = new System.Drawing.Size(75, 23);
            this.btnInforme.TabIndex = 19;
            this.btnInforme.Text = "Informe";
            this.btnInforme.UseVisualStyleBackColor = true;
            this.btnInforme.Click += new System.EventHandler(this.btnInforme_Click);
            // 
            // btnAtender
            // 
            this.btnAtender.Location = new System.Drawing.Point(668, 232);
            this.btnAtender.Name = "btnAtender";
            this.btnAtender.Size = new System.Drawing.Size(75, 23);
            this.btnAtender.TabIndex = 18;
            this.btnAtender.Text = "Atender";
            this.btnAtender.UseVisualStyleBackColor = true;
            this.btnAtender.Click += new System.EventHandler(this.btnAtender_Click);
            // 
            // btnCargar
            // 
            this.btnCargar.Location = new System.Drawing.Point(186, 38);
            this.btnCargar.Name = "btnCargar";
            this.btnCargar.Size = new System.Drawing.Size(75, 23);
            this.btnCargar.TabIndex = 17;
            this.btnCargar.Text = "Cargar";
            this.btnCargar.UseVisualStyleBackColor = true;
            this.btnCargar.Click += new System.EventHandler(this.btnCargar_Click);
            // 
            // txtIdP
            // 
            this.txtIdP.Location = new System.Drawing.Point(29, 40);
            this.txtIdP.Name = "txtIdP";
            this.txtIdP.Size = new System.Drawing.Size(121, 20);
            this.txtIdP.TabIndex = 16;
            // 
            // lblCola
            // 
            this.lblCola.AutoSize = true;
            this.lblCola.Location = new System.Drawing.Point(646, 24);
            this.lblCola.Name = "lblCola";
            this.lblCola.Size = new System.Drawing.Size(49, 13);
            this.lblCola.TabIndex = 15;
            this.lblCola.Text = "Cantidad";
            // 
            // lblPila
            // 
            this.lblPila.AutoSize = true;
            this.lblPila.Location = new System.Drawing.Point(493, 24);
            this.lblPila.Name = "lblPila";
            this.lblPila.Size = new System.Drawing.Size(49, 13);
            this.lblPila.TabIndex = 14;
            this.lblPila.Text = "Cantidad";
            // 
            // lblLista
            // 
            this.lblLista.AutoSize = true;
            this.lblLista.Location = new System.Drawing.Point(336, 24);
            this.lblLista.Name = "lblLista";
            this.lblLista.Size = new System.Drawing.Size(49, 13);
            this.lblLista.TabIndex = 13;
            this.lblLista.Text = "Cantidad";
            // 
            // lstCola
            // 
            this.lstCola.FormattingEnabled = true;
            this.lstCola.Location = new System.Drawing.Point(649, 40);
            this.lstCola.Name = "lstCola";
            this.lstCola.Size = new System.Drawing.Size(120, 147);
            this.lstCola.TabIndex = 11;
            // 
            // lstPila
            // 
            this.lstPila.FormattingEnabled = true;
            this.lstPila.Location = new System.Drawing.Point(496, 40);
            this.lstPila.Name = "lstPila";
            this.lstPila.Size = new System.Drawing.Size(120, 147);
            this.lstPila.TabIndex = 12;
            // 
            // lstLista
            // 
            this.lstLista.FormattingEnabled = true;
            this.lstLista.Location = new System.Drawing.Point(339, 40);
            this.lstLista.Name = "lstLista";
            this.lstLista.Size = new System.Drawing.Size(120, 147);
            this.lstLista.TabIndex = 10;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 311);
            this.Controls.Add(this.numPos);
            this.Controls.Add(this.txtCant);
            this.Controls.Add(this.txtRuta);
            this.Controls.Add(this.txtIdM);
            this.Controls.Add(this.cboTipo);
            this.Controls.Add(this.chkPos);
            this.Controls.Add(this.btnBuscar);
            this.Controls.Add(this.btnAgregar);
            this.Controls.Add(this.btnSeleccionar);
            this.Controls.Add(this.btnResolver);
            this.Controls.Add(this.btnModificar);
            this.Controls.Add(this.btnInforme);
            this.Controls.Add(this.btnAtender);
            this.Controls.Add(this.btnCargar);
            this.Controls.Add(this.txtIdP);
            this.Controls.Add(this.lblCola);
            this.Controls.Add(this.lblPila);
            this.Controls.Add(this.lblLista);
            this.Controls.Add(this.lstCola);
            this.Controls.Add(this.lstPila);
            this.Controls.Add(this.lstLista);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.numPos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.NumericUpDown numPos;
        private System.Windows.Forms.TextBox txtCant;
        private System.Windows.Forms.TextBox txtRuta;
        private System.Windows.Forms.TextBox txtIdM;
        private System.Windows.Forms.ComboBox cboTipo;
        private System.Windows.Forms.CheckBox chkPos;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.Button btnSeleccionar;
        private System.Windows.Forms.Button btnResolver;
        private System.Windows.Forms.Button btnModificar;
        private System.Windows.Forms.Button btnInforme;
        private System.Windows.Forms.Button btnAtender;
        private System.Windows.Forms.Button btnCargar;
        private System.Windows.Forms.TextBox txtIdP;
        private System.Windows.Forms.Label lblCola;
        private System.Windows.Forms.Label lblPila;
        private System.Windows.Forms.Label lblLista;
        private System.Windows.Forms.ListBox lstCola;
        private System.Windows.Forms.ListBox lstPila;
        private System.Windows.Forms.ListBox lstLista;
    }
}

