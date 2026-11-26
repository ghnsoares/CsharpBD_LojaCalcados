
using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace ProjetoCalcados
{
    public partial class Form1 : Form
    {
        string stringConexao = "Server=localhost;Database=loja_calcados;Uid=root;Pwd=;";

        public Form1()
        {
            InitializeComponent();
            if (!this.DesignMode)
            { 
                CarregarProdutos();
            }
        }

        // CARREGAR PRODUTOS
        private void CarregarProdutos()
        {
            try
            {
                using (MySqlConnection con = new MySqlConnection(stringConexao))
                {
                    string sql = "SELECT * FROM produtos";

                    MySqlDataAdapter da = new MySqlDataAdapter(sql, con);
                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dataGridView1.DataSource = dt;
                }
            }
            catch{}
        }

        // SALVAR PRODUTO
        private void btnSalvar_Click(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection con = new MySqlConnection(stringConexao))
                {
                    string sql = @"INSERT INTO produtos
                    (id, modelo, marca, categoria, numeracao, preco, estoque)
                    VALUES
                    (@id, @modelo, @marca, @categoria, @numeracao, @preco, @estoque)";

                    MySqlCommand cmd = new MySqlCommand(sql, con);

                    cmd.Parameters.AddWithValue("@id", txtId.Text);
                    cmd.Parameters.AddWithValue("@modelo", txtModelo.Text);
                    cmd.Parameters.AddWithValue("@marca", cmbMarca.Text);
                    cmd.Parameters.AddWithValue("@categoria", cmbCategoria.Text);
                    cmd.Parameters.AddWithValue("@numeracao", Convert.ToInt32(cmbNumeracao.Text));
                    cmd.Parameters.AddWithValue("@preco", numPreco.Value);
                    cmd.Parameters.AddWithValue("@estoque", Convert.ToInt32(numEstoque.Value));

                    con.Open();
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Calçado salvo com sucesso!");

                    CarregarProdutos();
                }
            }
            catch{}
        }

        // EDITAR PRODUTO
        private void btnEditar_Click(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection con = new MySqlConnection(stringConexao))
                {
                    string sql = @"UPDATE produtos SET
                    modelo = @modelo,
                    marca = @marca,
                    numeracao = @numeracao,
                    preco = @preco,
                    estoque = @estoque
                    WHERE id = @id";

                    MySqlCommand cmd = new MySqlCommand(sql, con);

                    cmd.Parameters.AddWithValue("@id", Convert.ToInt32(txtId.Text));
                    cmd.Parameters.AddWithValue("@modelo", txtModelo.Text);
                    cmd.Parameters.AddWithValue("@marca", cmbMarca.Text);
                    cmd.Parameters.AddWithValue("@numeracao", Convert.ToInt32(cmbNumeracao.Text));
                    cmd.Parameters.AddWithValue("@preco", numPreco.Value);
                    cmd.Parameters.AddWithValue("@estoque", numEstoque.Value);

                    con.Open();

                    int resultado = cmd.ExecuteNonQuery();

                    if (resultado > 0)
                        MessageBox.Show("Calçado atualizado com sucesso!");
                    else
                        MessageBox.Show("Produto não encontrado!");

                    CarregarProdutos();
                }
            }
            catch{}
        }

        // REMOVER PRODUTO
        private void btnRemover_Click(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection con = new MySqlConnection(stringConexao))
                {
                    string sql = "DELETE FROM produtos WHERE id = @id";

                    MySqlCommand cmd = new MySqlCommand(sql, con);

                    cmd.Parameters.AddWithValue("@id", Convert.ToInt32(txtId.Text));

                    con.Open();

                    int resultado = cmd.ExecuteNonQuery();

                    if (resultado > 0)
                        MessageBox.Show("Calçado removido com sucesso!");
                    else
                        MessageBox.Show("Produto não encontrado!");

                    CarregarProdutos();
                }
            }
            catch{}
        }
    }
}
