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

namespace holymoly
{
	/// <summary>
	/// Description of MainForm.
	/// </summary>
	public partial class MainForm : Form
	{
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
				erpError.SetError(txtPassword,"");
				return true;
			}
		}
		
		void BtnIngresarClick(object sender, EventArgs e)
		{
			if(comprobarcontraseña()==false) return;
			if(comprobaruser()==false) return;
			
			MDI mainprincipal = new MDI();
			mainprincipal.Show();
			this.Hide();
		}
		
		void BtnNuevouserClick(object sender, EventArgs e)
		{
			CrearCuenta xd= new CrearCuenta();
			xd.ShowDialog();
		}
	}
}
