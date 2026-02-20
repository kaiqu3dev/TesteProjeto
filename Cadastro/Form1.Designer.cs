namespace Cadastro
{
    partial class frmCadastro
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
            lblNome = new Label();
            txtNome = new TextBox();
            txtIdade = new TextBox();
            lblIdade = new Label();
            txtEmail = new TextBox();
            lblEmail = new Label();
            txteCivil = new TextBox();
            lbleCivil = new Label();
            txtEndereco = new TextBox();
            lblEndereco = new Label();
            txtTelefone = new TextBox();
            lblTelefone = new Label();
            btnconfirmar = new Button();
            btnLimpar = new Button();
            btnCancelar = new Button();
            textBox1 = new TextBox();
            lblSenha = new Label();
            SuspendLayout();
            // 
            // lblNome
            // 
            lblNome.AutoSize = true;
            lblNome.Font = new Font("Consolas", 11.25F, FontStyle.Bold);
            lblNome.Location = new Point(24, 24);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(40, 18);
            lblNome.TabIndex = 0;
            lblNome.Text = "Nome";
            // 
            // txtNome
            // 
            txtNome.Font = new Font("Consolas", 11.25F);
            txtNome.Location = new Point(24, 45);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(275, 25);
            txtNome.TabIndex = 1;
            // 
            // txtIdade
            // 
            txtIdade.Font = new Font("Consolas", 11.25F);
            txtIdade.Location = new Point(324, 45);
            txtIdade.Name = "txtIdade";
            txtIdade.Size = new Size(100, 25);
            txtIdade.TabIndex = 3;
            // 
            // lblIdade
            // 
            lblIdade.AutoSize = true;
            lblIdade.Font = new Font("Consolas", 11.25F, FontStyle.Bold);
            lblIdade.Location = new Point(324, 24);
            lblIdade.Name = "lblIdade";
            lblIdade.Size = new Size(48, 18);
            lblIdade.TabIndex = 2;
            lblIdade.Text = "Idade";
            // 
            // txtEmail
            // 
            txtEmail.Font = new Font("Consolas", 11.25F);
            txtEmail.Location = new Point(24, 108);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(275, 25);
            txtEmail.TabIndex = 5;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Consolas", 11.25F, FontStyle.Bold);
            lblEmail.Location = new Point(24, 87);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(48, 18);
            lblEmail.TabIndex = 4;
            lblEmail.Text = "Email";
            // 
            // txteCivil
            // 
            txteCivil.Font = new Font("Consolas", 11.25F);
            txteCivil.Location = new Point(214, 180);
            txteCivil.Name = "txteCivil";
            txteCivil.Size = new Size(104, 25);
            txteCivil.TabIndex = 7;
            // 
            // lbleCivil
            // 
            lbleCivil.AutoSize = true;
            lbleCivil.Font = new Font("Consolas", 11.25F, FontStyle.Bold);
            lbleCivil.Location = new Point(214, 153);
            lbleCivil.Name = "lbleCivil";
            lbleCivil.Size = new Size(104, 18);
            lbleCivil.TabIndex = 6;
            lbleCivil.Text = "Estado Civil";
            // 
            // txtEndereco
            // 
            txtEndereco.Font = new Font("Consolas", 11.25F);
            txtEndereco.Location = new Point(24, 180);
            txtEndereco.Name = "txtEndereco";
            txtEndereco.Size = new Size(168, 25);
            txtEndereco.TabIndex = 9;
            // 
            // lblEndereco
            // 
            lblEndereco.AutoSize = true;
            lblEndereco.Font = new Font("Consolas", 11.25F, FontStyle.Bold);
            lblEndereco.Location = new Point(24, 153);
            lblEndereco.Name = "lblEndereco";
            lblEndereco.Size = new Size(72, 18);
            lblEndereco.TabIndex = 8;
            lblEndereco.Text = "Endereço";
            // 
            // txtTelefone
            // 
            txtTelefone.Font = new Font("Consolas", 11.25F);
            txtTelefone.Location = new Point(337, 180);
            txtTelefone.MaxLength = 11;
            txtTelefone.Name = "txtTelefone";
            txtTelefone.Size = new Size(101, 25);
            txtTelefone.TabIndex = 11;
            // 
            // lblTelefone
            // 
            lblTelefone.AutoSize = true;
            lblTelefone.Font = new Font("Consolas", 11.25F, FontStyle.Bold);
            lblTelefone.Location = new Point(337, 153);
            lblTelefone.Name = "lblTelefone";
            lblTelefone.Size = new Size(72, 18);
            lblTelefone.TabIndex = 10;
            lblTelefone.Text = "Telefone";
            // 
            // btnconfirmar
            // 
            btnconfirmar.Font = new Font("Consolas", 11.25F, FontStyle.Bold);
            btnconfirmar.Location = new Point(24, 240);
            btnconfirmar.Name = "btnconfirmar";
            btnconfirmar.Size = new Size(90, 26);
            btnconfirmar.TabIndex = 12;
            btnconfirmar.Text = "confirmar";
            btnconfirmar.UseVisualStyleBackColor = true;
            // 
            // btnLimpar
            // 
            btnLimpar.Font = new Font("Consolas", 11.25F, FontStyle.Bold);
            btnLimpar.Location = new Point(179, 240);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(75, 27);
            btnLimpar.TabIndex = 13;
            btnLimpar.Text = "Limpar";
            btnLimpar.UseVisualStyleBackColor = true;
            // 
            // btnCancelar
            // 
            btnCancelar.Font = new Font("Consolas", 11.25F, FontStyle.Bold);
            btnCancelar.Location = new Point(337, 240);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(80, 27);
            btnCancelar.TabIndex = 14;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Consolas", 11.25F);
            textBox1.Location = new Point(324, 108);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(100, 25);
            textBox1.TabIndex = 16;
            // 
            // lblSenha
            // 
            lblSenha.AutoSize = true;
            lblSenha.Font = new Font("Consolas", 11.25F, FontStyle.Bold);
            lblSenha.Location = new Point(324, 87);
            lblSenha.Name = "lblSenha";
            lblSenha.Size = new Size(48, 18);
            lblSenha.TabIndex = 15;
            lblSenha.Text = "Senha";
            // 
            // frmCadastro
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(457, 287);
            Controls.Add(textBox1);
            Controls.Add(lblSenha);
            Controls.Add(btnCancelar);
            Controls.Add(btnLimpar);
            Controls.Add(btnconfirmar);
            Controls.Add(txtTelefone);
            Controls.Add(lblTelefone);
            Controls.Add(txtEndereco);
            Controls.Add(lblEndereco);
            Controls.Add(txteCivil);
            Controls.Add(lbleCivil);
            Controls.Add(txtEmail);
            Controls.Add(lblEmail);
            Controls.Add(txtIdade);
            Controls.Add(lblIdade);
            Controls.Add(txtNome);
            Controls.Add(lblNome);
            Name = "frmCadastro";
            Text = "Cadastro";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNome;
        private TextBox txtNome;
        private TextBox txtIdade;
        private Label lblIdade;
        private TextBox txtEmail;
        private Label lblEmail;
        private TextBox txteCivil;
        private Label lbleCivil;
        private TextBox txtEndereco;
        private Label lblEndereco;
        private TextBox txtTelefone;
        private Label lblTelefone;
        private Button btnconfirmar;
        private Button btnLimpar;
        private Button btnCancelar;
        private TextBox textBox1;
        private Label lblSenha;
    }
}
