namespace SistemaPermisosCirculacion.Vistas
{
    partial class FrmPrincipal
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
            this.menuGestion = new System.Windows.Forms.ToolStripMenuItem();
            this.itemContribuyentes = new System.Windows.Forms.ToolStripMenuItem();
            this.itemVehiculos = new System.Windows.Forms.ToolStripMenuItem();
            this.menuConsultas = new System.Windows.Forms.ToolStripMenuItem();
            this.itemListado = new System.Windows.Forms.ToolStripMenuItem();
            this.itemBusqueda = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSistema = new System.Windows.Forms.ToolStripMenuItem();
            this.itemCerrarSesion = new System.Windows.Forms.ToolStripMenuItem();
            this.menuPrincipal = new System.Windows.Forms.MenuStrip();
            this.pnlPrincipal = new System.Windows.Forms.Panel();
            this.menuPrincipal.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuGestion
            // 
            this.menuGestion.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.itemContribuyentes,
            this.itemVehiculos});
            this.menuGestion.Name = "menuGestion";
            this.menuGestion.Size = new System.Drawing.Size(146, 20);
            this.menuGestion.Text = "GESTIÓN DE REGISTROS";
            // 
            // itemContribuyentes
            // 
            this.itemContribuyentes.Name = "itemContribuyentes";
            this.itemContribuyentes.Size = new System.Drawing.Size(180, 22);
            this.itemContribuyentes.Text = "CONTRIBUYENTES";
            this.itemContribuyentes.Click += new System.EventHandler(this.itemContribuyentes_Click);
            // 
            // itemVehiculos
            // 
            this.itemVehiculos.Name = "itemVehiculos";
            this.itemVehiculos.Size = new System.Drawing.Size(180, 22);
            this.itemVehiculos.Text = "VEHÍCULOS";
            this.itemVehiculos.Click += new System.EventHandler(this.itemVehiculos_Click);
            // 
            // menuConsultas
            // 
            this.menuConsultas.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.itemListado,
            this.itemBusqueda});
            this.menuConsultas.Name = "menuConsultas";
            this.menuConsultas.Size = new System.Drawing.Size(84, 20);
            this.menuConsultas.Text = "CONSULTAS";
            // 
            // itemListado
            // 
            this.itemListado.Name = "itemListado";
            this.itemListado.Size = new System.Drawing.Size(198, 22);
            this.itemListado.Text = "LISTADO GENERAL";
            this.itemListado.Click += new System.EventHandler(this.itemListado_Click);
            // 
            // itemBusqueda
            // 
            this.itemBusqueda.Name = "itemBusqueda";
            this.itemBusqueda.Size = new System.Drawing.Size(198, 22);
            this.itemBusqueda.Text = "BÚSQUEDA AVANZADA";
            this.itemBusqueda.Click += new System.EventHandler(this.itemBusqueda_Click);
            // 
            // menuSistema
            // 
            this.menuSistema.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.itemCerrarSesion});
            this.menuSistema.Name = "menuSistema";
            this.menuSistema.Size = new System.Drawing.Size(66, 20);
            this.menuSistema.Text = "SISTEMA";
            // 
            // itemCerrarSesion
            // 
            this.itemCerrarSesion.Name = "itemCerrarSesion";
            this.itemCerrarSesion.Size = new System.Drawing.Size(159, 22);
            this.itemCerrarSesion.Text = "CERRAR SESIÓN";
            this.itemCerrarSesion.Click += new System.EventHandler(this.itemCerrarSesion_Click);
            // 
            // menuPrincipal
            // 
            this.menuPrincipal.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuGestion,
            this.menuConsultas,
            this.menuSistema});
            this.menuPrincipal.Location = new System.Drawing.Point(0, 0);
            this.menuPrincipal.Name = "menuPrincipal";
            this.menuPrincipal.Size = new System.Drawing.Size(800, 24);
            this.menuPrincipal.TabIndex = 0;
            this.menuPrincipal.Text = "menuStrip1";
            // 
            // pnlPrincipal
            // 
            this.pnlPrincipal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPrincipal.Location = new System.Drawing.Point(0, 24);
            this.pnlPrincipal.Name = "pnlPrincipal";
            this.pnlPrincipal.Size = new System.Drawing.Size(800, 426);
            this.pnlPrincipal.TabIndex = 1;
            // 
            // FrmPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pnlPrincipal);
            this.Controls.Add(this.menuPrincipal);
            this.MainMenuStrip = this.menuPrincipal;
            this.Name = "FrmPrincipal";
            this.Text = "SISTEMA DE GESTIÓN INTEGRAL - PERMISOS DE CIRCULACIÓN 2026";
            this.menuPrincipal.ResumeLayout(false);
            this.menuPrincipal.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStripMenuItem menuGestion;
        private System.Windows.Forms.ToolStripMenuItem itemContribuyentes;
        private System.Windows.Forms.ToolStripMenuItem itemVehiculos;
        private System.Windows.Forms.ToolStripMenuItem menuConsultas;
        private System.Windows.Forms.ToolStripMenuItem itemListado;
        private System.Windows.Forms.ToolStripMenuItem itemBusqueda;
        private System.Windows.Forms.ToolStripMenuItem menuSistema;
        private System.Windows.Forms.ToolStripMenuItem itemCerrarSesion;
        private System.Windows.Forms.MenuStrip menuPrincipal;
        private System.Windows.Forms.Panel pnlPrincipal;
    }
}

