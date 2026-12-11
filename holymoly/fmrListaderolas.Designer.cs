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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fmrListaderolas));
			this.dgvCanciones = new System.Windows.Forms.DataGridView();
			this.label1 = new System.Windows.Forms.Label();
			this.txtcancion = new System.Windows.Forms.TextBox();
			this.btnEliminar = new System.Windows.Forms.Button();
			this.button1 = new System.Windows.Forms.Button();
			((System.ComponentModel.ISupportInitialize)(this.dgvCanciones)).BeginInit();
			this.SuspendLayout();
			// 
			// dgvCanciones
			// 
			this.dgvCanciones.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvCanciones.Location = new System.Drawing.Point(18, 80);
			this.dgvCanciones.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.dgvCanciones.Name = "dgvCanciones";
			this.dgvCanciones.Size = new System.Drawing.Size(814, 288);
			this.dgvCanciones.TabIndex = 0;
			this.dgvCanciones.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvCancionesCellClick);
			// 
			// label1
			// 
			this.label1.BackColor = System.Drawing.Color.Transparent;
			this.label1.ForeColor = System.Drawing.SystemColors.ControlLightLight;
			this.label1.Location = new System.Drawing.Point(16, 14);
			this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(160, 35);
			this.label1.TabIndex = 2;
			this.label1.Text = "Nombre de cancion";
			this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// txtcancion
			// 
			this.txtcancion.Location = new System.Drawing.Point(186, 18);
			this.txtcancion.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.txtcancion.Name = "txtcancion";
			this.txtcancion.Size = new System.Drawing.Size(418, 26);
			this.txtcancion.TabIndex = 3;
			this.txtcancion.TextChanged += new System.EventHandler(this.txtcancionesTextChanged);
			// 
			// btnEliminar
			// 
			this.btnEliminar.Location = new System.Drawing.Point(612, 18);
			this.btnEliminar.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.btnEliminar.Name = "btnEliminar";
			this.btnEliminar.Size = new System.Drawing.Size(112, 35);
			this.btnEliminar.TabIndex = 4;
			this.btnEliminar.Text = "Borrar";
			this.btnEliminar.UseVisualStyleBackColor = true;
			this.btnEliminar.Click += new System.EventHandler(this.BtnEliminarClick);
			// 
			// button1
			// 
			this.button1.Location = new System.Drawing.Point(732, 18);
			this.button1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(112, 35);
			this.button1.TabIndex = 5;
			this.button1.Text = "Editar";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(this.Button1Click);
			// 
			// fmrListaderolas
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
			this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.ClientSize = new System.Drawing.Size(865, 411);
			this.Controls.Add(this.button1);
			this.Controls.Add(this.btnEliminar);
			this.Controls.Add(this.txtcancion);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.dgvCanciones);
			this.DoubleBuffered = true;
			this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.Name = "fmrListaderolas";
			this.Text = "fmrListaderolas";
			this.Load += new System.EventHandler(this.FmrListaderolasLoad);
			((System.ComponentModel.ISupportInitialize)(this.dgvCanciones)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();
		}
		private System.Windows.Forms.Button button1;
		private System.Windows.Forms.Button btnEliminar;
		private System.Windows.Forms.TextBox txtcancion;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.DataGridView dgvCanciones;
	}
}
