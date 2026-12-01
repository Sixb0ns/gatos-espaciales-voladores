/*
 * Created by SharpDevelop.
 * User: CC2_PC25
 * Date: 30/11/2026
 * Time: 07:44 a. m.
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;

namespace ou_ye
{
	/// <summary>
	/// Description of ProductosTabla.
	/// </summary>
	public partial class ProductosTabla : Form
	{
		List<clista> lista = new List<clista>();
		public ProductosTabla()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		void DgvDatosCellContentClick(object sender, DataGridViewCellEventArgs e)
		{
			
		}
		
		void BtnAgregarClick(object sender, EventArgs e)
		{
			Form2 b = new Form2();
			b.lista = lista;
            b.ShowDialog();
            dgvDatos.DataSource = null;
            dgvDatos.DataSource = lista;
		}
	}
}
