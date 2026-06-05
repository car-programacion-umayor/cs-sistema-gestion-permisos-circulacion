namespace SistemaPermisosCirculacion.Vistas
{
    partial class UC_Contribuyentes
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
            this.gbRegistroContribuyente = new System.Windows.Forms.GroupBox();
            this.btnBuscarRut = new System.Windows.Forms.Button();
            this.btnEliminarContribuyente = new System.Windows.Forms.Button();
            this.lblRut = new System.Windows.Forms.Label();
            this.txtRut = new System.Windows.Forms.TextBox();
            this.lblNombre = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.lblApellido = new System.Windows.Forms.Label();
            this.txtApellido = new System.Windows.Forms.TextBox();
            this.lblNacionalidad = new System.Windows.Forms.Label();
            this.txtNacionalidad = new System.Windows.Forms.TextBox();
            this.lblDireccion = new System.Windows.Forms.Label();
            this.txtDireccion = new System.Windows.Forms.TextBox();
            this.lblComuna = new System.Windows.Forms.Label();
            this.cmbComunas = new System.Windows.Forms.ComboBox();
            this.btnGuardarContribuyente = new System.Windows.Forms.Button();
            this.lblTituloGestionContribuyente = new System.Windows.Forms.Label();
            this.lblSeleccionarContribuyente = new System.Windows.Forms.Label();
            this.cmbBuscarContribuyente = new System.Windows.Forms.ComboBox();
            this.btnLimpiarContribuyente = new System.Windows.Forms.Button();
            this.gbRegistroContribuyente.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbRegistroContribuyente
            // 
            this.gbRegistroContribuyente.Controls.Add(this.btnLimpiarContribuyente);
            this.gbRegistroContribuyente.Controls.Add(this.btnBuscarRut);
            this.gbRegistroContribuyente.Controls.Add(this.btnEliminarContribuyente);
            this.gbRegistroContribuyente.Controls.Add(this.lblRut);
            this.gbRegistroContribuyente.Controls.Add(this.txtRut);
            this.gbRegistroContribuyente.Controls.Add(this.lblNombre);
            this.gbRegistroContribuyente.Controls.Add(this.txtNombre);
            this.gbRegistroContribuyente.Controls.Add(this.lblApellido);
            this.gbRegistroContribuyente.Controls.Add(this.txtApellido);
            this.gbRegistroContribuyente.Controls.Add(this.lblNacionalidad);
            this.gbRegistroContribuyente.Controls.Add(this.txtNacionalidad);
            this.gbRegistroContribuyente.Controls.Add(this.lblDireccion);
            this.gbRegistroContribuyente.Controls.Add(this.txtDireccion);
            this.gbRegistroContribuyente.Controls.Add(this.lblComuna);
            this.gbRegistroContribuyente.Controls.Add(this.cmbComunas);
            this.gbRegistroContribuyente.Controls.Add(this.btnGuardarContribuyente);
            this.gbRegistroContribuyente.Location = new System.Drawing.Point(134, 163);
            this.gbRegistroContribuyente.Name = "gbRegistroContribuyente";
            this.gbRegistroContribuyente.Size = new System.Drawing.Size(317, 254);
            this.gbRegistroContribuyente.TabIndex = 2;
            this.gbRegistroContribuyente.TabStop = false;
            this.gbRegistroContribuyente.Text = "Registro de Contribuyente";
            // 
            // btnBuscarRut
            // 
            this.btnBuscarRut.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.btnBuscarRut.BackgroundImage = global::SistemaPermisosCirculacion.Properties.Resources.magnifier_1_icon_icons_com_56924;
            this.btnBuscarRut.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnBuscarRut.Location = new System.Drawing.Point(212, 16);
            this.btnBuscarRut.Name = "btnBuscarRut";
            this.btnBuscarRut.Size = new System.Drawing.Size(22, 25);
            this.btnBuscarRut.TabIndex = 14;
            this.btnBuscarRut.UseVisualStyleBackColor = false;
            this.btnBuscarRut.Click += new System.EventHandler(this.btnBuscarRut_Click);
            // 
            // btnEliminarContribuyente
            // 
            this.btnEliminarContribuyente.BackColor = System.Drawing.Color.White;
            this.btnEliminarContribuyente.BackgroundImage = global::SistemaPermisosCirculacion.Properties.Resources.bote_de_basura;
            this.btnEliminarContribuyente.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnEliminarContribuyente.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEliminarContribuyente.Location = new System.Drawing.Point(271, 211);
            this.btnEliminarContribuyente.Name = "btnEliminarContribuyente";
            this.btnEliminarContribuyente.Size = new System.Drawing.Size(30, 31);
            this.btnEliminarContribuyente.TabIndex = 11;
            this.btnEliminarContribuyente.UseVisualStyleBackColor = false;
            this.btnEliminarContribuyente.Click += new System.EventHandler(this.btnEliminarContribuyente_Click);
            // 
            // lblRut
            // 
            this.lblRut.AutoSize = true;
            this.lblRut.Location = new System.Drawing.Point(7, 28);
            this.lblRut.Name = "lblRut";
            this.lblRut.Size = new System.Drawing.Size(33, 13);
            this.lblRut.TabIndex = 0;
            this.lblRut.Text = "RUT:";
            // 
            // txtRut
            // 
            this.txtRut.Location = new System.Drawing.Point(85, 19);
            this.txtRut.Name = "txtRut";
            this.txtRut.Size = new System.Drawing.Size(121, 20);
            this.txtRut.TabIndex = 4;
            this.txtRut.TextChanged += new System.EventHandler(this.txtRut_TextChanged);
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.Location = new System.Drawing.Point(7, 51);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(47, 13);
            this.lblNombre.TabIndex = 1;
            this.lblNombre.Text = "Nombre:";
            // 
            // txtNombre
            // 
            this.txtNombre.Location = new System.Drawing.Point(85, 45);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(121, 20);
            this.txtNombre.TabIndex = 5;
            // 
            // lblApellido
            // 
            this.lblApellido.AutoSize = true;
            this.lblApellido.Location = new System.Drawing.Point(10, 81);
            this.lblApellido.Name = "lblApellido";
            this.lblApellido.Size = new System.Drawing.Size(47, 13);
            this.lblApellido.TabIndex = 2;
            this.lblApellido.Text = "Apellido:";
            // 
            // txtApellido
            // 
            this.txtApellido.Location = new System.Drawing.Point(85, 73);
            this.txtApellido.Name = "txtApellido";
            this.txtApellido.Size = new System.Drawing.Size(121, 20);
            this.txtApellido.TabIndex = 6;
            // 
            // lblNacionalidad
            // 
            this.lblNacionalidad.AutoSize = true;
            this.lblNacionalidad.Location = new System.Drawing.Point(7, 110);
            this.lblNacionalidad.Name = "lblNacionalidad";
            this.lblNacionalidad.Size = new System.Drawing.Size(72, 13);
            this.lblNacionalidad.TabIndex = 12;
            this.lblNacionalidad.Text = "Nacionalidad:";
            // 
            // txtNacionalidad
            // 
            this.txtNacionalidad.Location = new System.Drawing.Point(85, 103);
            this.txtNacionalidad.Name = "txtNacionalidad";
            this.txtNacionalidad.Size = new System.Drawing.Size(120, 20);
            this.txtNacionalidad.TabIndex = 13;
            // 
            // lblDireccion
            // 
            this.lblDireccion.AutoSize = true;
            this.lblDireccion.Location = new System.Drawing.Point(10, 142);
            this.lblDireccion.Name = "lblDireccion";
            this.lblDireccion.Size = new System.Drawing.Size(55, 13);
            this.lblDireccion.TabIndex = 3;
            this.lblDireccion.Text = "Dirección:";
            // 
            // txtDireccion
            // 
            this.txtDireccion.Location = new System.Drawing.Point(85, 135);
            this.txtDireccion.Name = "txtDireccion";
            this.txtDireccion.Size = new System.Drawing.Size(121, 20);
            this.txtDireccion.TabIndex = 7;
            // 
            // lblComuna
            // 
            this.lblComuna.AutoSize = true;
            this.lblComuna.Location = new System.Drawing.Point(10, 173);
            this.lblComuna.Name = "lblComuna";
            this.lblComuna.Size = new System.Drawing.Size(49, 13);
            this.lblComuna.TabIndex = 9;
            this.lblComuna.Text = "Comuna:";
            // 
            // cmbComunas
            // 
            this.cmbComunas.FormattingEnabled = true;
            this.cmbComunas.Location = new System.Drawing.Point(85, 165);
            this.cmbComunas.Name = "cmbComunas";
            this.cmbComunas.Size = new System.Drawing.Size(121, 21);
            this.cmbComunas.TabIndex = 8;
            // 
            // btnGuardarContribuyente
            // 
            this.btnGuardarContribuyente.Location = new System.Drawing.Point(51, 211);
            this.btnGuardarContribuyente.Name = "btnGuardarContribuyente";
            this.btnGuardarContribuyente.Size = new System.Drawing.Size(75, 23);
            this.btnGuardarContribuyente.TabIndex = 10;
            this.btnGuardarContribuyente.Text = "GUARDAR";
            this.btnGuardarContribuyente.UseVisualStyleBackColor = true;
            this.btnGuardarContribuyente.Click += new System.EventHandler(this.btnGuardarContribuyente_Click);
            // 
            // lblTituloGestionContribuyente
            // 
            this.lblTituloGestionContribuyente.AutoSize = true;
            this.lblTituloGestionContribuyente.Location = new System.Drawing.Point(193, 49);
            this.lblTituloGestionContribuyente.Name = "lblTituloGestionContribuyente";
            this.lblTituloGestionContribuyente.Size = new System.Drawing.Size(175, 13);
            this.lblTituloGestionContribuyente.TabIndex = 3;
            this.lblTituloGestionContribuyente.Text = "GESTION DE CONTRIBUYENTES";
            // 
            // lblSeleccionarContribuyente
            // 
            this.lblSeleccionarContribuyente.AutoSize = true;
            this.lblSeleccionarContribuyente.Location = new System.Drawing.Point(182, 82);
            this.lblSeleccionarContribuyente.Name = "lblSeleccionarContribuyente";
            this.lblSeleccionarContribuyente.Size = new System.Drawing.Size(195, 13);
            this.lblSeleccionarContribuyente.TabIndex = 4;
            this.lblSeleccionarContribuyente.Text = "Seleccione un contribuyente para editar";
            // 
            // cmbBuscarContribuyente
            // 
            this.cmbBuscarContribuyente.FormattingEnabled = true;
            this.cmbBuscarContribuyente.Location = new System.Drawing.Point(185, 114);
            this.cmbBuscarContribuyente.Name = "cmbBuscarContribuyente";
            this.cmbBuscarContribuyente.Size = new System.Drawing.Size(170, 21);
            this.cmbBuscarContribuyente.TabIndex = 5;
            this.cmbBuscarContribuyente.SelectedIndexChanged += new System.EventHandler(this.cmbBuscarContribuyente_SelectedIndexChanged);
            // 
            // btnLimpiarContribuyente
            // 
            this.btnLimpiarContribuyente.Location = new System.Drawing.Point(132, 211);
            this.btnLimpiarContribuyente.Name = "btnLimpiarContribuyente";
            this.btnLimpiarContribuyente.Size = new System.Drawing.Size(75, 23);
            this.btnLimpiarContribuyente.TabIndex = 15;
            this.btnLimpiarContribuyente.Text = "LIMPIAR";
            this.btnLimpiarContribuyente.UseVisualStyleBackColor = true;
            this.btnLimpiarContribuyente.Click += new System.EventHandler(this.btnLimpiarContribuyente_Click);
            // 
            // UC_Contribuyentes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lblTituloGestionContribuyente);
            this.Controls.Add(this.lblSeleccionarContribuyente);
            this.Controls.Add(this.cmbBuscarContribuyente);
            this.Controls.Add(this.gbRegistroContribuyente);
            this.Name = "UC_Contribuyentes";
            this.Size = new System.Drawing.Size(618, 439);
            this.gbRegistroContribuyente.ResumeLayout(false);
            this.gbRegistroContribuyente.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox gbRegistroContribuyente;
        private System.Windows.Forms.Button btnEliminarContribuyente;
        private System.Windows.Forms.Label lblRut;
        private System.Windows.Forms.TextBox txtRut;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblApellido;
        private System.Windows.Forms.TextBox txtApellido;
        private System.Windows.Forms.Label lblDireccion;
        private System.Windows.Forms.TextBox txtDireccion;
        private System.Windows.Forms.Label lblComuna;
        private System.Windows.Forms.ComboBox cmbComunas;
        private System.Windows.Forms.Button btnGuardarContribuyente;
        private System.Windows.Forms.Label lblTituloGestionContribuyente;
        private System.Windows.Forms.Label lblSeleccionarContribuyente;
        private System.Windows.Forms.ComboBox cmbBuscarContribuyente;
        private System.Windows.Forms.Label lblNacionalidad;
        private System.Windows.Forms.TextBox txtNacionalidad;
        private System.Windows.Forms.Button btnBuscarRut;
        private System.Windows.Forms.Button btnLimpiarContribuyente;
    }
}
