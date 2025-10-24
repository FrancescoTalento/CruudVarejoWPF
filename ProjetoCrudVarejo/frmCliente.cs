using Microsoft.VisualBasic;
using MySqlX.XDevAPI;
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
    public partial class frmCliente : Form
    {
        private readonly Conexao _bd;
        public frmCliente()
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

        //private void frmCliente_Load(object sender, EventArgs e)
        //{

        //}
        private void LimpaCampos()
        {
            lblID.Text = "vazia";
            textBox1.Text = string.Empty;
            textBox2.Text = string.Empty;
            comboBox1.SelectedIndex = -1;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(textBox2.Text) || comboBox1.SelectedIndex < 0)
            {
                MessageBox.Show("Preencha todos os campos antes de cadastrar o cliente!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var cliente = new Cliente();
            cliente.SetNome(textBox1.Text.Trim());
            cliente.SetTelefone(textBox2.Text.Trim());
            cliente.SetSexo(comboBox1.SelectedItem.ToString().StartsWith("Masculino") ? "M" : "F");

            string comando = $"INSERT INTO tblCliente (nome, telefone, sexo) VALUES ('{cliente.GetNome()}', '{cliente.GetTelefone()}', '{cliente.GetSexo()}')";
            try
            {
                _bd?.ExecutarComandos(comando);
                MessageBox.Show("Cliente cadastrado com sucesso!", "Informação", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                MessageBox.Show("Nenhum cliente selecionado para excluir. Utilize a pesquisa primeiro.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var id = lblID.Text;
            var confirmar = MessageBox.Show($"Confirma a exclusão do cliente de ID {id}?", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmar != DialogResult.Yes) return;

            string comando = $"DELETE FROM tblCliente WHERE id = {id}";
            try
            {
                _bd?.ExecutarComandos(comando);
                MessageBox.Show("Cliente excluído com sucesso!", "Informação", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                MessageBox.Show("Nenhum cliente selecionado para alterar. Utilize a pesquisa primeiro.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(textBox2.Text) || comboBox1.SelectedIndex < 0)
            {
                MessageBox.Show("Preencha todos os campos antes de alterar o cliente!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var id = lblID.Text;
            var nome = textBox1.Text.Trim();
            var telefone = textBox2.Text.Trim();
            var sexo = comboBox1.SelectedItem.ToString().StartsWith("Masculino") ? "M" : "F";
            string comando = $"UPDATE tblCliente SET nome = '{nome}', telefone = '{telefone}', sexo = '{sexo}' WHERE id = {id}";
            try
            {
                _bd?.ExecutarComandos(comando);
                MessageBox.Show("Cliente atualizado com sucesso!", "Informação", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpaCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao atualizar: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            string input = Interaction.InputBox("Digite o ID do cliente a ser pesquisado:", "Pesquisar Cliente", "");
            if (string.IsNullOrWhiteSpace(input)) return;

            if (!int.TryParse(input, out int id))
            {
                MessageBox.Show("ID inválido. Informe um número inteiro.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string consulta = $"SELECT * FROM tblCliente WHERE id = {id}";
            try
            {
                var tabela = _bd?.ExecutarConsulta(consulta);
                if (tabela == null || tabela.Rows.Count == 0)
                {
                    MessageBox.Show("Cliente não encontrado.", "Informação", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var linha = tabela.Rows[0];
                lblID.Text = linha["id"].ToString();
                textBox1.Text = linha["nome"].ToString();
                textBox2.Text = linha["telefone"].ToString();
                string sexo = linha["sexo"].ToString();
                comboBox1.SelectedIndex = sexo == "M" ? 0 : 1;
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
