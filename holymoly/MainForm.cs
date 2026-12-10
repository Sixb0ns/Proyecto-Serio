/*
 * Created by SharpDevelop.
 * User: CC2_PC26
 * Date: 07/12/2026
 * Time: 07:38 a. m.
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Data.OleDb;
using System.Data;

namespace holymoly
{
	/// <summary>
	/// Description of MainForm.
	/// </summary>
	public partial class MainForm : Form
	{
		private string cadenaConexion=@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + Application.StartupPath+ @"\datosuser.mdb";
		public MainForm()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		private bool comprobarcontraseña(){
			if(string.IsNullOrWhiteSpace(txtPassword.Text)){
				erpError.SetError(txtPassword,"Campos Vacios!");
				return false;
			}
			else{
				erpError.SetError(txtPassword,"");
				return true;
			}
		}
		
		private bool comprobaruser(){
			if(string.IsNullOrWhiteSpace(txtUsername.Text)){
				erpError.SetError(txtUsername,"CamposVacios!");
				return false;
			}
			else{
				erpError.SetError(txtUsername,"");
				return true;
			}
		}
		
		void BtnIngresarClick(object sender, EventArgs e)
		{
			if(comprobaruser()==false) return;
			if(comprobarcontraseña()==false) return;
			using(OleDbConnection conn= new OleDbConnection(cadenaConexion)){
				try{
					conn.Open();
					string query= "SELECT COUNT(*) FROM Usuarios WHERE usuario =? AND [contraseña]=?";
					using(OleDbCommand cmb= new OleDbCommand(query,conn)){
						cmb.Parameters.AddWithValue("@usuario", txtUsername.Text.Trim());
						cmb.Parameters.AddWithValue("@contraseña",txtPassword.Text.Trim());
						int coincidencias= Convert.ToInt32(cmb.ExecuteScalar());
						if (coincidencias>0){
							MessageBox.Show("¡Bienvenido al sistema!\n Usuario: "+ txtUsername.Text,"Usuario con Acces", MessageBoxButtons.OK,MessageBoxIcon.Information);
								MDI mainprincipal = new MDI();
								mainprincipal.Show();
								this.Hide();
						}
						else{
							MessageBox.Show("Error - Contraseña y Usuario incorrectos","Error - ¡Parametros incorrectos", MessageBoxButtons.OK,MessageBoxIcon.Information);
							return;}	
					}
				}
					catch (Exception ex) {
					    MessageBox.Show("Error de conexión: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
					}
				}
			txtPassword.Clear();
			txtUsername.Clear();
		}
		
		void BtnNuevouserClick(object sender, EventArgs e)
		{
			CrearCuenta xd= new CrearCuenta();
			xd.ShowDialog();
		}
		

		
		void MainFormLoad(object sender, EventArgs e)
		{
			
		}
	}
}
