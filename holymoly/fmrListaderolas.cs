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
		private string cadenaConexion = @"Provider=Microsoft.jet.OLEDB.4.0;Data Source=Rolas.mdb;";
		
		private DataTable dt = new DataTable();
		public fmrListaderolas()
		{
			InitializeComponent();
			cargar();
		}
		
		void FmrListaderolasLoad(object sender, EventArgs e)
		{
			cargar();
		}
		
		private void cargar(){
			using (OleDbConnection conn = new OleDbConnection(cadenaConexion))
			{
				try{
					conn.Open();
					string query = "SELECT Id, Cancion, Artista, Publicacion, Duracion FROM Rolas";
					OleDbDataAdapter da = new OleDbDataAdapter(query, conn);
					dt.Clear();
					da.Fill(dt);
					dgvCanciones.DataSource = dt;
					dgvCanciones.ReadOnly=true;
				}
				catch (Exception ex){
					MessageBox.Show("ERROR DE CONECION CON LA BASE DE DATOS:\n" + ex.Message, "ERROR CRITICO", MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
			}
		}
		
		void txtcancionesTextChanged(object sender, EventArgs e)
		{
			string filtro = txtcancion.Text.Replace("'", "''");
			dt.DefaultView.RowFilter = string.Format("Cancion LIKE '%{0}%'", filtro);
		}
		
		void BtnEliminarClick(object sender, EventArgs e)
		{
			using (OleDbConnection conn = new OleDbConnection(cadenaConexion)){
	            try
	            {
	                conn.Open();
	                string query = "DELETE FROM Rolas WHERE Cancion = ?";
	                using (OleDbCommand cmd = new OleDbCommand(query, conn)){
	                    cmd.Parameters.AddWithValue("@Cancion", txtcancion.Text);
	                    cmd.ExecuteNonQuery();
	                }
	                MessageBox.Show("Canción eliminada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
	                	cargar();
	            	}
	            catch (Exception ex)
	            {
	                MessageBox.Show("Error al eliminar el registro:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
	            }
        }
		}
		
		void DgvCancionesCellClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex >= 0){
				txtcancion.Text = dgvCanciones.Rows[e.RowIndex].Cells[1].Value.ToString();
		    }
		}
		
		void Button1Click(object sender, EventArgs e)
		{
		    if (dgvCanciones.CurrentRow == null)
		    {
		        MessageBox.Show("Selecciona una canción.");
		        return;
		    }
		
		    fmrAgregarCanciones f = new fmrAgregarCanciones();
		    f.editar = true;
		    f.idCancion = Convert.ToInt32(dgvCanciones.CurrentRow.Cells["Id"].Value);
		    f.txtNombre.Text = dgvCanciones.CurrentRow.Cells["Cancion"].Value.ToString();
		    f.txtArtista.Text = dgvCanciones.CurrentRow.Cells["Artista"].Value.ToString();
		    f.txtDuracion.Text = dgvCanciones.CurrentRow.Cells["Duracion"].Value.ToString();
		    f.dtpFecha.Value = Convert.ToDateTime(dgvCanciones.CurrentRow.Cells["Publicacion"].Value);
		    f.ShowDialog();
			cargar();
		}
	}
}
