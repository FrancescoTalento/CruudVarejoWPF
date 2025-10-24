using Microsoft.VisualBasic;
using ProjetoCrudVarejo.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjetoCrudVarejo
{
    public partial class frmFornecedor : Form
    {
        private readonly Conexao _bd;

        public frmFornecedor()
        {
            InitializeComponent();
            try
            {
                _bd = new Conexao();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro de configuração", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void LimpaCampos()
        {
            lblID.Text = "vazia";
            txtRazaoSocial.Text = string.Empty;
            txtNomeFantasia.Text = string.Empty;
            txtCnpj.Text = string.Empty;
        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRazaoSocial.Text) ||
               string.IsNullOrWhiteSpace(txtNomeFantasia.Text) ||
               string.IsNullOrWhiteSpace(txtCnpj.Text))
            {
                MessageBox.Show("Preencha todos os campos antes de cadastrar o fornecedor!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var fornecedor = new Fornecedor();
            fornecedor.SetRazaoSocial(txtRazaoSocial.Text.Trim());
            fornecedor.SetNomeFantasia(txtNomeFantasia.Text.Trim());
            fornecedor.SetCnpj(txtCnpj.Text.Trim());

            string comando = $"INSERT INTO tblFornecedor (razao_social, nome_fantasia, cnpj) " +
                              $"VALUES ('{fornecedor.GetRazaoSocial()}', '{fornecedor.GetNomeFantasia()}', '{fornecedor.GetCnpj()}')";
            try
            {
                _bd?.ExecutarComandos(comando);
                MessageBox.Show("Fornecedor cadastrado com sucesso!", "Informação", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpaCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao cadastrar: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (lblID.Text == "vazia")
            {
                MessageBox.Show("Nenhum fornecedor selecionado para excluir. Utilize a pesquisa primeiro.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var id = lblID.Text;
            var confirmar = MessageBox.Show($"Confirma a exclusão do fornecedor de ID {id}?", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmar != DialogResult.Yes) return;

            string comando = $"DELETE FROM tblFornecedor WHERE id = {id}";
            try
            {
                _bd?.ExecutarComandos(comando);
                MessageBox.Show("Fornecedor excluído com sucesso!", "Informação", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpaCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao excluir: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAlterar_Click(object sender, EventArgs e)
        {
            if (lblID.Text == "vazia")
            {
                MessageBox.Show("Nenhum fornecedor selecionado para alterar. Utilize a pesquisa primeiro.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtRazaoSocial.Text) ||
                string.IsNullOrWhiteSpace(txtNomeFantasia.Text) ||
                string.IsNullOrWhiteSpace(txtCnpj.Text))
            {
                MessageBox.Show("Preencha todos os campos antes de alterar o fornecedor!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string id = lblID.Text;
            string comando = $"UPDATE tblFornecedor SET razao_social = '{txtRazaoSocial.Text.Trim()}', " +
                              $"nome_fantasia = '{txtNomeFantasia.Text.Trim()}', cnpj = '{txtCnpj.Text.Trim()}' WHERE id = {id}";
            try
            {
                _bd?.ExecutarComandos(comando);
                MessageBox.Show("Fornecedor atualizado com sucesso!", "Informação", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpaCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao atualizar: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            string input = Interaction.InputBox("Digite o ID do fornecedor a ser pesquisado:", "Pesquisar Fornecedor", "");
            if (string.IsNullOrWhiteSpace(input)) return;
            if (!int.TryParse(input, out int id))
            {
                MessageBox.Show("ID inválido. Informe um número inteiro.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string consulta = $"SELECT * FROM tblFornecedor WHERE id = {id}";
            try
            {
                var tabela = _bd?.ExecutarConsulta(consulta);
                if (tabela == null || tabela.Rows.Count == 0)
                {
                    MessageBox.Show("Fornecedor não encontrado.", "Informação", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var linha = tabela.Rows[0];
                lblID.Text = linha["id"].ToString();
                txtRazaoSocial.Text = linha["razao_social"].ToString();
                txtNomeFantasia.Text = linha["nome_fantasia"].ToString();
                txtCnpj.Text = linha["cnpj"].ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao pesquisar: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
