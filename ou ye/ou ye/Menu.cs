/*
 * Created by SharpDevelop.
 * User: CC2_PC24
 * Date: 01/12/2026
 * Time: 07:37 a. m.
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Drawing;
using System.Windows.Forms;

namespace ou_ye
{
	/// <summary>
	/// Description of Menu.
	/// </summary>
	public partial class Menu : Form
	{
		public Menu()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			this.BackgroundImage = Image.FromFile("fondo.png");
    		this.BackgroundImageLayout = ImageLayout.Stretch;
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		void Button1Click(object sender, EventArgs e)
		{
			ProductosTabla a = new ProductosTabla();
			a.Show();
			this.Hide();
		}
	}
}
