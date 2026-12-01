/*
 * Created by SharpDevelop.
 * User: CC2_PC26
 * Date: 01/12/2026
 * Time: 08:33 a. m.
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Drawing;
using System.Windows.Forms;

namespace ou_ye
{
	/// <summary>
	/// Description of Form2.
	/// </summary>
	public partial class Form2 : Form
	{
		public Form2()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		void Label2Click(object sender, EventArgs e)
		{
			
		}
		
		void Button1Click(object sender, EventArgs e)
		{
			int stock, clave; string nombre; double precio;
			if (!int.TryParse(textBox1.Text, out clave))
			    MessageBox.Show("clave no valida"+MessageBoxIcon.Error);
			if (!int.TryParse(textBox2.Text, out stock))
			    MessageBox.Show("stock no valido"+MessageBoxIcon.Error);
			if (!double.TryParse(textBox3.Text, out precio))
			    MessageBox.Show("precio no valido"+MessageBoxIcon.Error);
			if (string.IsNullOrWhiteSpace(textBox4.Text))
				MessageBox.Show("nombre no valido"+MessageBoxIcon.Error);
		}
	}
}
