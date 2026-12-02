/*
 * Created by SharpDevelop.
 * User: CC2_PC26
 * Date: 30/11/2026
 * Time: 07:23 a. m.
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ou_ye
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
		void Button1Click(object sender, EventArgs e)
		{
			if(textBox1.Text == "Usuario" && textBox2.Text == "Contraseña")
			{
				Menu f = new Menu();
				f.Show();
				this.Hide();
			}
			else
			{
				MessageBox.Show("El usuario o contraseña son incorrectos","Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
				return;
			}
		}
		
		void PictureBox1Click(object sender, EventArgs e)
		{
			MessageBox.Show("Usuario y Contraseña son el Usuario y Contraseña... y no rima con crug...");
		}
	}
}
