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
			this.tsbBorrar = new System.Windows.Forms.ToolStripButton();
			this.tsbListadecanciones = new System.Windows.Forms.ToolStripButton();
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
									this.tsbBorrar,
									this.tsbListadecanciones});
			this.toolStrip1.Location = new System.Drawing.Point(0, 0);
			this.toolStrip1.Name = "toolStrip1";
			this.toolStrip1.Size = new System.Drawing.Size(720, 25);
			this.toolStrip1.TabIndex = 1;
			this.toolStrip1.Text = "toolStrip1";
			// 
			// tsbAcercade
			// 
			this.tsbAcercade.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.tsbAcercade.Image = ((System.Drawing.Image)(resources.GetObject("tsbAcercade.Image")));
			this.tsbAcercade.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.tsbAcercade.Name = "tsbAcercade";
			this.tsbAcercade.Size = new System.Drawing.Size(23, 22);
			this.tsbAcercade.Text = "toolStripButton1";
			this.tsbAcercade.Click += new System.EventHandler(this.TsbAcercadeClick);
			// 
			// tsbSalir
			// 
			this.tsbSalir.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.tsbSalir.Image = ((System.Drawing.Image)(resources.GetObject("tsbSalir.Image")));
			this.tsbSalir.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.tsbSalir.Name = "tsbSalir";
			this.tsbSalir.Size = new System.Drawing.Size(23, 22);
			this.tsbSalir.Text = "toolStripButton1";
			this.tsbSalir.Click += new System.EventHandler(this.TsbSalirClick);
			// 
			// tsbCerrarSesion
			// 
			this.tsbCerrarSesion.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.tsbCerrarSesion.Image = ((System.Drawing.Image)(resources.GetObject("tsbCerrarSesion.Image")));
			this.tsbCerrarSesion.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.tsbCerrarSesion.Name = "tsbCerrarSesion";
			this.tsbCerrarSesion.Size = new System.Drawing.Size(23, 22);
			this.tsbCerrarSesion.Text = "toolStripButton1";
			this.tsbCerrarSesion.Click += new System.EventHandler(this.TsbCerrarSesionClick);
			// 
			// tsbañadir
			// 
			this.tsbañadir.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.tsbañadir.Image = ((System.Drawing.Image)(resources.GetObject("tsbañadir.Image")));
			this.tsbañadir.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.tsbañadir.Name = "tsbañadir";
			this.tsbañadir.Size = new System.Drawing.Size(23, 22);
			this.tsbañadir.Text = "toolStripButton1";
			this.tsbañadir.Click += new System.EventHandler(this.TsbañadirClick);
			// 
			// tsbBorrar
			// 
			this.tsbBorrar.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.tsbBorrar.Image = ((System.Drawing.Image)(resources.GetObject("tsbBorrar.Image")));
			this.tsbBorrar.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.tsbBorrar.Name = "tsbBorrar";
			this.tsbBorrar.Size = new System.Drawing.Size(23, 22);
			this.tsbBorrar.Text = "toolStripButton1";
			this.tsbBorrar.Click += new System.EventHandler(this.TsbBorrarClick);
			// 
			// tsbListadecanciones
			// 
			this.tsbListadecanciones.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.tsbListadecanciones.Image = ((System.Drawing.Image)(resources.GetObject("tsbListadecanciones.Image")));
			this.tsbListadecanciones.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.tsbListadecanciones.Name = "tsbListadecanciones";
			this.tsbListadecanciones.Size = new System.Drawing.Size(23, 22);
			this.tsbListadecanciones.Text = "toolStripButton1";
			this.tsbListadecanciones.Click += new System.EventHandler(this.TsbListadecancionesClick);
			// 
			// MDI
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(720, 407);
			this.Controls.Add(this.toolStrip1);
			this.IsMdiContainer = true;
			this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.Name = "MDI";
			this.Text = "MDI";
			this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			this.toolStrip1.ResumeLayout(false);
			this.toolStrip1.PerformLayout();
			this.ResumeLayout(false);
			this.PerformLayout();
		}
		private System.Windows.Forms.ToolStripButton tsbListadecanciones;
		private System.Windows.Forms.ToolStripButton tsbBorrar;
		private System.Windows.Forms.ToolStripButton tsbañadir;
		private System.Windows.Forms.ToolStripButton tsbCerrarSesion;
		private System.Windows.Forms.ToolStripButton tsbSalir;
		private System.Windows.Forms.ToolStripButton tsbAcercade;
		private System.Windows.Forms.ToolStrip toolStrip1;
	}
}
