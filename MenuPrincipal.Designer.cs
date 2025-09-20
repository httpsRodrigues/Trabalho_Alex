namespace Gerenciador_de_Estoque
{
    partial class MenuPrincipal
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btn_cadastrar = new Button();
            btn_visualizar = new Button();
            btn_sair = new Button();
            SuspendLayout();
            // 
            // btn_cadastrar
            // 
            btn_cadastrar.Location = new Point(65, 116);
            btn_cadastrar.Name = "btn_cadastrar";
            btn_cadastrar.Size = new Size(152, 23);
            btn_cadastrar.TabIndex = 0;
            btn_cadastrar.Text = "Cadastrar Produto";
            btn_cadastrar.UseVisualStyleBackColor = true;
            btn_cadastrar.Click += btn_cadastrar_Click;
            // 
            // btn_visualizar
            // 
            btn_visualizar.Location = new Point(65, 209);
            btn_visualizar.Name = "btn_visualizar";
            btn_visualizar.Size = new Size(152, 23);
            btn_visualizar.TabIndex = 1;
            btn_visualizar.Text = "Visualizar Produtos";
            btn_visualizar.UseVisualStyleBackColor = true;
            btn_visualizar.Click += btn_visualizar_Click;
            // 
            // btn_sair
            // 
            btn_sair.Location = new Point(103, 319);
            btn_sair.Name = "btn_sair";
            btn_sair.Size = new Size(75, 23);
            btn_sair.TabIndex = 2;
            btn_sair.Text = "Sair";
            btn_sair.UseVisualStyleBackColor = true;
            btn_sair.Click += btn_sair_Click;
            // 
            // MenuPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(309, 450);
            Controls.Add(btn_sair);
            Controls.Add(btn_visualizar);
            Controls.Add(btn_cadastrar);
            Name = "MenuPrincipal";
            Text = "Menu Principal";
            ResumeLayout(false);
        }

        #endregion

        private Button btn_cadastrar;
        private Button btn_visualizar;
        private Button btn_sair;
    }
}
