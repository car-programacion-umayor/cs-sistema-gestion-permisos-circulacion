namespace SistemaPermisosCirculacion.Vistas
{
    partial class UC_Vehiculos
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

        #region Código generado por el Diseñador de componentes

        /// <summary> 
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.cmbBuscarVehiculo = new System.Windows.Forms.ComboBox();
            this.gbRegistroVehiculo = new System.Windows.Forms.GroupBox();
            this.mtxPatente = new System.Windows.Forms.MaskedTextBox();
            this.btnEliminarVehiculo = new System.Windows.Forms.Button();
            this.lblPatente = new System.Windows.Forms.Label();
            this.lblMarca = new System.Windows.Forms.Label();
            this.cmbMarca = new System.Windows.Forms.ComboBox();
            this.lblModelo = new System.Windows.Forms.Label();
            this.cmbModelo = new System.Windows.Forms.ComboBox();
            this.lblColor = new System.Windows.Forms.Label();
            this.txtColor = new System.Windows.Forms.TextBox();
            this.lblAnio = new System.Windows.Forms.Label();
            this.dtpAnio = new System.Windows.Forms.DateTimePicker();
            this.lblPropietario = new System.Windows.Forms.Label();
            this.cmbPropietarioVehiculo = new System.Windows.Forms.ComboBox();
            this.btnGuardarVehiculo = new System.Windows.Forms.Button();
            this.lblTituloGestionVehiculo = new System.Windows.Forms.Label();
            this.lblSeleccionarVehiculo = new System.Windows.Forms.Label();
            this.btnlimpiar = new System.Windows.Forms.Button();
            this.gbRegistroVehiculo.SuspendLayout();
            this.SuspendLayout();
            // 
            // cmbBuscarVehiculo
            // 
            this.cmbBuscarVehiculo.FormattingEnabled = true;
            this.cmbBuscarVehiculo.Location = new System.Drawing.Point(199, 101);
            this.cmbBuscarVehiculo.Name = "cmbBuscarVehiculo";
            this.cmbBuscarVehiculo.Size = new System.Drawing.Size(170, 21);
            this.cmbBuscarVehiculo.TabIndex = 0;
            this.cmbBuscarVehiculo.SelectedIndexChanged += new System.EventHandler(this.cmbBuscarVehiculo_SelectedIndexChanged);
            // 
            // gbRegistroVehiculo
            // 
            this.gbRegistroVehiculo.Controls.Add(this.btnlimpiar);
            this.gbRegistroVehiculo.Controls.Add(this.mtxPatente);
            this.gbRegistroVehiculo.Controls.Add(this.btnEliminarVehiculo);
            this.gbRegistroVehiculo.Controls.Add(this.lblPatente);
            this.gbRegistroVehiculo.Controls.Add(this.lblMarca);
            this.gbRegistroVehiculo.Controls.Add(this.cmbMarca);
            this.gbRegistroVehiculo.Controls.Add(this.lblModelo);
            this.gbRegistroVehiculo.Controls.Add(this.cmbModelo);
            this.gbRegistroVehiculo.Controls.Add(this.lblColor);
            this.gbRegistroVehiculo.Controls.Add(this.txtColor);
            this.gbRegistroVehiculo.Controls.Add(this.lblAnio);
            this.gbRegistroVehiculo.Controls.Add(this.dtpAnio);
            this.gbRegistroVehiculo.Controls.Add(this.lblPropietario);
            this.gbRegistroVehiculo.Controls.Add(this.cmbPropietarioVehiculo);
            this.gbRegistroVehiculo.Controls.Add(this.btnGuardarVehiculo);
            this.gbRegistroVehiculo.Location = new System.Drawing.Point(152, 152);
            this.gbRegistroVehiculo.Name = "gbRegistroVehiculo";
            this.gbRegistroVehiculo.Size = new System.Drawing.Size(313, 257);
            this.gbRegistroVehiculo.TabIndex = 1;
            this.gbRegistroVehiculo.TabStop = false;
            this.gbRegistroVehiculo.Text = "Registro de Vehículo";
            // 
            // mtxPatente
            // 
            this.mtxPatente.Location = new System.Drawing.Point(76, 20);
            this.mtxPatente.Mask = ">LLLL00";
            this.mtxPatente.Name = "mtxPatente";
            this.mtxPatente.PromptChar = ' ';
            this.mtxPatente.Size = new System.Drawing.Size(164, 20);
            this.mtxPatente.TabIndex = 15;
            // 
            // btnEliminarVehiculo
            // 
            this.btnEliminarVehiculo.BackColor = System.Drawing.Color.White;
            this.btnEliminarVehiculo.BackgroundImage = global::SistemaPermisosCirculacion.Properties.Resources.bote_de_basura;
            this.btnEliminarVehiculo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnEliminarVehiculo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEliminarVehiculo.Location = new System.Drawing.Point(270, 15);
            this.btnEliminarVehiculo.Name = "btnEliminarVehiculo";
            this.btnEliminarVehiculo.Size = new System.Drawing.Size(30, 31);
            this.btnEliminarVehiculo.TabIndex = 11;
            this.btnEliminarVehiculo.UseVisualStyleBackColor = false;
            this.btnEliminarVehiculo.Click += new System.EventHandler(this.btnEliminarVehiculo_Click);
            // 
            // lblPatente
            // 
            this.lblPatente.AutoSize = true;
            this.lblPatente.Location = new System.Drawing.Point(7, 28);
            this.lblPatente.Name = "lblPatente";
            this.lblPatente.Size = new System.Drawing.Size(47, 13);
            this.lblPatente.TabIndex = 0;
            this.lblPatente.Text = "Patente:";
            // 
            // lblMarca
            // 
            this.lblMarca.AutoSize = true;
            this.lblMarca.Location = new System.Drawing.Point(7, 51);
            this.lblMarca.Name = "lblMarca";
            this.lblMarca.Size = new System.Drawing.Size(40, 13);
            this.lblMarca.TabIndex = 1;
            this.lblMarca.Text = "Marca:";
            // 
            // cmbMarca
            // 
            this.cmbMarca.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMarca.FormattingEnabled = true;
            this.cmbMarca.Location = new System.Drawing.Point(76, 48);
            this.cmbMarca.Name = "cmbMarca";
            this.cmbMarca.Size = new System.Drawing.Size(164, 21);
            this.cmbMarca.TabIndex = 13;
            this.cmbMarca.SelectedIndexChanged += new System.EventHandler(this.cmbMarca_SelectedIndexChanged);
            // 
            // lblModelo
            // 
            this.lblModelo.AutoSize = true;
            this.lblModelo.Location = new System.Drawing.Point(10, 81);
            this.lblModelo.Name = "lblModelo";
            this.lblModelo.Size = new System.Drawing.Size(45, 13);
            this.lblModelo.TabIndex = 2;
            this.lblModelo.Text = "Modelo:";
            // 
            // cmbModelo
            // 
            this.cmbModelo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbModelo.FormattingEnabled = true;
            this.cmbModelo.Location = new System.Drawing.Point(76, 76);
            this.cmbModelo.Name = "cmbModelo";
            this.cmbModelo.Size = new System.Drawing.Size(163, 21);
            this.cmbModelo.TabIndex = 14;
            // 
            // lblColor
            // 
            this.lblColor.AutoSize = true;
            this.lblColor.Location = new System.Drawing.Point(13, 117);
            this.lblColor.Name = "lblColor";
            this.lblColor.Size = new System.Drawing.Size(34, 13);
            this.lblColor.TabIndex = 16;
            this.lblColor.Text = "Color:";
            // 
            // txtColor
            // 
            this.txtColor.Location = new System.Drawing.Point(76, 110);
            this.txtColor.Name = "txtColor";
            this.txtColor.Size = new System.Drawing.Size(163, 20);
            this.txtColor.TabIndex = 17;
            // 
            // lblAnio
            // 
            this.lblAnio.AutoSize = true;
            this.lblAnio.Location = new System.Drawing.Point(10, 152);
            this.lblAnio.Name = "lblAnio";
            this.lblAnio.Size = new System.Drawing.Size(29, 13);
            this.lblAnio.TabIndex = 3;
            this.lblAnio.Text = "Año:";
            // 
            // dtpAnio
            // 
            this.dtpAnio.CustomFormat = "yyyy";
            this.dtpAnio.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpAnio.Location = new System.Drawing.Point(76, 145);
            this.dtpAnio.Name = "dtpAnio";
            this.dtpAnio.ShowUpDown = true;
            this.dtpAnio.Size = new System.Drawing.Size(60, 20);
            this.dtpAnio.TabIndex = 12;
            // 
            // lblPropietario
            // 
            this.lblPropietario.AutoSize = true;
            this.lblPropietario.Location = new System.Drawing.Point(10, 183);
            this.lblPropietario.Name = "lblPropietario";
            this.lblPropietario.Size = new System.Drawing.Size(57, 13);
            this.lblPropietario.TabIndex = 9;
            this.lblPropietario.Text = "Propietario";
            // 
            // cmbPropietarioVehiculo
            // 
            this.cmbPropietarioVehiculo.FormattingEnabled = true;
            this.cmbPropietarioVehiculo.Location = new System.Drawing.Point(76, 175);
            this.cmbPropietarioVehiculo.Name = "cmbPropietarioVehiculo";
            this.cmbPropietarioVehiculo.Size = new System.Drawing.Size(164, 21);
            this.cmbPropietarioVehiculo.TabIndex = 8;
            // 
            // btnGuardarVehiculo
            // 
            this.btnGuardarVehiculo.Location = new System.Drawing.Point(76, 214);
            this.btnGuardarVehiculo.Name = "btnGuardarVehiculo";
            this.btnGuardarVehiculo.Size = new System.Drawing.Size(75, 23);
            this.btnGuardarVehiculo.TabIndex = 10;
            this.btnGuardarVehiculo.Text = "GUARDAR";
            this.btnGuardarVehiculo.UseVisualStyleBackColor = true;
            this.btnGuardarVehiculo.Click += new System.EventHandler(this.btnGuardarVehiculo_Click);
            // 
            // lblTituloGestionVehiculo
            // 
            this.lblTituloGestionVehiculo.AutoSize = true;
            this.lblTituloGestionVehiculo.Location = new System.Drawing.Point(214, 34);
            this.lblTituloGestionVehiculo.Name = "lblTituloGestionVehiculo";
            this.lblTituloGestionVehiculo.Size = new System.Drawing.Size(137, 13);
            this.lblTituloGestionVehiculo.TabIndex = 2;
            this.lblTituloGestionVehiculo.Text = "GESTION DE VEHÍCULOS";
            // 
            // lblSeleccionarVehiculo
            // 
            this.lblSeleccionarVehiculo.AutoSize = true;
            this.lblSeleccionarVehiculo.Location = new System.Drawing.Point(196, 69);
            this.lblSeleccionarVehiculo.Name = "lblSeleccionarVehiculo";
            this.lblSeleccionarVehiculo.Size = new System.Drawing.Size(173, 13);
            this.lblSeleccionarVehiculo.TabIndex = 3;
            this.lblSeleccionarVehiculo.Text = "Seleccione un vehículo para editar";
            // 
            // btnlimpiar
            // 
            this.btnlimpiar.Location = new System.Drawing.Point(157, 214);
            this.btnlimpiar.Name = "btnlimpiar";
            this.btnlimpiar.Size = new System.Drawing.Size(75, 23);
            this.btnlimpiar.TabIndex = 18;
            this.btnlimpiar.Text = "LIMPIAR";
            this.btnlimpiar.UseVisualStyleBackColor = true;
            this.btnlimpiar.UseWaitCursor = true;
            this.btnlimpiar.Click += new System.EventHandler(this.btnlimpiar_Click);
            // 
            // UC_Vehiculos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lblTituloGestionVehiculo);
            this.Controls.Add(this.lblSeleccionarVehiculo);
            this.Controls.Add(this.cmbBuscarVehiculo);
            this.Controls.Add(this.gbRegistroVehiculo);
            this.Name = "UC_Vehiculos";
            this.Size = new System.Drawing.Size(703, 487);
            this.gbRegistroVehiculo.ResumeLayout(false);
            this.gbRegistroVehiculo.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.ComboBox cmbBuscarVehiculo;
        private System.Windows.Forms.GroupBox gbRegistroVehiculo;
        private System.Windows.Forms.Label lblMarca;
        private System.Windows.Forms.Label lblPatente;
        private System.Windows.Forms.Label lblAnio;
        private System.Windows.Forms.Label lblModelo;
        private System.Windows.Forms.Label lblPropietario;
        private System.Windows.Forms.ComboBox cmbPropietarioVehiculo;
        private System.Windows.Forms.Button btnEliminarVehiculo;
        private System.Windows.Forms.Button btnGuardarVehiculo;
        private System.Windows.Forms.Label lblTituloGestionVehiculo;
        private System.Windows.Forms.Label lblSeleccionarVehiculo;
        private System.Windows.Forms.DateTimePicker dtpAnio;
        private System.Windows.Forms.ComboBox cmbMarca;
        private System.Windows.Forms.ComboBox cmbModelo;
        private System.Windows.Forms.MaskedTextBox mtxPatente;
        private System.Windows.Forms.Label lblColor;
        private System.Windows.Forms.TextBox txtColor;
        private System.Windows.Forms.Button btnlimpiar;
    }
}
