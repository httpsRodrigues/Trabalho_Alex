using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Npgsql;

namespace Gerenciador_de_Estoque.Repositório
{
    internal class Banco
    {
        private static string connectionString = "Host=localhost;Port=5432;Username=postgres;Password=dbadmin;Database=GerenciadorEstoque;";


        public static void CadastrarProduto(Produto produto)
        {
            using (var conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();

                string sql = "INSERT INTO produto (nome, preco, quantidade) VALUES (@nome, @preco, @quantidade)";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("nome", produto.nome);
                    cmd.Parameters.AddWithValue("preco", produto.preco);
                    cmd.Parameters.AddWithValue("quantidade", produto.quantidade);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static DataTable VisualizarProdutos()
        {
            using (var conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();

                string sql = "SELECT id_produto, nome, preco, quantidade FROM produto";

                using (var adapter = new NpgsqlDataAdapter(sql, conn))
                {
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);
                    return dataTable;              
                }
            }

        }

        public static void AtualizarEstoque(int idProduto, int quantidadeAlteracao)
        {
            using (var conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();

                string sql = "UPDATE produto SET quantidade = quantidade + @quantidadeAlteracao WHERE id_produto = @id";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("quantidadeAlteracao", quantidadeAlteracao);
                    cmd.Parameters.AddWithValue("id", idProduto);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
