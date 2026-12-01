/*
 * Created by SharpDevelop.
 * User: CC2_PC26
 * Date: 01/12/2026
 * Time: 07:26 a. m.
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Drawing;
using System.Windows.Forms;

namespace ou_ye
{
	/// <summary>
	/// Description of Form1.
	/// </summary>
	public partial class Form1 : Form
	{
		public Form1()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		void BtnAceptarClick(object sender, EventArgs e)
		{
			int Clave;
			if(!int.TryParse(txtClave.Text, out Clave))
				MessageBox.Show("Clave no valida"+ MessageBoxIcon.Error);
			int Stock;
			if(!int.TryParse(txtStock.Text, out Stock))
				MessageBox.Show("Stock no valido"+ MessageBoxIcon.Error);
			double Precio;
			if(!double.TryParse(txtPrecio.Text, out Precio))
				MessageBox.Show("Precio no valido"+ MessageBoxIcon.Error);
			if(string.IsNullOrWhiteSpace(txtClave.Text))
				MessageBox.Show("Nombre no valido"+ MessageBoxIcon.Error);
		}
	}
}
