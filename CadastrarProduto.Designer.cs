namespace Gerenciador_de_Estoque
{
    partial class CadastrarProduto
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tbx_nome = new TextBox();
            tbx_preco = new TextBox();
            tbx_quantidade = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            btn_cadastrar = new Button();
            btn_voltar = new Button();
            SuspendLayout();
            // 
            // tbx_nome
            // 
            tbx_nome.Location = new Point(118, 110);
            tbx_nome.Name = "tbx_nome";
            tbx_nome.Size = new Size(183, 23);
            tbx_nome.TabIndex = 0;
            // 
            // tbx_preco
            // 
            tbx_preco.Location = new Point(118, 187);
            tbx_preco.Name = "tbx_preco";
            tbx_preco.Size = new Size(77, 23);
            tbx_preco.TabIndex = 1;
            // 
            // tbx_quantidade
            // 
            tbx_quantidade.Location = new Point(118, 273);
            tbx_quantidade.Name = "tbx_quantidade";
            tbx_quantidade.Size = new Size(77, 23);
            tbx_quantidade.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(118, 92);
            label1.Name = "label1";
            label1.Size = new Size(40, 15);
            label1.TabIndex = 3;
            label1.Text = "Nome";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(118, 169);
            label2.Name = "label2";
            label2.Size = new Size(37, 15);
            label2.TabIndex = 4;
            label2.Text = "Preço";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(118, 255);
            label3.Name = "label3";
            label3.Size = new Size(69, 15);
            label3.TabIndex = 5;
            label3.Text = "Quantidade";
            // 
            // btn_cadastrar
            // 
            btn_cadastrar.Location = new Point(118, 353);
            btn_cadastrar.Name = "btn_cadastrar";
            btn_cadastrar.Size = new Size(87, 25);
            btn_cadastrar.TabIndex = 6;
            btn_cadastrar.Text = "Cadastrar";
            btn_cadastrar.UseVisualStyleBackColor = true;
            btn_cadastrar.Click += btn_cadastrar_Click;
            // 
            // btn_voltar
            // 
            btn_voltar.Location = new Point(312, 402);
            btn_voltar.Name = "btn_voltar";
            btn_voltar.Size = new Size(75, 23);
            btn_voltar.TabIndex = 7;
            btn_voltar.Text = "Voltar";
            btn_voltar.UseVisualStyleBackColor = true;
            btn_voltar.Click += btn_voltar_Click;
            // 
            // CadastrarProduto
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(410, 450);
            Controls.Add(btn_voltar);
            Controls.Add(btn_cadastrar);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(tbx_quantidade);
            Controls.Add(tbx_preco);
            Controls.Add(tbx_nome);
            Name = "CadastrarProduto";
            Text = "CadastrarProduto";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox tbx_nome;
        private TextBox tbx_preco;
        private TextBox tbx_quantidade;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button btn_cadastrar;
        private Button btn_voltar;
    }
}