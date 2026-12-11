/*
 * Creado por SharpDevelop.
 * Usuario: CC1_PC04
 * Fecha: 01/12/2026
 * Hora: 12:02 p. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
namespace holymoly
{
	partial class fmrUsers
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fmrUsers));
			this.label1 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.txtUser = new System.Windows.Forms.TextBox();
			this.txtContraseña = new System.Windows.Forms.TextBox();
			this.txtID = new System.Windows.Forms.TextBox();
			this.dgvUsuarios = new System.Windows.Forms.DataGridView();
			this.btnguardar = new System.Windows.Forms.Button();
			this.btneditar = new System.Windows.Forms.Button();
			this.btnlimpiar = new System.Windows.Forms.Button();
			this.btneliminar = new System.Windows.Forms.Button();
			this.btnOff = new System.Windows.Forms.Button();
			((System.ComponentModel.ISupportInitialize)(this.dgvUsuarios)).BeginInit();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.BackColor = System.Drawing.Color.Transparent;
			this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
			this.label1.Location = new System.Drawing.Point(14, 22);
			this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(150, 31);
			this.label1.TabIndex = 2;
			this.label1.Text = "Usuario:";
			// 
			// label2
			// 
			this.label2.BackColor = System.Drawing.Color.Transparent;
			this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label2.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
			this.label2.Location = new System.Drawing.Point(14, 54);
			this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(150, 31);
			this.label2.TabIndex = 3;
			this.label2.Text = "ID:";
			// 
			// label3
			// 
			this.label3.BackColor = System.Drawing.Color.Transparent;
			this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label3.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
			this.label3.Location = new System.Drawing.Point(14, 86);
			this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(150, 31);
			this.label3.TabIndex = 4;
			this.label3.Text = "Contraseña:";
			// 
			// txtUser
			// 
			this.txtUser.Location = new System.Drawing.Point(172, 15);
			this.txtUser.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.txtUser.Name = "txtUser";
			this.txtUser.Size = new System.Drawing.Size(148, 26);
			this.txtUser.TabIndex = 5;
			// 
			// txtContraseña
			// 
			this.txtContraseña.Location = new System.Drawing.Point(172, 83);
			this.txtContraseña.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.txtContraseña.Name = "txtContraseña";
			this.txtContraseña.Size = new System.Drawing.Size(148, 26);
			this.txtContraseña.TabIndex = 6;
			// 
			// txtID
			// 
			this.txtID.Location = new System.Drawing.Point(172, 49);
			this.txtID.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.txtID.Name = "txtID";
			this.txtID.ReadOnly = true;
			this.txtID.Size = new System.Drawing.Size(148, 26);
			this.txtID.TabIndex = 7;
			// 
			// dgvUsuarios
			// 
			this.dgvUsuarios.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvUsuarios.Location = new System.Drawing.Point(69, 287);
			this.dgvUsuarios.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.dgvUsuarios.Name = "dgvUsuarios";
			this.dgvUsuarios.Size = new System.Drawing.Size(667, 120);
			this.dgvUsuarios.TabIndex = 8;
			this.dgvUsuarios.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvUsuariosCellClick);
			// 
			// btnguardar
			// 
			this.btnguardar.Font = new System.Drawing.Font("Palatino Linotype", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnguardar.Location = new System.Drawing.Point(511, 14);
			this.btnguardar.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.btnguardar.Name = "btnguardar";
			this.btnguardar.Size = new System.Drawing.Size(98, 37);
			this.btnguardar.TabIndex = 9;
			this.btnguardar.Text = "Guardar";
			this.btnguardar.UseVisualStyleBackColor = true;
			this.btnguardar.Click += new System.EventHandler(this.BtnguardarClick);
			// 
			// btneditar
			// 
			this.btneditar.Font = new System.Drawing.Font("Palatino Linotype", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btneditar.Location = new System.Drawing.Point(554, 54);
			this.btneditar.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.btneditar.Name = "btneditar";
			this.btneditar.Size = new System.Drawing.Size(98, 37);
			this.btneditar.TabIndex = 10;
			this.btneditar.Text = "Editar";
			this.btneditar.UseVisualStyleBackColor = true;
			this.btneditar.Click += new System.EventHandler(this.BtneditarClick);
			// 
			// btnlimpiar
			// 
			this.btnlimpiar.Font = new System.Drawing.Font("Palatino Linotype", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnlimpiar.Location = new System.Drawing.Point(617, 14);
			this.btnlimpiar.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.btnlimpiar.Name = "btnlimpiar";
			this.btnlimpiar.Size = new System.Drawing.Size(98, 37);
			this.btnlimpiar.TabIndex = 12;
			this.btnlimpiar.Text = "Limpiar";
			this.btnlimpiar.UseVisualStyleBackColor = true;
			this.btnlimpiar.Click += new System.EventHandler(this.BtnlimpiarClick);
			// 
			// btneliminar
			// 
			this.btneliminar.Font = new System.Drawing.Font("Palatino Linotype", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btneliminar.Location = new System.Drawing.Point(719, 14);
			this.btneliminar.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.btneliminar.Name = "btneliminar";
			this.btneliminar.Size = new System.Drawing.Size(98, 37);
			this.btneliminar.TabIndex = 11;
			this.btneliminar.Text = "Eliminar";
			this.btneliminar.UseVisualStyleBackColor = true;
			this.btneliminar.Click += new System.EventHandler(this.BtneliminarClick);
			// 
			// btnOff
			// 
			this.btnOff.Font = new System.Drawing.Font("Palatino Linotype", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnOff.Location = new System.Drawing.Point(660, 54);
			this.btnOff.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.btnOff.Name = "btnOff";
			this.btnOff.Size = new System.Drawing.Size(98, 37);
			this.btnOff.TabIndex = 13;
			this.btnOff.Text = "Salir";
			this.btnOff.UseVisualStyleBackColor = true;
			this.btnOff.Click += new System.EventHandler(this.BtnOffClick);
			// 
			// fmrUsers
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
			this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.ClientSize = new System.Drawing.Size(827, 421);
			this.Controls.Add(this.btnOff);
			this.Controls.Add(this.btnlimpiar);
			this.Controls.Add(this.btneliminar);
			this.Controls.Add(this.btneditar);
			this.Controls.Add(this.btnguardar);
			this.Controls.Add(this.dgvUsuarios);
			this.Controls.Add(this.txtID);
			this.Controls.Add(this.txtContraseña);
			this.Controls.Add(this.txtUser);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.label1);
			this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.Name = "fmrUsers";
			this.Text = "fmrUsers";
			this.Load += new System.EventHandler(this.FmrUsersLoad);
			((System.ComponentModel.ISupportInitialize)(this.dgvUsuarios)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();
		}
		private System.Windows.Forms.Button btnOff;
		private System.Windows.Forms.Button btneliminar;
		private System.Windows.Forms.Button btnlimpiar;
		private System.Windows.Forms.Button btneditar;
		private System.Windows.Forms.Button btnguardar;
		private System.Windows.Forms.DataGridView dgvUsuarios;
		private System.Windows.Forms.TextBox txtID;
		private System.Windows.Forms.TextBox txtContraseña;
		private System.Windows.Forms.TextBox txtUser;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Label label1;
	}
}
