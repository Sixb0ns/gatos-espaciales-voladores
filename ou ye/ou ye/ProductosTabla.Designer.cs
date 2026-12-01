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
			this.btnBorrar = new System.Windows.Forms.Button();
			this.btnAgregar = new System.Windows.Forms.Button();
			this.btnEditaer = new System.Windows.Forms.Button();
			((System.ComponentModel.ISupportInitialize)(this.dgvDatos)).BeginInit();
			this.menuStrip1.SuspendLayout();
			this.SuspendLayout();
			// 
			// dgvDatos
			// 
			this.dgvDatos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvDatos.Location = new System.Drawing.Point(12, 27);
			this.dgvDatos.Name = "dgvDatos";
			this.dgvDatos.Size = new System.Drawing.Size(414, 150);
			this.dgvDatos.TabIndex = 0;
			this.dgvDatos.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvDatosCellContentClick);
			// 
			// menuStrip1
			// 
			this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
									this.tsbSalir});
			this.menuStrip1.Location = new System.Drawing.Point(0, 0);
			this.menuStrip1.Name = "menuStrip1";
			this.menuStrip1.Size = new System.Drawing.Size(438, 24);
			this.menuStrip1.TabIndex = 1;
			this.menuStrip1.Text = "menuStrip1";
			// 
			// tsbSalir
			// 
			this.tsbSalir.Name = "tsbSalir";
			this.tsbSalir.Size = new System.Drawing.Size(41, 20);
			this.tsbSalir.Text = "&Salir";
			// 
			// btnBorrar
			// 
			this.btnBorrar.Font = new System.Drawing.Font("Palatino Linotype", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnBorrar.Location = new System.Drawing.Point(13, 204);
			this.btnBorrar.Name = "btnBorrar";
			this.btnBorrar.Size = new System.Drawing.Size(86, 27);
			this.btnBorrar.TabIndex = 2;
			this.btnBorrar.Text = "Borrar";
			this.btnBorrar.UseVisualStyleBackColor = true;
			// 
			// btnAgregar
			// 
			this.btnAgregar.Font = new System.Drawing.Font("Palatino Linotype", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnAgregar.Location = new System.Drawing.Point(179, 204);
			this.btnAgregar.Name = "btnAgregar";
			this.btnAgregar.Size = new System.Drawing.Size(86, 27);
			this.btnAgregar.TabIndex = 3;
			this.btnAgregar.Text = "Agregar";
			this.btnAgregar.UseVisualStyleBackColor = true;
			this.btnAgregar.Click += new System.EventHandler(this.BtnAgregarClick);
			// 
			// btnEditaer
			// 
			this.btnEditaer.Font = new System.Drawing.Font("Palatino Linotype", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnEditaer.Location = new System.Drawing.Point(340, 204);
			this.btnEditaer.Name = "btnEditaer";
			this.btnEditaer.Size = new System.Drawing.Size(86, 27);
			this.btnEditaer.TabIndex = 4;
			this.btnEditaer.Text = "Editar";
			this.btnEditaer.UseVisualStyleBackColor = true;
			// 
			// ProductosTabla
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(438, 262);
			this.Controls.Add(this.btnEditaer);
			this.Controls.Add(this.btnAgregar);
			this.Controls.Add(this.btnBorrar);
			this.Controls.Add(this.dgvDatos);
			this.Controls.Add(this.menuStrip1);
			this.MainMenuStrip = this.menuStrip1;
			this.Name = "ProductosTabla";
			this.Text = "ProductosTabla";
			((System.ComponentModel.ISupportInitialize)(this.dgvDatos)).EndInit();
			this.menuStrip1.ResumeLayout(false);
			this.menuStrip1.PerformLayout();
			this.ResumeLayout(false);
			this.PerformLayout();
		}
		private System.Windows.Forms.Button btnEditaer;
		private System.Windows.Forms.Button btnAgregar;
		private System.Windows.Forms.Button btnBorrar;
		private System.Windows.Forms.ToolStripMenuItem tsbSalir;
		private System.Windows.Forms.MenuStrip menuStrip1;
		private System.Windows.Forms.DataGridView dgvDatos;
	}
}
