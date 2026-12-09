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
		
		void AcercaDeToolStripMenuItemClick(object sender, EventArgs e)
		{
			
		}
		
		void MiCuentaToolStripMenuItemClick(object sender, EventArgs e)
		{
			
		}
		
		void SalirToolStripMenuItemClick(object sender, EventArgs e)
		{
			
		}
		
		void TsbAcercadeClick(object sender, EventArgs e)
		{
			fmrAcercade de= new fmrAcercade();
			de.ShowDialog();
		}
	}
}
