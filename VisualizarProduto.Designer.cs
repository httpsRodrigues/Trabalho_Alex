namespace Gerenciador_de_Estoque
{
    partial class VisualizarProduto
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
            dgv_visualizarProdutos = new DataGridView();
            btn_incrementar = new Button();
            btn_decrementar = new Button();
            btn_voltar = new Button();
            tbx_estoque = new TextBox();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgv_visualizarProdutos).BeginInit();
            SuspendLayout();
            // 
            // dgv_visualizarProdutos
            // 
            dgv_visualizarProdutos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_visualizarProdutos.Location = new Point(12, 12);
            dgv_visualizarProdutos.Name = "dgv_visualizarProdutos";
            dgv_visualizarProdutos.Size = new Size(528, 335);
            dgv_visualizarProdutos.TabIndex = 0;
            // 
            // btn_incrementar
            // 
            btn_incrementar.Location = new Point(119, 466);
            btn_incrementar.Name = "btn_incrementar";
            btn_incrementar.Size = new Size(93, 30);
            btn_incrementar.TabIndex = 1;
            btn_incrementar.Text = "Adicionar";
            btn_incrementar.UseVisualStyleBackColor = true;
            btn_incrementar.Click += btn_incrementar_Click;
            // 
            // btn_decrementar
            // 
            btn_decrementar.Location = new Point(228, 466);
            btn_decrementar.Name = "btn_decrementar";
            btn_decrementar.Size = new Size(103, 30);
            btn_decrementar.TabIndex = 2;
            btn_decrementar.Text = "Decrementar";
            btn_decrementar.UseVisualStyleBackColor = true;
            btn_decrementar.Click += btn_decrementar_Click_1;
            // 
            // btn_voltar
            // 
            btn_voltar.Location = new Point(450, 505);
            btn_voltar.Name = "btn_voltar";
            btn_voltar.Size = new Size(75, 23);
            btn_voltar.TabIndex = 3;
            btn_voltar.Text = "Voltar";
            btn_voltar.UseVisualStyleBackColor = true;
            btn_voltar.Click += btn_voltar_Click;
            // 
            // tbx_estoque
            // 
            tbx_estoque.Location = new Point(175, 428);
            tbx_estoque.Name = "tbx_estoque";
            tbx_estoque.Size = new Size(116, 23);
            tbx_estoque.TabIndex = 4;
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(50, 360);
            label1.Name = "label1";
            label1.Size = new Size(466, 65);
            label1.TabIndex = 5;
            label1.Text = "Selecione um produto e digite a quantidade para adicionar/remover do estoque";
            // 
            // VisualizarProduto
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(557, 555);
            Controls.Add(label1);
            Controls.Add(tbx_estoque);
            Controls.Add(btn_voltar);
            Controls.Add(btn_decrementar);
            Controls.Add(btn_incrementar);
            Controls.Add(dgv_visualizarProdutos);
            Name = "VisualizarProduto";
            Text = "VisualizarProduto";
            ((System.ComponentModel.ISupportInitialize)dgv_visualizarProdutos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgv_visualizarProdutos;
        private Button btn_incrementar;
        private Button btn_decrementar;
        private Button btn_voltar;
        private TextBox tbx_estoque;
        private Label label1;
    }
}