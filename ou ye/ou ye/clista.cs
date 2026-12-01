/*
 * Created by SharpDevelop.
 * User: CC2_PC25
 * Date: 01/12/2026
 * Time: 07:40 a. m.
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;

namespace ou_ye
{
	/// <summary>
	/// Description of clista.
	/// </summary>
	public class clista
	{
		public int stock {get; set;}
		public int codigo {get; set;}
		public double precio {get; set;}
		public string nombre {get; set;}
		public clista(int Codigo, string Nombre, double Precio, int Stock)
		{
			stock=Stock;
			codigo=Codigo;
			nombre=Nombre;
			precio=Precio;
		}
	}
}
