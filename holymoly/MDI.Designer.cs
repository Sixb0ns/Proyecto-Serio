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
			this.menuStrip1 = new System.Windows.Forms.MenuStrip();
			this.archivoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.miCuentaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.cerrarSecionToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.crearOtraCuentaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.acercaDeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.añadirCancionToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.listaDeCancionesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.menuStrip1.SuspendLayout();
			this.SuspendLayout();
			// 
			// menuStrip1
			// 
			this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
									this.archivoToolStripMenuItem,
									this.miCuentaToolStripMenuItem,
									this.acercaDeToolStripMenuItem});
			this.menuStrip1.Location = new System.Drawing.Point(0, 0);
			this.menuStrip1.Name = "menuStrip1";
			this.menuStrip1.Padding = new System.Windows.Forms.Padding(4, 1, 0, 1);
			this.menuStrip1.Size = new System.Drawing.Size(540, 24);
			this.menuStrip1.TabIndex = 0;
			this.menuStrip1.Text = "menuStrip1";
			// 
			// archivoToolStripMenuItem
			// 
			this.archivoToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
									this.añadirCancionToolStripMenuItem,
									this.listaDeCancionesToolStripMenuItem});
			this.archivoToolStripMenuItem.Name = "archivoToolStripMenuItem";
			this.archivoToolStripMenuItem.Size = new System.Drawing.Size(60, 22);
			this.archivoToolStripMenuItem.Text = "&Archivo";
			// 
			// miCuentaToolStripMenuItem
			// 
			this.miCuentaToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
									this.cerrarSecionToolStripMenuItem,
									this.crearOtraCuentaToolStripMenuItem});
			this.miCuentaToolStripMenuItem.Name = "miCuentaToolStripMenuItem";
			this.miCuentaToolStripMenuItem.Size = new System.Drawing.Size(74, 22);
			this.miCuentaToolStripMenuItem.Text = "&Mi Cuenta";
			this.miCuentaToolStripMenuItem.Click += new System.EventHandler(this.MiCuentaToolStripMenuItemClick);
			// 
			// cerrarSecionToolStripMenuItem
			// 
			this.cerrarSecionToolStripMenuItem.Name = "cerrarSecionToolStripMenuItem";
			this.cerrarSecionToolStripMenuItem.Size = new System.Drawing.Size(165, 22);
			this.cerrarSecionToolStripMenuItem.Text = "C&errar secion";
			// 
			// crearOtraCuentaToolStripMenuItem
			// 
			this.crearOtraCuentaToolStripMenuItem.Name = "crearOtraCuentaToolStripMenuItem";
			this.crearOtraCuentaToolStripMenuItem.Size = new System.Drawing.Size(165, 22);
			this.crearOtraCuentaToolStripMenuItem.Text = "C&rear otra cuenta";
			// 
			// acercaDeToolStripMenuItem
			// 
			this.acercaDeToolStripMenuItem.Name = "acercaDeToolStripMenuItem";
			this.acercaDeToolStripMenuItem.Size = new System.Drawing.Size(80, 22);
			this.acercaDeToolStripMenuItem.Text = "A&cerca de...";
			this.acercaDeToolStripMenuItem.Click += new System.EventHandler(this.AcercaDeToolStripMenuItemClick);
			// 
			// añadirCancionToolStripMenuItem
			// 
			this.añadirCancionToolStripMenuItem.Name = "añadirCancionToolStripMenuItem";
			this.añadirCancionToolStripMenuItem.Size = new System.Drawing.Size(173, 22);
			this.añadirCancionToolStripMenuItem.Text = "A&ñadir Cancion";
			// 
			// listaDeCancionesToolStripMenuItem
			// 
			this.listaDeCancionesToolStripMenuItem.Name = "listaDeCancionesToolStripMenuItem";
			this.listaDeCancionesToolStripMenuItem.Size = new System.Drawing.Size(173, 22);
			this.listaDeCancionesToolStripMenuItem.Text = "&Lista De Canciones";
			// 
			// MDI
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(540, 331);
			this.Controls.Add(this.menuStrip1);
			this.MainMenuStrip = this.menuStrip1;
			this.Margin = new System.Windows.Forms.Padding(2);
			this.Name = "MDI";
			this.Text = "MDI";
			this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			this.menuStrip1.ResumeLayout(false);
			this.menuStrip1.PerformLayout();
			this.ResumeLayout(false);
			this.PerformLayout();
		}
		private System.Windows.Forms.ToolStripMenuItem listaDeCancionesToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem añadirCancionToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem crearOtraCuentaToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem cerrarSecionToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem miCuentaToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem acercaDeToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem archivoToolStripMenuItem;
		private System.Windows.Forms.MenuStrip menuStrip1;
	}
}
