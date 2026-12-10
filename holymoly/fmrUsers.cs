/*
 * Creado por SharpDevelop.
 * Usuario: CC1_PC04
 * Fecha: 10/12/2026
 * Hora: 12:02 p. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Windows.Forms;

namespace holymoly
{
	/// <summary>
	/// Description of fmrUsers.
	/// </summary>
	public partial class fmrUsers : Form
	{
		private string cadenaConexion=@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=datosuser.mdb;";
		public fmrUsers()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			cargarDatos();
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
			
		}
		private void cargarDatos(){
			using(OleDbConnection conn= new OleDbConnection(cadenaConexion)){
				try{
					conn.Open();
					string query= "SELECT Id, usuario, contraseña FROM Usuarios";
					OleDbDataAdapter da= new OleDbDataAdapter(query,conn);
					DataTable dt= new DataTable();
					da.Fill(dt);
					dgvUsuarios.DataSource= dt;
				}
				catch(Exception ex){
						MessageBox.Show("Error de conexion con la base de datos: \n"+ex.Message + "!","Error Critico", MessageBoxButtons.OK,MessageBoxIcon.Error);
						
				}
			}
		}
		private void limpiarcampos(){
			txtID.Clear();
			txtContraseña.Clear();
			txtUser.Clear();
			txtUser.Focus();
		}
		
		void FmrUsersLoad(object sender, EventArgs e)
		{
			
		}
		
		void BtnguardarClick(object sender, EventArgs e)
		{
			if(string.IsNullOrWhiteSpace(txtUser.Text)|| string.IsNullOrWhiteSpace(txtContraseña.Text)){
				MessageBox.Show("Completa el usuario y la Contraseña!","Datos Vacios",MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
				return;
			}
			using(OleDbConnection conn= new OleDbConnection(cadenaConexion)){
				try{
					conn.Open();
					string query = "INSERT INTO USUARIOS (usuario,contraseña) VALUES (?,?)";
					using(OleDbCommand cmd = new OleDbCommand(query,conn)){
						cmd.Parameters.AddWithValue("@usuario",txtUser.Text.Trim());
						cmd.Parameters.AddWithValue("@contraseña",txtContraseña.Text.Trim());
						cmd.ExecuteNonQuery();
						MessageBox.Show("Usuario Registrado correctamente!","Acceso correcto",MessageBoxButtons.OK,MessageBoxIcon.Information);
						limpiarcampos();
						cargarDatos();
					}
				}
				catch(Exception ex){
					MessageBox.Show("Error al guardar en la base de datos!\n"+ ex.Message, "Error critico!",MessageBoxButtons.OK,MessageBoxIcon.Error);
				}
			}
		}
		
		void BtneditarClick(object sender, EventArgs e)
		{
			if(string.IsNullOrWhiteSpace(txtID.Text)){
				MessageBox.Show("Selecciona un usuario de la tabla primero","Datos Faltantes",MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
				return;
			}
			if(string.IsNullOrWhiteSpace(txtContraseña.Text)|| string.IsNullOrWhiteSpace(txtUser.Text)||string.IsNullOrWhiteSpace(txtID.Text)){
					MessageBox.Show("Error - Datos faltantes!", "Error critico!",MessageBoxButtons.OK,MessageBoxIcon.Error);
					return;
				}
			using(OleDbConnection conn= new OleDbConnection(cadenaConexion)){
				try{
					conn.Open();
					string query = "UPDATE Usuarios SET usuario = ?, contraseña = ? WHERE Id= ?";
					using(OleDbCommand cmd = new OleDbCommand(query,conn)){
						cmd.Parameters.AddWithValue("@usuario",txtUser.Text.Trim());
						cmd.Parameters.AddWithValue("@contraseña",txtContraseña.Text.Trim());
						cmd.Parameters.AddWithValue("@Id",Convert.ToInt32(txtID.Text));
						cmd.ExecuteNonQuery();
						MessageBox.Show("Usuario Actualizado correctamente!","Resuelto!",MessageBoxButtons.OK,MessageBoxIcon.Information);
						limpiarcampos();
						cargarDatos();
					}
				}
				catch(Exception ex){
					MessageBox.Show("Error al actualizar en la base de datos!\n"+ ex.Message, "Error critico!",MessageBoxButtons.OK,MessageBoxIcon.Error);
				}
				
			}
		}
		
		void BtnlimpiarClick(object sender, EventArgs e)
		{
			limpiarcampos();
		}
		
		void BtneliminarClick(object sender, EventArgs e)
		{
			if(string.IsNullOrWhiteSpace(txtID.Text)){
				MessageBox.Show("Selecciona un usuario!", "Campos Vacios!",MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
				txtID.Focus();
				return;
			}
			DialogResult r= MessageBox.Show("Seguro que quiere eliminar al usuario?","Confirmacion",MessageBoxButtons.YesNo,MessageBoxIcon.Information);
			if(r==DialogResult.No){
				return;
			}
			using(OleDbConnection conn= new OleDbConnection(cadenaConexion)){
				try{
					conn.Open();
					string query= "DELETE FROM Usuarios WHERE Id = ?";
					using (OleDbCommand cmd = new OleDbCommand(query,conn)){
						cmd.Parameters.AddWithValue("@Id",Convert.ToInt32(txtID.Text));
						cmd.ExecuteNonQuery();
						MessageBox.Show("Eliminado excitosamente!","Eliminacion Confirmada", MessageBoxButtons.OK,MessageBoxIcon.Information);
						limpiarcampos();
						cargarDatos();
					}
				}
				catch(Exception ex){
						MessageBox.Show("Error al eliminar!\n"+ ex.Message,"Error!", MessageBoxButtons.OK,MessageBoxIcon.Error);
						return;
				}
			}
		}
		
		void BtnOffClick(object sender, EventArgs e)
		{
			Application.Exit();
		}
		
		void DgvUsuariosCellClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex >= 0) {
				DataGridViewRow fila = dgvUsuarios.Rows[e.RowIndex];
				txtID.Text = fila.Cells["Id"].Value.ToString();
				txtUser.Text = fila.Cells["usuario"].Value.ToString();
				txtContraseña.Text = fila.Cells["contraseña"].Value.ToString();
			}
		}
	}
}
