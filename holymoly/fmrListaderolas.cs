using System;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Windows.Forms;

namespace holymoly
{
	/// <summary>
	/// Description of fmrListaderolas.
	/// </summary>
	public partial class fmrListaderolas : Form
	{
		private string cadenaConexion =@"Provider=Microsoft.jet.OLEDB.4.0;Data Source=Rolas.mdb;";
		public fmrListaderolas()
		{
			InitializeComponent();
			cargar();
		}
		
		void TextBox1TextChanged(object sender, EventArgs e)
		{
			
		}
		
		void FmrListaderolasLoad(object sender, EventArgs e)
		{
			
		}
		
		private void cargar(){
			using (OleDbConnection conn = new OleDbConnection(cadenaConexion))
			{
				try{
					conn.Open();
					string query="SELECT Id, Cancion, Artista, Publicacion, Duracion FROM Rolas";
					OleDbDataAdapter da = new OleDbDataAdapter(query, conn);
					DataTable dt = new DataTable();
					da.Fill(dt);
					dataGridView1.DataSource = dt;
				}
				catch (Exception ex){
					MessageBox.Show("ERROR DE CONECION CON LA BASE DE DATOS:\n" + ex.Message, "ERROR CRITICO", MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
			}
		}
	}
}
