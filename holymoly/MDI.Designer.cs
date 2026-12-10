/*
 * Creado por SharpDevelop.
 * Usuario: Edwin
 * Fecha: 07/12/2026
 * Hora: 08:04 p. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
namespace holymoly
{
	partial class MDI
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		
		/// <summary>
		/// Disposes resources used by the form.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing) {
				if (components != null) {
					components.Dispose();
				}
			}
			base.Dispose(disposing);
		}
		
		/// <summary>
		/// This method is required for Windows Forms designer support.
		/// Do not change the method contents inside the source code editor. The Forms designer might
		/// not be able to load this method if it was changed manually.
		/// </summary>
		private void InitializeComponent()
		{
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MDI));
			this.toolStrip1 = new System.Windows.Forms.ToolStrip();
			this.tsbAcercade = new System.Windows.Forms.ToolStripButton();
			this.tsbSalir = new System.Windows.Forms.ToolStripButton();
			this.tsbCerrarSesion = new System.Windows.Forms.ToolStripButton();
			this.tsbañadir = new System.Windows.Forms.ToolStripButton();
			this.tsbListadecanciones = new System.Windows.Forms.ToolStripButton();
			this.tsbListadeusers = new System.Windows.Forms.ToolStripButton();
			this.toolStrip1.SuspendLayout();
			this.SuspendLayout();
			// 
			// toolStrip1
			// 
			this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
									this.tsbAcercade,
									this.tsbSalir,
									this.tsbCerrarSesion,
									this.tsbañadir,
									this.tsbListadecanciones,
									this.tsbListadeusers});
			this.toolStrip1.Location = new System.Drawing.Point(0, 0);
			this.toolStrip1.Name = "toolStrip1";
			this.toolStrip1.Padding = new System.Windows.Forms.Padding(0, 0, 2, 0);
			this.toolStrip1.Size = new System.Drawing.Size(1026, 32);
			this.toolStrip1.TabIndex = 1;
			this.toolStrip1.Text = "toolStrip1";
			// 
			// tsbAcercade
			// 
			this.tsbAcercade.Image = ((System.Drawing.Image)(resources.GetObject("tsbAcercade.Image")));
			this.tsbAcercade.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.tsbAcercade.Name = "tsbAcercade";
			this.tsbAcercade.Size = new System.Drawing.Size(121, 29);
			this.tsbAcercade.Text = "Acerca de...";
			this.tsbAcercade.Click += new System.EventHandler(this.TsbAcercadeClick);
			// 
			// tsbSalir
			// 
			this.tsbSalir.Image = ((System.Drawing.Image)(resources.GetObject("tsbSalir.Image")));
			this.tsbSalir.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.tsbSalir.Name = "tsbSalir";
			this.tsbSalir.Size = new System.Drawing.Size(159, 29);
			this.tsbSalir.Text = "Salir del sistema";
			this.tsbSalir.Click += new System.EventHandler(this.TsbSalirClick);
			// 
			// tsbCerrarSesion
			// 
			this.tsbCerrarSesion.Image = ((System.Drawing.Image)(resources.GetObject("tsbCerrarSesion.Image")));
			this.tsbCerrarSesion.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.tsbCerrarSesion.Name = "tsbCerrarSesion";
			this.tsbCerrarSesion.Size = new System.Drawing.Size(136, 29);
			this.tsbCerrarSesion.Text = "Cerrar Sesion";
			this.tsbCerrarSesion.Click += new System.EventHandler(this.TsbCerrarSesionClick);
			// 
			// tsbañadir
			// 
			this.tsbañadir.Image = ((System.Drawing.Image)(resources.GetObject("tsbañadir.Image")));
			this.tsbañadir.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.tsbañadir.Name = "tsbañadir";
			this.tsbañadir.Size = new System.Drawing.Size(204, 29);
			this.tsbañadir.Text = "Añadir Cancion nueva";
			this.tsbañadir.Click += new System.EventHandler(this.TsbañadirClick);
			// 
			// tsbListadecanciones
			// 
			this.tsbListadecanciones.Image = ((System.Drawing.Image)(resources.GetObject("tsbListadecanciones.Image")));
			this.tsbListadecanciones.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.tsbListadecanciones.Name = "tsbListadecanciones";
			this.tsbListadecanciones.Size = new System.Drawing.Size(174, 29);
			this.tsbListadecanciones.Text = "Lista de canciones";
			this.tsbListadecanciones.Click += new System.EventHandler(this.TsbListadecancionesClick);
			// 
			// tsbListadeusers
			// 
			this.tsbListadeusers.Image = ((System.Drawing.Image)(resources.GetObject("tsbListadeusers.Image")));
			this.tsbListadeusers.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.tsbListadeusers.Name = "tsbListadeusers";
			this.tsbListadeusers.Size = new System.Drawing.Size(165, 29);
			this.tsbListadeusers.Text = "Lista de Usuarios";
			this.tsbListadeusers.Click += new System.EventHandler(this.TsbListadeusersClick);
			// 
			// MDI
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(1026, 509);
			this.Controls.Add(this.toolStrip1);
			this.IsMdiContainer = true;
			this.Name = "MDI";
			this.Text = "MDI";
			this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			this.toolStrip1.ResumeLayout(false);
			this.toolStrip1.PerformLayout();
			this.ResumeLayout(false);
			this.PerformLayout();
		}
		private System.Windows.Forms.ToolStripButton tsbListadeusers;
		private System.Windows.Forms.ToolStripButton tsbListadecanciones;
		private System.Windows.Forms.ToolStripButton tsbañadir;
		private System.Windows.Forms.ToolStripButton tsbCerrarSesion;
		private System.Windows.Forms.ToolStripButton tsbSalir;
		private System.Windows.Forms.ToolStripButton tsbAcercade;
		private System.Windows.Forms.ToolStrip toolStrip1;
	}
}
