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
		
		void ProductosTablaLoad(object sender, EventArgs e)
		{
		}
		
		void BtnEditaerClick(object sender, EventArgs e)
		{
			if(dgvDatos.CurrentCell!= null){
				DialogResult r= MessageBox.Show("seguro que quieres eliminar el producto asignado?","Verificacion", MessageBoxButtons.YesNo,MessageBoxIcon.Exclamation);
				
				if(r== DialogResult.Yes){
					int seleccion= dgvDatos.CurrentCell.RowIndex;
					lista.RemoveAt(seleccion);
					dgvDatos.DataSource = null;
            		dgvDatos.DataSource = lista;
				}
			}
			else{
				MessageBox.Show("Seleccione la columna","Verificacion", MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
			}
		}
		
		void BtnEditarClick(object sender, EventArgs e)
		{
			
		}
		
		void AgregarToolStripMenuItemClick(object sender, EventArgs e)
		{
			Form2 b = new Form2();
			b.lista = lista;
            b.ShowDialog();
            dgvDatos.DataSource = null;
            dgvDatos.DataSource = lista;
		}
		
		void EditarToolStripMenuItemClick(object sender, EventArgs e)
		{
			if(dgvDatos.CurrentCell!= null){
				  int i = dgvDatos.CurrentCell.RowIndex;
				  Form2 f= new Form2();
				  f.lista= lista;
				  f.productoEditar=lista[i];
				  f.ShowDialog();
				  dgvDatos.DataSource = null;
    			  dgvDatos.DataSource = lista;
			}
			else{
				MessageBox.Show("Seleccione la columna","Verificacion", MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
			}
		}
		
		void EliminarToolStripMenuItemClick(object sender, EventArgs e)
		{
			if(dgvDatos.CurrentCell!= null){
				DialogResult r= MessageBox.Show("seguro que quieres eliminar el producto asignado?","Verificacion", MessageBoxButtons.YesNo,MessageBoxIcon.Exclamation);
				
				if(r== DialogResult.Yes){
					int seleccion= dgvDatos.CurrentCell.RowIndex;
					lista.RemoveAt(seleccion);
					dgvDatos.DataSource = null;
            		dgvDatos.DataSource = lista;
				}
			}
			else{
				MessageBox.Show("Seleccione la columna","Verificacion", MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
			}
			
		}
		
		void TsbSalirClick(object sender, EventArgs e)
		{
			Application.Exit();
		}
	}
}
