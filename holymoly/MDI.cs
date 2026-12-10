/*
 * Creado por SharpDevelop.
 * Usuario: Edwin
 * Fecha: 07/12/2026
 * Hora: 08:04 p. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.Drawing;
using System.Windows.Forms;

namespace holymoly
{
	/// <summary>
	/// Description of MDI.
	/// </summary>
	public partial class MDI : Form
	{
		public MDI()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		void TsbAcercadeClick(object sender, EventArgs e)
		{
			Form formabierto = Application.OpenForms["fmrAcercade"];
			if(formabierto!=null){
				formabierto.BringToFront();
				formabierto.Activate();
			}
			else{
				fmrAcercade f = new fmrAcercade();
				f.MdiParent=this;
				f.FormBorderStyle = FormBorderStyle.FixedSingle;
				f.MaximizeBox = false;
				f.Show();
			}
		}
		
		void TsbCerrarSesionClick(object sender, EventArgs e)
		{
			MainForm f = new MainForm();
			f.Show();
			this.Close();
		}
		
		void TsbañadirClick(object sender, EventArgs e)
		{
			Form formabierto = Application.OpenForms["fmrAgregarCanciones"];
			if(formabierto!=null){
				formabierto.BringToFront();
				formabierto.Activate();
			}
			else{
				fmrAgregarCanciones f = new fmrAgregarCanciones();
				f.MdiParent=this;
				f.FormBorderStyle = FormBorderStyle.FixedSingle;
				f.MaximizeBox = false;
				f.Show();
			}

		}
		
		void TsbListadecancionesClick(object sender, EventArgs e)
		{
			Form formabierto = Application.OpenForms["fmrListaderolas"];
			if(formabierto!=null){
				formabierto.BringToFront();
				formabierto.Activate();
			}
			else{
				fmrListaderolas f = new fmrListaderolas();
				f.MdiParent=this;
				f.FormBorderStyle = FormBorderStyle.FixedSingle;
				f.MaximizeBox = false;
				f.Show();	
			}
					
		}
		
		void TsbSalirClick(object sender, EventArgs e)
		{
			Application.Exit();
		}
		
		void TsbListadeusersClick(object sender, EventArgs e)
		{
			Form formabierto = Application.OpenForms["fmrUsers"];
			if(formabierto!=null){
				formabierto.BringToFront();
				formabierto.Activate();
			}
			else{
				fmrUsers f = new fmrUsers();
				f.MdiParent=this;
				f.FormBorderStyle = FormBorderStyle.FixedSingle;
				f.MaximizeBox = false;
				f.Show();	
			}
		}
	}
}
