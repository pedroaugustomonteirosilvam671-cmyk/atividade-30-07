/*
 * Criado por SharpDevelop.
 * Usuário: aluno_iot
 * Data: 28/07/2026
 * Hora: 08:11
 * 
 * Para alterar este modelo use Ferramentas | Opções | Codificação | Editar Cabeçalhos Padrão.
 */
namespace atividade_pra_entrega_quinta_1200
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label lblControle;
		private System.Windows.Forms.Label lblCodigo;
		private System.Windows.Forms.TextBox txtCodigo;
		private System.Windows.Forms.Label lblPreço;
		private System.Windows.Forms.TextBox txtPreço;
		private System.Windows.Forms.Label lblNome;
		private System.Windows.Forms.TextBox textBox1;
		private System.Windows.Forms.Label lblQuantidade;
		private System.Windows.Forms.TextBox textBox2;
		private System.Windows.Forms.Label lblCategoria;
		private System.Windows.Forms.ComboBox cboCategoria;
		private System.Windows.Forms.Label lblPesquisa;
		private System.Windows.Forms.TextBox txtPesquisa;
		private System.Windows.Forms.Button button1;
		private System.Windows.Forms.Button button2;
		private System.Windows.Forms.Button button3;
		private System.Windows.Forms.Button button4;
		private System.Windows.Forms.Button button5;
		private System.Windows.Forms.Button button6;
		private System.Windows.Forms.DataGridView dataGridView1;
		private System.Windows.Forms.DataGridViewTextBoxColumn cloCodigo;
		private System.Windows.Forms.DataGridViewTextBoxColumn cloNome;
		private System.Windows.Forms.DataGridViewTextBoxColumn cloCategoria;
		private System.Windows.Forms.DataGridViewTextBoxColumn cloPreço;
		private System.Windows.Forms.DataGridViewTextBoxColumn cloQuantidade;
		private System.Windows.Forms.DataGridViewTextBoxColumn cloValor;
		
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
			this.lblControle = new System.Windows.Forms.Label();
			this.lblCodigo = new System.Windows.Forms.Label();
			this.txtCodigo = new System.Windows.Forms.TextBox();
			this.lblPreço = new System.Windows.Forms.Label();
			this.txtPreço = new System.Windows.Forms.TextBox();
			this.lblNome = new System.Windows.Forms.Label();
			this.textBox1 = new System.Windows.Forms.TextBox();
			this.lblQuantidade = new System.Windows.Forms.Label();
			this.textBox2 = new System.Windows.Forms.TextBox();
			this.lblCategoria = new System.Windows.Forms.Label();
			this.cboCategoria = new System.Windows.Forms.ComboBox();
			this.lblPesquisa = new System.Windows.Forms.Label();
			this.txtPesquisa = new System.Windows.Forms.TextBox();
			this.button1 = new System.Windows.Forms.Button();
			this.button2 = new System.Windows.Forms.Button();
			this.button3 = new System.Windows.Forms.Button();
			this.button4 = new System.Windows.Forms.Button();
			this.button5 = new System.Windows.Forms.Button();
			this.button6 = new System.Windows.Forms.Button();
			this.dataGridView1 = new System.Windows.Forms.DataGridView();
			this.cloCodigo = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.cloNome = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.cloCategoria = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.cloPreço = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.cloQuantidade = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.cloValor = new System.Windows.Forms.DataGridViewTextBoxColumn();
			((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
			this.SuspendLayout();
			// 
			// lblControle
			// 
			this.lblControle.BackColor = System.Drawing.SystemColors.HotTrack;
			this.lblControle.Font = new System.Drawing.Font("Arial Narrow", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblControle.ForeColor = System.Drawing.SystemColors.HighlightText;
			this.lblControle.Location = new System.Drawing.Point(12, 9);
			this.lblControle.Name = "lblControle";
			this.lblControle.Size = new System.Drawing.Size(984, 42);
			this.lblControle.TabIndex = 0;
			this.lblControle.Text = "Sistema de Gerrenciamento de Estoque";
			// 
			// lblCodigo
			// 
			this.lblCodigo.AutoSize = true;
			this.lblCodigo.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblCodigo.Location = new System.Drawing.Point(16, 77);
			this.lblCodigo.Name = "lblCodigo";
			this.lblCodigo.Size = new System.Drawing.Size(53, 20);
			this.lblCodigo.TabIndex = 1;
			this.lblCodigo.Text = "Codigo";
			// 
			// txtCodigo
			// 
			this.txtCodigo.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.txtCodigo.Location = new System.Drawing.Point(16, 100);
			this.txtCodigo.Name = "txtCodigo";
			this.txtCodigo.Size = new System.Drawing.Size(198, 26);
			this.txtCodigo.TabIndex = 2;
			// 
			// lblPreço
			// 
			this.lblPreço.AutoSize = true;
			this.lblPreço.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblPreço.Location = new System.Drawing.Point(19, 149);
			this.lblPreço.Name = "lblPreço";
			this.lblPreço.Size = new System.Drawing.Size(45, 20);
			this.lblPreço.TabIndex = 3;
			this.lblPreço.Text = "Preço";
			// 
			// txtPreço
			// 
			this.txtPreço.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.txtPreço.Location = new System.Drawing.Point(19, 172);
			this.txtPreço.Name = "txtPreço";
			this.txtPreço.Size = new System.Drawing.Size(193, 26);
			this.txtPreço.TabIndex = 4;
			// 
			// lblNome
			// 
			this.lblNome.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblNome.Location = new System.Drawing.Point(257, 77);
			this.lblNome.Name = "lblNome";
			this.lblNome.Size = new System.Drawing.Size(141, 18);
			this.lblNome.TabIndex = 5;
			this.lblNome.Text = "Nome do Produto";
			// 
			// textBox1
			// 
			this.textBox1.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.textBox1.Location = new System.Drawing.Point(257, 100);
			this.textBox1.Name = "textBox1";
			this.textBox1.Size = new System.Drawing.Size(239, 26);
			this.textBox1.TabIndex = 6;
			// 
			// lblQuantidade
			// 
			this.lblQuantidade.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblQuantidade.Location = new System.Drawing.Point(257, 149);
			this.lblQuantidade.Name = "lblQuantidade";
			this.lblQuantidade.Size = new System.Drawing.Size(121, 17);
			this.lblQuantidade.TabIndex = 7;
			this.lblQuantidade.Text = "Quantidade";
			// 
			// textBox2
			// 
			this.textBox2.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.textBox2.Location = new System.Drawing.Point(257, 172);
			this.textBox2.Name = "textBox2";
			this.textBox2.Size = new System.Drawing.Size(238, 26);
			this.textBox2.TabIndex = 8;
			// 
			// lblCategoria
			// 
			this.lblCategoria.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblCategoria.Location = new System.Drawing.Point(546, 72);
			this.lblCategoria.Name = "lblCategoria";
			this.lblCategoria.Size = new System.Drawing.Size(155, 25);
			this.lblCategoria.TabIndex = 9;
			this.lblCategoria.Text = "Categoria";
			// 
			// cboCategoria
			// 
			this.cboCategoria.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.cboCategoria.FormattingEnabled = true;
			this.cboCategoria.Location = new System.Drawing.Point(546, 98);
			this.cboCategoria.Name = "cboCategoria";
			this.cboCategoria.Size = new System.Drawing.Size(164, 28);
			this.cboCategoria.TabIndex = 10;
			// 
			// lblPesquisa
			// 
			this.lblPesquisa.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblPesquisa.Location = new System.Drawing.Point(546, 140);
			this.lblPesquisa.Name = "lblPesquisa";
			this.lblPesquisa.Size = new System.Drawing.Size(144, 29);
			this.lblPesquisa.TabIndex = 11;
			this.lblPesquisa.Text = "Pesquisa";
			// 
			// txtPesquisa
			// 
			this.txtPesquisa.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.txtPesquisa.Location = new System.Drawing.Point(546, 172);
			this.txtPesquisa.Name = "txtPesquisa";
			this.txtPesquisa.Size = new System.Drawing.Size(405, 26);
			this.txtPesquisa.TabIndex = 12;
			// 
			// button1
			// 
			this.button1.Location = new System.Drawing.Point(21, 225);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(151, 49);
			this.button1.TabIndex = 13;
			this.button1.Text = "button1";
			this.button1.UseVisualStyleBackColor = true;
			// 
			// button2
			// 
			this.button2.Location = new System.Drawing.Point(211, 225);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(151, 49);
			this.button2.TabIndex = 14;
			this.button2.Text = "button2";
			this.button2.UseVisualStyleBackColor = true;
			// 
			// button3
			// 
			this.button3.Location = new System.Drawing.Point(405, 225);
			this.button3.Name = "button3";
			this.button3.Size = new System.Drawing.Size(151, 49);
			this.button3.TabIndex = 15;
			this.button3.Text = "button3";
			this.button3.UseVisualStyleBackColor = true;
			// 
			// button4
			// 
			this.button4.Location = new System.Drawing.Point(771, 225);
			this.button4.Name = "button4";
			this.button4.Size = new System.Drawing.Size(151, 49);
			this.button4.TabIndex = 16;
			this.button4.Text = "button4";
			this.button4.UseVisualStyleBackColor = true;
			// 
			// button5
			// 
			this.button5.Location = new System.Drawing.Point(591, 225);
			this.button5.Name = "button5";
			this.button5.Size = new System.Drawing.Size(151, 49);
			this.button5.TabIndex = 17;
			this.button5.Text = "button5";
			this.button5.UseVisualStyleBackColor = true;
			// 
			// button6
			// 
			this.button6.Location = new System.Drawing.Point(954, 225);
			this.button6.Name = "button6";
			this.button6.Size = new System.Drawing.Size(151, 49);
			this.button6.TabIndex = 18;
			this.button6.Text = "button6";
			this.button6.UseVisualStyleBackColor = true;
			// 
			// dataGridView1
			// 
			this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
			this.cloCodigo,
			this.cloNome,
			this.cloCategoria,
			this.cloPreço,
			this.cloQuantidade,
			this.cloValor});
			this.dataGridView1.Location = new System.Drawing.Point(113, 305);
			this.dataGridView1.Name = "dataGridView1";
			this.dataGridView1.Size = new System.Drawing.Size(883, 133);
			this.dataGridView1.TabIndex = 19;
			// 
			// cloCodigo
			// 
			this.cloCodigo.HeaderText = "codigo";
			this.cloCodigo.Name = "cloCodigo";
			this.cloCodigo.Width = 140;
			// 
			// cloNome
			// 
			this.cloNome.HeaderText = "Nome";
			this.cloNome.Name = "cloNome";
			this.cloNome.Width = 150;
			// 
			// cloCategoria
			// 
			this.cloCategoria.HeaderText = "Categoria";
			this.cloCategoria.Name = "cloCategoria";
			this.cloCategoria.Width = 140;
			// 
			// cloPreço
			// 
			this.cloPreço.HeaderText = "Preço";
			this.cloPreço.Name = "cloPreço";
			this.cloPreço.Width = 140;
			// 
			// cloQuantidade
			// 
			this.cloQuantidade.HeaderText = "Quantidade";
			this.cloQuantidade.Name = "cloQuantidade";
			this.cloQuantidade.Width = 130;
			// 
			// cloValor
			// 
			this.cloValor.HeaderText = "Valor de estoque";
			this.cloValor.Name = "cloValor";
			this.cloValor.Width = 140;
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(1127, 466);
			this.Controls.Add(this.dataGridView1);
			this.Controls.Add(this.button6);
			this.Controls.Add(this.button5);
			this.Controls.Add(this.button4);
			this.Controls.Add(this.button3);
			this.Controls.Add(this.button2);
			this.Controls.Add(this.button1);
			this.Controls.Add(this.txtPesquisa);
			this.Controls.Add(this.lblPesquisa);
			this.Controls.Add(this.cboCategoria);
			this.Controls.Add(this.lblCategoria);
			this.Controls.Add(this.textBox2);
			this.Controls.Add(this.lblQuantidade);
			this.Controls.Add(this.textBox1);
			this.Controls.Add(this.lblNome);
			this.Controls.Add(this.txtPreço);
			this.Controls.Add(this.lblPreço);
			this.Controls.Add(this.txtCodigo);
			this.Controls.Add(this.lblCodigo);
			this.Controls.Add(this.lblControle);
			this.Name = "MainForm";
			this.Text = "atividade pra entrega quinta 1200";
			((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
