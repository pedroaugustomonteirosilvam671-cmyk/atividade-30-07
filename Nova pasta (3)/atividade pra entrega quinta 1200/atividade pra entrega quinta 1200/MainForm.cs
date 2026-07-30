using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace atividade_pra_entrega_quinta_1200
{
	
	public partial class MainForm : Form
	{
		public MainForm()
		{
			
			InitializeComponent();
			
		 InicializarComponentesCustomizados();
        }

        private void InicializarComponentesCustomizados()
        {
            // Configuração das categorias no ComboBox
            cmbCategoria.Items.Clear();
            cmbCategoria.Items.Add("Selecione uma categoria");
            cmbCategoria.Items.Add("Informática");
            cmbCategoria.Items.Add("Periféricos");
            cmbCategoria.Items.Add("Eletrônicos");
            cmbCategoria.Items.Add("Escritório");
            cmbCategoria.Items.Add("Acessórios");
            cmbCategoria.Items.Add("Outros");
            cmbCategoria.SelectedIndex = 0;

            // Configuração básica do DataGridView
            dgvProdutos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProdutos.MultiSelect = false;
            dgvProdutos.ReadOnly = true;

            AtualizarDataGridView(produtos);
        }

        #region Eventos do Formulário

        // C - CREATE
        private void btnAdicionar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos(out int codigo, out decimal preco, out int quantidade))
                return;

            // RN02 - Código Único
            if (produtos.Any(p => p.Codigo == codigo))
            {
                MessageBox.Show("Já existe um produto cadastrado com esse código.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCodigo.Focus();
                return;
            }

            // Instanciação e adição do objeto
            Produto novoProduto = new Produto(codigo, txtNome.Text.Trim(), cmbCategoria.SelectedItem.ToString(), preco, quantidade);
            produtos.Add(novoProduto);

            MessageBox.Show("Produto cadastrado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

            AtualizarDataGridView(produtos);
            LimparCampos();
        }

        // R - READ (Seleção) - CORRIGIDO: Zera produtoSelecionado quando nada está selecionado
        private void dgvProdutos_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvProdutos.SelectedRows.Count > 0)
            {
                produtoSelecionado = dgvProdutos.SelectedRows[0].DataBoundItem as Produto;
                if (produtoSelecionado != null)
                {
                    txtCodigo.Text = produtoSelecionado.Codigo.ToString();
                    txtCodigo.Enabled = false; // Impede alteração da chave (código) durante edição
                    txtNome.Text = produtoSelecionado.Nome;
                    cmbCategoria.SelectedItem = produtoSelecionado.Categoria;
                    txtPreco.Text = produtoSelecionado.Preco.ToString("N2");
                    txtQuantidade.Text = produtoSelecionado.Quantidade.ToString();
                }
            }
            else
            {
                // CORREÇÃO: Evita que 'produtoSelecionado' mantenha uma referência antiga
                produtoSelecionado = null;
            }
        }

        // U - UPDATE
        private void btnAtualizar_Click(object sender, EventArgs e)
        {
            // RN07 - Atualização com seleção
            if (produtoSelecionado == null)
            {
                MessageBox.Show("Selecione um produto para atualizar.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidarCampos(out _, out decimal preco, out int quantidade))
                return;

            // Atualização do objeto
            produtoSelecionado.Nome = txtNome.Text.Trim();
            produtoSelecionado.Categoria = cmbCategoria.SelectedItem.ToString();
            produtoSelecionado.Preco = preco;
            produtoSelecionado.Quantidade = quantidade;

            MessageBox.Show("Produto atualizado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

            AtualizarDataGridView(produtos);
            LimparCampos();
        }

        // D - DELETE
        private void btnExcluir_Click(object sender, EventArgs e)
        {
            // RN08 - Exclusão com seleção
            if (produtoSelecionado == null)
            {
                MessageBox.Show("Selecione um produto para excluir.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // RN09 - Confirmação da exclusão
            DialogResult confirmacao = MessageBox.Show(
                "Deseja realmente excluir o produto selecionado?", 
                "Confirmação de Exclusão", 
                MessageBoxButtons.YesNo, 
                MessageBoxIcon.Question
            );

            if (confirmacao == DialogResult.Yes)
            {
                produtos.Remove(produtoSelecionado);
                MessageBox.Show("Produto excluído com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                AtualizarDataGridView(produtos);
                LimparCampos();
            }
        }

        // PESQUISA (RN11)
        private void txtPesquisa_TextChanged(object sender, EventArgs e)
        {
            PesquisarProdutos();
        }

        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            PesquisarProdutos();
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            LimparCampos();
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            DialogResult confirmacao = MessageBox.Show(
                "Deseja realmente encerrar o sistema?", 
                "Sair do Sistema", 
                MessageBoxButtons.YesNo, 
                MessageBoxIcon.Question
            );

            if (confirmacao == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        #endregion

        #region Métodos Auxiliares de Lógica e Validação (Seção 8.1)

        // CORRIGIDO: Suporte a múltiplos formatos numéricos no 'txtPreco'
        private bool ValidarCampos(out int codigo, out decimal preco, out int quantidade)
        {
            codigo = 0;
            preco = 0;
            quantidade = 0;

            if (!int.TryParse(txtCodigo.Text, out codigo) || codigo <= 0)
            {
                MessageBox.Show("Informe um código numérico válido e maior que zero.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCodigo.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtNome.Text))
            {
                MessageBox.Show("Digite o nome do produto.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNome.Focus();
                return false;
            }

            if (cmbCategoria.SelectedIndex <= 0)
            {
                MessageBox.Show("Selecione uma categoria válida.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbCategoria.Focus();
                return false;
            }

            // CORREÇÃO: Permite converter valores formatados (ex: "1.250,50" ou "1250.50") sem gerar falhas de Parsing
            string precoTexto = txtPreco.Text.Trim();
            if (!decimal.TryParse(precoTexto, System.Globalization.NumberStyles.Number | System.Globalization.NumberStyles.Currency, System.Globalization.CultureInfo.CurrentCulture, out preco) || preco <= 0)
            {
                MessageBox.Show("Informe um preço válido e maior que zero.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPreco.Focus();
                return false;
            }

            if (!int.TryParse(txtQuantidade.Text, out quantidade) || quantidade < 0)
            {
                MessageBox.Show("Informe uma quantidade válida (não pode ser negativa).", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtQuantidade.Focus();
                return false;
            }

            return true;
        }

        private void PesquisarProdutos()
        {
            string termo = txtPesquisa.Text.Trim().ToLower();

            if (string.IsNullOrWhiteSpace(termo))
            {
                AtualizarDataGridView(produtos);
                return;
            }

            var listaFiltrada = produtos.Where(p => 
                p.Codigo.ToString().Contains(termo) ||
                p.Nome.ToLower().Contains(termo) ||
                p.Categoria.ToLower().Contains(termo)
            ).ToList();

            AtualizarDataGridView(listaFiltrada);
        }

        private void AtualizarDataGridView(List<Produto> lista)
        {
            dgvProdutos.DataSource = null;
            dgvProdutos.DataSource = lista;

            if (dgvProdutos.Columns["Preco"] != null)
            {
                dgvProdutos.Columns["Preco"].DefaultCellStyle.Format = "C2";
                dgvProdutos.Columns["Preco"].HeaderText = "Preço Unitário";
            }

            if (dgvProdutos.Columns["ValorEmEstoque"] != null)
            {
                dgvProdutos.Columns["ValorEmEstoque"].DefaultCellStyle.Format = "C2";
                dgvProdutos.Columns["ValorEmEstoque"].HeaderText = "Valor em Estoque";
            }
        }

        private void LimparCampos()
        {
            txtCodigo.Clear();
            txtCodigo.Enabled = true;
            txtNome.Clear();
            cmbCategoria.SelectedIndex = 0;
            txtPreco.Clear();
            txtQuantidade.Clear();
            txtPesquisa.Clear();

            produtoSelecionado = null;
            dgvProdutos.ClearSelection();
            AtualizarDataGridView(produtos);
            txtCodigo.Focus();
        }

        #endregion