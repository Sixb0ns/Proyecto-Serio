/*
 * Creado por SharpDevelop.
 * Usuario: Edwin
 * Fecha: 07/12/2026
 * Hora: 07:57 p. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace holymoly
{
	/// <summary>
	/// Description of CrearCuenta.
	/// </summary>
	public partial class CrearCuenta : Form
	{
		public CrearCuenta()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		void BtnRegresarClick(object sender, EventArgs e)
		{
			this.Close();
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
		
		void BtnRegistrarClick(object sender, EventArgs e)
		{
			if(comprobarcontraseña()==false) return;
			if(comprobaruser()==false) return;
		}
	}
}
