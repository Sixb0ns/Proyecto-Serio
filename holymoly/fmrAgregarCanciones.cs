using System;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Windows.Forms;

namespace holymoly
{
	/// <summary>
	/// Description of fmrAgregarCanciones.
	/// </summary>
	public partial class fmrAgregarCanciones : Form
	{
		private string cadenaConexion =@"Provider=Microsoft.jet.OLEDB.4.0;Data Source=Rolas.mdb;";
		public bool editar = false;
		public int idCancion;
		public fmrAgregarCanciones()
		{
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		void PictureBox1Click(object sender, EventArgs e)
		{
			
		}
		
		void BtnAgregarClick(object sender, EventArgs e)
		{
			if(nombre()==false) return;
			if(Artista()==false) return;
			if(Duracion()==false) return;
			if(existe()==false) return;
			
			dtpFecha.Format = DateTimePickerFormat.Custom;
			dtpFecha.CustomFormat = "dd/MM/yy";
			
			using(OleDbConnection conn = new OleDbConnection(cadenaConexion)){
				try{
					conn.Open();

            		string query;

            		if(editar == false)
            		{
                		query = "INSERT INTO Rolas (Cancion,Artista,Publicacion,Duracion) VALUES (?,?,?,?)";
            		}
           			else
            		{
                		query = "UPDATE Rolas SET Cancion=?, Artista=?, Publicacion=?, Duracion=? WHERE ID=?";
            		}
           			
					using(OleDbCommand cmb = new OleDbCommand(query,conn)){
						cmb.Parameters.AddWithValue("@Cancion", txtNombre.Text.Trim());
						cmb.Parameters.AddWithValue("@Artista",txtArtista.Text.Trim());
						cmb.Parameters.Add("@Fecha", OleDbType.Date).Value = dtpFecha.Value.Date;
						cmb.Parameters.AddWithValue("@Duracion",txtDuracion.Text.Trim());
						
						if(editar == true)
                		{
                    		cmb.Parameters.AddWithValue("@ID",idCancion);
                		}

                		cmb.ExecuteNonQuery();

                		if(editar == false)
                		{
                    		MessageBox.Show("¡Canción añadida correctamente!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                		}
                		else
                		{
                    		MessageBox.Show("¡Canción modificada correctamente!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    		editar = false;
                    		this.Close();
                		}
						
						txtArtista.Clear();
						txtDuracion.Clear();
						txtNombre.Clear();
						txtNombre.Focus();
					}
				}
					catch (Exception ex) {
					    MessageBox.Show("Error de conexión: "+ex.Message,"Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
					}
				}
		}
		
		private bool nombre()
		{
			if(string.IsNullOrWhiteSpace(txtNombre.Text)){
				erpError.SetError(txtNombre,"Debes ingresar el nombre de la cancion");
				txtNombre.Clear();
				txtNombre.Focus();
				return false;
			}
			else{
				erpError.SetError(txtNombre,"");
				return true;
			}
		}
		private bool Duracion(){
			TimeSpan Duracion;
			if (!TimeSpan.TryParseExact(txtDuracion.Text, @"mm\:ss", System.Globalization.CultureInfo.InvariantCulture, out Duracion)){
				erpError.SetError(txtDuracion,"Debes ingresar una duracion con el formato (mm:ss)");
				txtDuracion.Clear();
				txtDuracion.Focus();
				return false;
			}
			else{
				erpError.SetError(txtDuracion,"");
				return true;
			}
		}
		private bool Artista(){
			if(string.IsNullOrWhiteSpace(txtArtista.Text)){
				erpError.SetError(txtArtista,"Debes ingresar al artista de la cancion");
				txtArtista.Clear();
				txtArtista.Focus();
				return false;
			}
			else{
				erpError.SetError(txtArtista,"");
				return true;
			}
		}
		private bool existe(){
			using (OleDbConnection conn = new OleDbConnection(cadenaConexion)){
				try{
					conn.Open();
					string query;
					if(editar == false)
					{
					    query = "SELECT COUNT(*) FROM Rolas WHERE Cancion = ?";
					}
					else
					{
					    query = "SELECT COUNT(*) FROM Rolas WHERE Cancion = ? AND ID <> ?";
					}
					using(OleDbCommand cmb = new OleDbCommand(query,conn)){
						cmb.Parameters.AddWithValue("@Cancion",txtNombre.Text.Trim());
						if(editar == true)
						{
						    cmb.Parameters.AddWithValue("@ID",idCancion);
						}
						int coincidencias = Convert.ToInt32(cmb.ExecuteScalar());
						if (coincidencias > 0){
							erpError.SetError(txtNombre,"Nombre de cancion existente");
							txtNombre.Clear();
							txtNombre.Focus();
							return false;
						}
						else{
							erpError.SetError(txtNombre,"");
							return true;
						}
					}
				}
				catch (Exception ex){
					MessageBox.Show("Error de conexión: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
					return false;
				}
			}
		}
	}
}