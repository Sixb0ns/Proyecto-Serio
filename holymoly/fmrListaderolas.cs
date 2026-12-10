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
		private DataTable dt = new DataTable();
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
                    string query = "SELECT Id, Cancion, Artista, Fecha, Duracion FROM Rolas";
                    OleDbDataAdapter da = new OleDbDataAdapter(query, conn);
                    dt.Clear();
                    da.Fill(dt);
                    dgvCanciones.DataSource = dt;
                    dgvCanciones.ReadOnly=true;
                }
                catch (Exception ex){
                    MessageBox.Show("ERROR DE CONEXION CON LA BASE DE DATOS:\n" + ex.Message, "ERROR CRITICO", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            } 
		}
		
		void txtNombreCancionTextChanged(object sender, EventArgs e)
		{
			string filtro = txtNombreCancion.Text.Replace("'", "''");
            dt.DefaultView.RowFilter = string.Format("Cancion LIKE '%{0}%'", filtro);
		}
	}
}
