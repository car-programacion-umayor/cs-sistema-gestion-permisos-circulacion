namespace SistemaPermisosCirculacion.Vistas
{
    partial class UC_Consultas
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
            this.tpPrincipal = new System.Windows.Forms.TabControl();
            this.tpContribuyente = new System.Windows.Forms.TabPage();
            this.lblSeleccionarContribuyente = new System.Windows.Forms.Label();
            this.cbmConsultaRut = new System.Windows.Forms.ComboBox();
            this.dgvDatosContribuyente = new System.Windows.Forms.DataGridView();
            this.tpVehiculo = new System.Windows.Forms.TabPage();
            this.lblSeleccionarVehiculo = new System.Windows.Forms.Label();
            this.cmbConsultaPatente = new System.Windows.Forms.ComboBox();
            this.dgvDatosVehiculo = new System.Windows.Forms.DataGridView();
            this.tpPrincipal.SuspendLayout();
            this.tpContribuyente.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDatosContribuyente)).BeginInit();
            this.tpVehiculo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDatosVehiculo)).BeginInit();
            this.SuspendLayout();
            // 
            // tpPrincipal
            // 
            this.tpPrincipal.Controls.Add(this.tpContribuyente);
            this.tpPrincipal.Controls.Add(this.tpVehiculo);
            this.tpPrincipal.Location = new System.Drawing.Point(35, 39);
            this.tpPrincipal.Name = "tpPrincipal";
            this.tpPrincipal.SelectedIndex = 0;
            this.tpPrincipal.Size = new System.Drawing.Size(788, 455);
            this.tpPrincipal.TabIndex = 0;
            // 
            // tpContribuyente
            // 
            this.tpContribuyente.Controls.Add(this.lblSeleccionarContribuyente);
            this.tpContribuyente.Controls.Add(this.cbmConsultaRut);
            this.tpContribuyente.Controls.Add(this.dgvDatosContribuyente);
            this.tpContribuyente.Location = new System.Drawing.Point(4, 22);
            this.tpContribuyente.Name = "tpContribuyente";
            this.tpContribuyente.Padding = new System.Windows.Forms.Padding(3);
            this.tpContribuyente.Size = new System.Drawing.Size(780, 429);
            this.tpContribuyente.TabIndex = 0;
            this.tpContribuyente.Text = "Por Contribuyente";
            this.tpContribuyente.UseVisualStyleBackColor = true;
            // 
            // lblSeleccionarContribuyente
            // 
            this.lblSeleccionarContribuyente.AutoSize = true;
            this.lblSeleccionarContribuyente.Location = new System.Drawing.Point(168, 25);
            this.lblSeleccionarContribuyente.Name = "lblSeleccionarContribuyente";
            this.lblSeleccionarContribuyente.Size = new System.Drawing.Size(143, 13);
            this.lblSeleccionarContribuyente.TabIndex = 0;
            this.lblSeleccionarContribuyente.Text = "Seleccione un Contribuyente";
            // 
            // cbmConsultaRut
            // 
            this.cbmConsultaRut.FormattingEnabled = true;
            this.cbmConsultaRut.Location = new System.Drawing.Point(151, 51);
            this.cbmConsultaRut.Name = "cbmConsultaRut";
            this.cbmConsultaRut.Size = new System.Drawing.Size(185, 21);
            this.cbmConsultaRut.TabIndex = 1;
            this.cbmConsultaRut.SelectedIndexChanged += new System.EventHandler(this.cbmConsultaRut_SelectedIndexChanged);
            // 
            // dgvDatosContribuyente
            // 
            this.dgvDatosContribuyente.BackgroundColor = System.Drawing.Color.White;
            this.dgvDatosContribuyente.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDatosContribuyente.Location = new System.Drawing.Point(15, 97);
            this.dgvDatosContribuyente.Name = "dgvDatosContribuyente";
            this.dgvDatosContribuyente.ReadOnly = true;
            this.dgvDatosContribuyente.Size = new System.Drawing.Size(740, 204);
            this.dgvDatosContribuyente.TabIndex = 2;
            // 
            // tpVehiculo
            // 
            this.tpVehiculo.Controls.Add(this.lblSeleccionarVehiculo);
            this.tpVehiculo.Controls.Add(this.cmbConsultaPatente);
            this.tpVehiculo.Controls.Add(this.dgvDatosVehiculo);
            this.tpVehiculo.Location = new System.Drawing.Point(4, 22);
            this.tpVehiculo.Name = "tpVehiculo";
            this.tpVehiculo.Padding = new System.Windows.Forms.Padding(3);
            this.tpVehiculo.Size = new System.Drawing.Size(780, 429);
            this.tpVehiculo.TabIndex = 1;
            this.tpVehiculo.Text = "Por Vehículo";
            this.tpVehiculo.UseVisualStyleBackColor = true;
            // 
            // lblSeleccionarVehiculo
            // 
            this.lblSeleccionarVehiculo.AutoSize = true;
            this.lblSeleccionarVehiculo.Location = new System.Drawing.Point(215, 47);
            this.lblSeleccionarVehiculo.Name = "lblSeleccionarVehiculo";
            this.lblSeleccionarVehiculo.Size = new System.Drawing.Size(121, 13);
            this.lblSeleccionarVehiculo.TabIndex = 0;
            this.lblSeleccionarVehiculo.Text = "Seleccione un Vehículo";
            // 
            // cmbConsultaPatente
            // 
            this.cmbConsultaPatente.FormattingEnabled = true;
            this.cmbConsultaPatente.Location = new System.Drawing.Point(174, 79);
            this.cmbConsultaPatente.Name = "cmbConsultaPatente";
            this.cmbConsultaPatente.Size = new System.Drawing.Size(198, 21);
            this.cmbConsultaPatente.TabIndex = 1;
            this.cmbConsultaPatente.SelectedIndexChanged += new System.EventHandler(this.cmbConsultaPatente_SelectedIndexChanged);
            // 
            // dgvDatosVehiculo
            // 
            this.dgvDatosVehiculo.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvDatosVehiculo.BackgroundColor = System.Drawing.Color.White;
            this.dgvDatosVehiculo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDatosVehiculo.Location = new System.Drawing.Point(21, 133);
            this.dgvDatosVehiculo.Name = "dgvDatosVehiculo";
            this.dgvDatosVehiculo.ReadOnly = true;
            this.dgvDatosVehiculo.Size = new System.Drawing.Size(711, 193);
            this.dgvDatosVehiculo.TabIndex = 2;
            // 
            // UC_Consultas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tpPrincipal);
            this.Name = "UC_Consultas";
            this.Size = new System.Drawing.Size(849, 530);
            this.tpPrincipal.ResumeLayout(false);
            this.tpContribuyente.ResumeLayout(false);
            this.tpContribuyente.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDatosContribuyente)).EndInit();
            this.tpVehiculo.ResumeLayout(false);
            this.tpVehiculo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDatosVehiculo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tpPrincipal;
        private System.Windows.Forms.TabPage tpContribuyente;
        private System.Windows.Forms.TabPage tpVehiculo;
        private System.Windows.Forms.ComboBox cbmConsultaRut;
        private System.Windows.Forms.Label lblSeleccionarContribuyente;
        private System.Windows.Forms.DataGridView dgvDatosContribuyente;
        private System.Windows.Forms.Label lblSeleccionarVehiculo;
        private System.Windows.Forms.DataGridView dgvDatosVehiculo;
        private System.Windows.Forms.ComboBox cmbConsultaPatente;
    }
}
