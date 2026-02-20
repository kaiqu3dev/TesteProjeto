namespace Atividades
{
    partial class FrmPagina_Inicial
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
            lblLogin = new Label();
            lblSenha = new Label();
            btnEntrar = new Button();
            btnCadastrar = new Button();
            button3 = new Button();
            txtLogin = new TextBox();
            txtSenha = new TextBox();
            btnSair = new Button();
            SuspendLayout();
            // 
            // lblLogin
            // 
            lblLogin.AutoSize = true;
            lblLogin.Font = new Font("Consolas", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLogin.Location = new Point(164, 36);
            lblLogin.Name = "lblLogin";
            lblLogin.Size = new Size(48, 18);
            lblLogin.TabIndex = 0;
            lblLogin.Text = "Login";
            // 
            // lblSenha
            // 
            lblSenha.AutoSize = true;
            lblSenha.Font = new Font("Consolas", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSenha.Location = new Point(164, 114);
            lblSenha.Name = "lblSenha";
            lblSenha.Size = new Size(48, 18);
            lblSenha.TabIndex = 1;
            lblSenha.Text = "Senha";
            // 
            // btnEntrar
            // 
            btnEntrar.Font = new Font("Consolas", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEntrar.Location = new Point(81, 183);
            btnEntrar.Name = "btnEntrar";
            btnEntrar.Size = new Size(100, 27);
            btnEntrar.TabIndex = 2;
            btnEntrar.Text = "Entrar";
            btnEntrar.UseVisualStyleBackColor = true;
            btnEntrar.Click += btnEntrar_Click;
            // 
            // btnCadastrar
            // 
            btnCadastrar.Font = new Font("Consolas", 11.25F, FontStyle.Bold);
            btnCadastrar.Location = new Point(204, 183);
            btnCadastrar.Name = "btnCadastrar";
            btnCadastrar.Size = new Size(100, 27);
            btnCadastrar.TabIndex = 3;
            btnCadastrar.Text = "Cadastrar";
            btnCadastrar.UseVisualStyleBackColor = true;
            btnCadastrar.Click += btnCadastrar_Click_2;
            // 
            // button3
            // 
            button3.Font = new Font("Consolas", 11.25F, FontStyle.Bold);
            button3.Location = new Point(81, 240);
            button3.Name = "button3";
            button3.Size = new Size(223, 27);
            button3.TabIndex = 4;
            button3.Text = "Esqueci minha senha";
            button3.UseVisualStyleBackColor = true;
            // 
            // txtLogin
            // 
            txtLogin.CharacterCasing = CharacterCasing.Lower;
            txtLogin.Location = new Point(58, 68);
            txtLogin.MaxLength = 50;
            txtLogin.Multiline = true;
            txtLogin.Name = "txtLogin";
            txtLogin.PlaceholderText = "Digite seu usuário, apenas letras ou números";
            txtLogin.Size = new Size(295, 27);
            txtLogin.TabIndex = 5;
            txtLogin.Enter += txtLogin_Enter;
            txtLogin.KeyPress += txtLogin_KeyPress;
            txtLogin.Leave += txtLogin_Leave;
            // 
            // txtSenha
            // 
            txtSenha.Location = new Point(115, 146);
            txtSenha.Name = "txtSenha";
            txtSenha.PlaceholderText = "Digite sua senha";
            txtSenha.Size = new Size(141, 27);
            txtSenha.TabIndex = 6;
            txtSenha.UseSystemPasswordChar = true;
            // 
            // btnSair
            // 
            btnSair.Font = new Font("Consolas", 11.25F, FontStyle.Bold);
            btnSair.Location = new Point(319, 328);
            btnSair.Name = "btnSair";
            btnSair.Size = new Size(79, 27);
            btnSair.TabIndex = 7;
            btnSair.Text = "Sair";
            btnSair.UseVisualStyleBackColor = true;
            // 
            // FrmPagina_Inicial
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.MenuBar;
            ClientSize = new Size(410, 367);
            Controls.Add(btnSair);
            Controls.Add(txtSenha);
            Controls.Add(txtLogin);
            Controls.Add(button3);
            Controls.Add(btnCadastrar);
            Controls.Add(btnEntrar);
            Controls.Add(lblSenha);
            Controls.Add(lblLogin);
            Font = new Font("Segoe UI Light", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmPagina_Inicial";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Restaurante";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblLogin;
        private Label lblSenha;
        private Button btnEntrar;
        private Button btnCadastrar;
        private Button button3;
        private TextBox txtLogin;
        private TextBox txtSenha;
        private Button btnSair;
    }
}
