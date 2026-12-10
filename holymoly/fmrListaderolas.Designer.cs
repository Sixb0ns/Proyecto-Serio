/*
 * Creado por SharpDevelop.
 * Usuario: LACD1
 * Fecha: 08/12/2026
 * Hora: 10:05 p. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
namespace holymoly
{
	partial class fmrListaderolas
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
			this.dgvCanciones = new System.Windows.Forms.DataGridView();
			this.toolStrip1 = new System.Windows.Forms.ToolStrip();
			this.label1 = new System.Windows.Forms.Label();
			this.txtNombreCancion = new System.Windows.Forms.TextBox();
			((System.ComponentModel.ISupportInitialize)(this.dgvCanciones)).BeginInit();
			this.SuspendLayout();
			// 
			// dgvCanciones
			// 
			this.dgvCanciones.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvCanciones.Location = new System.Drawing.Point(18, 80);
			this.dgvCanciones.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.dgvCanciones.Name = "dgvCanciones";
			this.dgvCanciones.Size = new System.Drawing.Size(1264, 475);
			this.dgvCanciones.TabIndex = 0;
			// 
			// toolStrip1
			// 
			this.toolStrip1.Location = new System.Drawing.Point(0, 0);
			this.toolStrip1.Name = "toolStrip1";
			this.toolStrip1.Padding = new System.Windows.Forms.Padding(0, 0, 2, 0);
			this.toolStrip1.Size = new System.Drawing.Size(1300, 25);
			this.toolStrip1.TabIndex = 1;
			this.toolStrip1.Text = "toolStrip1";
			// 
			// label1
			// 
			this.label1.Location = new System.Drawing.Point(20, 31);
			this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(161, 35);
			this.label1.TabIndex = 2;
			this.label1.Text = "Nombre de cancion";
			this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// txtNombreCancion
			// 
			this.txtNombreCancion.Location = new System.Drawing.Point(189, 35);
			this.txtNombreCancion.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.txtNombreCancion.Name = "txtNombreCancion";
			this.txtNombreCancion.Size = new System.Drawing.Size(418, 26);
			this.txtNombreCancion.TabIndex = 3;
			this.txtNombreCancion.TextChanged += new System.EventHandler(this.txtNombreCancionTextChanged);
			// 
			// fmrListaderolas
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(1300, 574);
			this.Controls.Add(this.txtNombreCancion);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.toolStrip1);
			this.Controls.Add(this.dgvCanciones);
			this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.Name = "fmrListaderolas";
			this.Text = "fmrListaderolas";
			this.Load += new System.EventHandler(this.FmrListaderolasLoad);
			((System.ComponentModel.ISupportInitialize)(this.dgvCanciones)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();
		}
		private System.Windows.Forms.TextBox txtNombreCancion;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.ToolStrip toolStrip1;
		private System.Windows.Forms.DataGridView dgvCanciones;
	}
}
