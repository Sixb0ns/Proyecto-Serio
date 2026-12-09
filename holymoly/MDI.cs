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
			fmrAcercade f = new fmrAcercade();
			f.MdiParent=this;
			f.WindowState=FormWindowState.Maximized;
			f.Show();
		}
		
		void TsbCerrarSesionClick(object sender, EventArgs e)
		{
			MainForm f = new MainForm();
			f.MdiParent=this;
			f.WindowState=FormWindowState.Maximized;
			f.Show();
		}
		
		void TsbañadirClick(object sender, EventArgs e)
		{
			fmrAgregarCanciones f = new fmrAgregarCanciones();
			f.MdiParent=this;
			f.WindowState=FormWindowState.Maximized;
			f.Show();
		}
		
		void TsbBorrarClick(object sender, EventArgs e)
		{
			fmrExtras f = new fmrExtras();
			f.MdiParent=this;
			f.WindowState=FormWindowState.Maximized;
			f.Show();		
		}
		
		void TsbListadecancionesClick(object sender, EventArgs e)
		{
			fmrListaderolas f = new fmrListaderolas();
			f.MdiParent=this;
			f.WindowState=FormWindowState.Maximized;
			f.Show();			
		}
		
		void TsbSalirClick(object sender, EventArgs e)
		{
			Application.Exit();
		}
	}
}
