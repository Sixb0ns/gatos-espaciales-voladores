/*
 * Created by SharpDevelop.
 * User: CC2_PC25
 * Date: 30/11/2026
 * Time: 07:44 a. m.
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace ou_ye
{
	partial class ProductosTabla
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		
		/// <summary>
		/// Disposes resources used by the form.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing) {
				if (components != null) {
					components.Dispose();
				}
			}
			base.Dispose(disposing);
		}
		
		/// <summary>
		/// This method is required for Windows Forms designer support.
		/// Do not change the method contents inside the source code editor. The Forms designer might
		/// not be able to load this method if it was changed manually.
		/// </summary>
		private void InitializeComponent()
		{
			this.dgvDatos = new System.Windows.Forms.DataGridView();
			this.menuStrip1 = new System.Windows.Forms.MenuStrip();
			this.tsbSalir = new System.Windows.Forms.ToolStripMenuItem();
			this.btnEditar = new System.Windows.Forms.Button();
			this.btnAgregar = new System.Windows.Forms.Button();
			this.btnEditaer = new System.Windows.Forms.Button();
			((System.ComponentModel.ISupportInitialize)(this.dgvDatos)).BeginInit();
			this.menuStrip1.SuspendLayout();
			this.SuspendLayout();
			// 
			// dgvDatos
			// 
			this.dgvDatos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvDatos.Location = new System.Drawing.Point(18, 42);
			this.dgvDatos.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.dgvDatos.Name = "dgvDatos";
			this.dgvDatos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
			this.dgvDatos.Size = new System.Drawing.Size(621, 231);
			this.dgvDatos.TabIndex = 0;
			this.dgvDatos.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvDatosCellContentClick);
			// 
			// menuStrip1
			// 
			this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
									this.tsbSalir});
			this.menuStrip1.Location = new System.Drawing.Point(0, 0);
			this.menuStrip1.Name = "menuStrip1";
			this.menuStrip1.Padding = new System.Windows.Forms.Padding(9, 3, 0, 3);
			this.menuStrip1.Size = new System.Drawing.Size(657, 35);
			this.menuStrip1.TabIndex = 1;
			this.menuStrip1.Text = "menuStrip1";
			// 
			// tsbSalir
			// 
			this.tsbSalir.Name = "tsbSalir";
			this.tsbSalir.Size = new System.Drawing.Size(57, 29);
			this.tsbSalir.Text = "&Salir";
			// 
			// btnEditar
			// 
			this.btnEditar.Font = new System.Drawing.Font("Palatino Linotype", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnEditar.Location = new System.Drawing.Point(20, 314);
			this.btnEditar.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.btnEditar.Name = "btnEditar";
			this.btnEditar.Size = new System.Drawing.Size(129, 42);
			this.btnEditar.TabIndex = 2;
			this.btnEditar.Text = "Editar";
			this.btnEditar.UseVisualStyleBackColor = true;
			this.btnEditar.Click += new System.EventHandler(this.BtnEditarClick);
			// 
			// btnAgregar
			// 
			this.btnAgregar.Font = new System.Drawing.Font("Palatino Linotype", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnAgregar.Location = new System.Drawing.Point(268, 314);
			this.btnAgregar.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.btnAgregar.Name = "btnAgregar";
			this.btnAgregar.Size = new System.Drawing.Size(129, 42);
			this.btnAgregar.TabIndex = 3;
			this.btnAgregar.Text = "Agregar";
			this.btnAgregar.UseVisualStyleBackColor = true;
			this.btnAgregar.Click += new System.EventHandler(this.BtnAgregarClick);
			// 
			// btnEditaer
			// 
			this.btnEditaer.Font = new System.Drawing.Font("Palatino Linotype", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnEditaer.Location = new System.Drawing.Point(510, 314);
			this.btnEditaer.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.btnEditaer.Name = "btnEditaer";
			this.btnEditaer.Size = new System.Drawing.Size(129, 42);
			this.btnEditaer.TabIndex = 4;
			this.btnEditaer.Text = "Eliminar";
			this.btnEditaer.UseVisualStyleBackColor = true;
			this.btnEditaer.Click += new System.EventHandler(this.BtnEditaerClick);
			// 
			// ProductosTabla
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(657, 403);
			this.Controls.Add(this.btnEditaer);
			this.Controls.Add(this.btnAgregar);
			this.Controls.Add(this.btnEditar);
			this.Controls.Add(this.dgvDatos);
			this.Controls.Add(this.menuStrip1);
			this.MainMenuStrip = this.menuStrip1;
			this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.Name = "ProductosTabla";
			this.Text = "ProductosTabla";
			this.Load += new System.EventHandler(this.ProductosTablaLoad);
			((System.ComponentModel.ISupportInitialize)(this.dgvDatos)).EndInit();
			this.menuStrip1.ResumeLayout(false);
			this.menuStrip1.PerformLayout();
			this.ResumeLayout(false);
			this.PerformLayout();
		}
		private System.Windows.Forms.Button btnEditaer;
		private System.Windows.Forms.Button btnAgregar;
		private System.Windows.Forms.Button btnEditar;
		private System.Windows.Forms.ToolStripMenuItem tsbSalir;
		private System.Windows.Forms.MenuStrip menuStrip1;
		private System.Windows.Forms.DataGridView dgvDatos;
	}
}
