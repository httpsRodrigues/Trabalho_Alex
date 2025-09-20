using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Gerenciador_de_Estoque.Repositório;
using Npgsql;

namespace Gerenciador_de_Estoque
{

    public partial class VisualizarProduto : Form
    {

        public VisualizarProduto()
        {
            InitializeComponent();
            CarregarProdutos();
        }

        private void CarregarProdutos()
        {
            dgv_visualizarProdutos.AutoGenerateColumns = true;
            dgv_visualizarProdutos.DataSource = Banco.VisualizarProdutos();
        }

        private void btn_incrementar_Click(object sender, EventArgs e)
        {
            if (dgv_visualizarProdutos.CurrentRow == null)
            {
                MessageBox.Show("selecione um produto");
                return;
            }

            if (!int.TryParse(tbx_estoque.Text, out int valor))
            {
                MessageBox.Show("digite um número válido");
                return;
            }

            int idProduto = Convert.ToInt32(dgv_visualizarProdutos.CurrentRow.Cells["id_produto"].Value);
            Banco.AtualizarEstoque(idProduto, valor);

            CarregarProdutos();
        }



        private void btn_decrementar_Click_1(object sender, EventArgs e)
        {
            if (dgv_visualizarProdutos.CurrentRow == null)
            {
                MessageBox.Show("Selecione um produto.");
                return;
            }

            if (!int.TryParse(tbx_estoque.Text, out int valor))
            {
                MessageBox.Show("Digite um número válido.");
                return;
            }

            int idProduto = Convert.ToInt32(dgv_visualizarProdutos.CurrentRow.Cells["id_produto"].Value);
            Banco.AtualizarEstoque(idProduto, -valor);

            CarregarProdutos();
        }

        private void btn_voltar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        
    }
}
