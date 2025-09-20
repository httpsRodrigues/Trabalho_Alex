namespace Gerenciador_de_Estoque
{
    public partial class MenuPrincipal : Form
    {
        public MenuPrincipal()
        {
            InitializeComponent();
        }

        private void btn_sair_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btn_cadastrar_Click(object sender, EventArgs e)
        {
            CadastrarProduto telaCadastro = new CadastrarProduto();
            telaCadastro.ShowDialog();
        }

        private void btn_visualizar_Click(object sender, EventArgs e)
        {
            VisualizarProduto telaVisualizar = new VisualizarProduto();
            telaVisualizar.ShowDialog();
        }
    }
}
