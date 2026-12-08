/*
 * Creado por SharpDevelop.
 * Usuario: Edwin
 * Fecha: 07/12/2026
 * Hora: 08:07 p. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.Drawing;
using System.Windows.Forms;

namespace holymoly
{
	/// <summary>
	/// Description of fmrAcercade.
	/// </summary>
	public partial class fmrAcercade : Form
	{
		public fmrAcercade()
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
		
		void FmrAcercadeLoad(object sender, EventArgs e)
		{
			
		}
	}
}
