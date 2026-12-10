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
					string query= "INSERT INTO Rolas (Cancion,Artista,Publicacion,Duracion) VALUES (?,?,?,?)";
					using(OleDbCommand cmb = new OleDbCommand(query,conn)){
						cmb.Parameters.AddWithValue("@Cancion", txtNombre.Text.Trim());
						cmb.Parameters.AddWithValue("@Artista",txtArtista.Text.Trim());
						cmb.Parameters.Add("@Fecha", OleDbType.Date).Value = dtpFecha.Value.Date;
						cmb.Parameters.AddWithValue("@Duracion",txtDuracion.Text.Trim());
						
						cmb.ExecuteNonQuery();
						
						txtArtista.Clear();
						txtDuracion.Clear();
						txtNombre.Clear();
						txtNombre.Focus();
			
						MessageBox.Show("¡Canción añadida correctamente!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
					string query= "SELECT COUNT(*) FROM Rolas WHERE Cancion = ?";
					using(OleDbCommand cmb = new OleDbCommand(query,conn)){
						cmb.Parameters.AddWithValue("@Cancion", txtNombre.Text.Trim());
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