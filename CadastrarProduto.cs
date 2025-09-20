using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using Npgsql;
using Gerenciador_de_Estoque.Repositório;

namespace Gerenciador_de_Estoque
{
    public partial class CadastrarProduto : Form
    { 

        public CadastrarProduto()
        {
            InitializeComponent();
        }

        private void btn_cadastrar_Click(object sender, EventArgs e)
        {
            string nome = tbx_nome.Text;

            if (!decimal.TryParse(tbx_preco.Text, out decimal preco))
            {
                MessageBox.Show("Preço inválido. Digite um número");
                return;
            }

            int quantidade = Convert.ToInt32(tbx_quantidade.Text);

            Produto produto = new Produto(nome, preco, quantidade);

            Banco.CadastrarProduto(produto);

            this.Close();
        }

        private void btn_voltar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
