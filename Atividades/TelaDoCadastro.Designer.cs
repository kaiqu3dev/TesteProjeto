namespace Atividades
{
    partial class TelaDoCadastro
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
            components = new System.ComponentModel.Container();
            lblNome = new Label();
            lblIdade = new Label();
            lblEmail = new Label();
            lblSenha = new Label();
            lbleCivil = new Label();
            lvlEndereco = new Label();
            lblTelefone = new Label();
            txtNome = new TextBox();
            txtIdade = new TextBox();
            txtEmail = new TextBox();
            txtSenha = new TextBox();
            txtEndereco = new TextBox();
            btnConfirmar = new Button();
            btnLimpar = new Button();
            btnCancelar = new Button();
            mskTelefone = new MaskedTextBox();
            cbbeCivil = new ComboBox();
            errorProvider1 = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // lblNome
            // 
            lblNome.AutoSize = true;
            lblNome.Font = new Font("Consolas", 11.25F, FontStyle.Bold);
            lblNome.Location = new Point(32, 29);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(40, 18);
            lblNome.TabIndex = 0;
            lblNome.Text = "Nome";
            // 
            // lblIdade
            // 
            lblIdade.AutoSize = true;
            lblIdade.Font = new Font("Consolas", 11.25F, FontStyle.Bold);
            lblIdade.Location = new Point(217, 29);
            lblIdade.Name = "lblIdade";
            lblIdade.Size = new Size(48, 18);
            lblIdade.TabIndex = 1;
            lblIdade.Text = "Idade";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Consolas", 11.25F, FontStyle.Bold);
            lblEmail.Location = new Point(32, 98);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(48, 18);
            lblEmail.TabIndex = 2;
            lblEmail.Text = "Email";
            // 
            // lblSenha
            // 
            lblSenha.AutoSize = true;
            lblSenha.Font = new Font("Consolas", 11.25F, FontStyle.Bold);
            lblSenha.Location = new Point(303, 98);
            lblSenha.Name = "lblSenha";
            lblSenha.Size = new Size(48, 18);
            lblSenha.TabIndex = 3;
            lblSenha.Text = "Senha";
            // 
            // lbleCivil
            // 
            lbleCivil.AutoSize = true;
            lbleCivil.Font = new Font("Consolas", 11.25F, FontStyle.Bold);
            lbleCivil.Location = new Point(303, 182);
            lbleCivil.Name = "lbleCivil";
            lbleCivil.Size = new Size(104, 18);
            lbleCivil.TabIndex = 4;
            lbleCivil.Text = "Estado Civil";
            // 
            // lvlEndereco
            // 
            lvlEndereco.AutoSize = true;
            lvlEndereco.Font = new Font("Consolas", 11.25F, FontStyle.Bold);
            lvlEndereco.Location = new Point(32, 182);
            lvlEndereco.Name = "lvlEndereco";
            lvlEndereco.Size = new Size(72, 18);
            lvlEndereco.TabIndex = 5;
            lvlEndereco.Text = "Endereço";
            // 
            // lblTelefone
            // 
            lblTelefone.AutoSize = true;
            lblTelefone.Font = new Font("Consolas", 11.25F, FontStyle.Bold);
            lblTelefone.Location = new Point(320, 29);
            lblTelefone.Name = "lblTelefone";
            lblTelefone.Size = new Size(72, 18);
            lblTelefone.TabIndex = 6;
            lblTelefone.Text = "Telefone";
            // 
            // txtNome
            // 
            txtNome.Location = new Point(32, 54);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(171, 23);
            txtNome.TabIndex = 7;
            txtNome.Validating += txtNome_Validating;
            // 
            // txtIdade
            // 
            txtIdade.Location = new Point(217, 54);
            txtIdade.Name = "txtIdade";
            txtIdade.Size = new Size(70, 23);
            txtIdade.TabIndex = 8;
            txtIdade.Validating += txtIdade_Validating;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(32, 128);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(244, 23);
            txtEmail.TabIndex = 9;
            txtEmail.Validating += txtEmail_Validating;
            // 
            // txtSenha
            // 
            txtSenha.Location = new Point(303, 128);
            txtSenha.Name = "txtSenha";
            txtSenha.Size = new Size(134, 23);
            txtSenha.TabIndex = 10;
            txtSenha.UseSystemPasswordChar = true;
            txtSenha.Validating += txtSenha_Validating;
            // 
            // txtEndereco
            // 
            txtEndereco.Location = new Point(32, 213);
            txtEndereco.Name = "txtEndereco";
            txtEndereco.Size = new Size(244, 23);
            txtEndereco.TabIndex = 11;
            txtEndereco.Validating += txtEndereco_Validating;
            // 
            // btnConfirmar
            // 
            btnConfirmar.Font = new Font("Lucida Sans Unicode", 9.75F, FontStyle.Bold);
            btnConfirmar.Location = new Point(32, 279);
            btnConfirmar.Name = "btnConfirmar";
            btnConfirmar.Size = new Size(89, 30);
            btnConfirmar.TabIndex = 14;
            btnConfirmar.Text = "Confirmar";
            btnConfirmar.UseVisualStyleBackColor = true;
            btnConfirmar.Click += btnConfirmar_Click;
            // 
            // btnLimpar
            // 
            btnLimpar.Font = new Font("Lucida Sans Unicode", 9.75F, FontStyle.Bold);
            btnLimpar.Location = new Point(181, 279);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(84, 30);
            btnLimpar.TabIndex = 15;
            btnLimpar.Text = "Limpar";
            btnLimpar.UseVisualStyleBackColor = true;
            btnLimpar.Click += btnLimpar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.CausesValidation = false;
            btnCancelar.Font = new Font("Lucida Sans Unicode", 9.75F, FontStyle.Bold);
            btnCancelar.Location = new Point(341, 279);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(83, 30);
            btnCancelar.TabIndex = 16;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // mskTelefone
            // 
            mskTelefone.Location = new Point(303, 54);
            mskTelefone.Mask = "(00)0 0000-0000";
            mskTelefone.Name = "mskTelefone";
            mskTelefone.Size = new Size(134, 23);
            mskTelefone.TabIndex = 17;
            mskTelefone.Validating += mskTelefone_Validating;
            // 
            // cbbeCivil
            // 
            cbbeCivil.FormattingEnabled = true;
            cbbeCivil.Items.AddRange(new object[] { "Solteiro", "Casado", "Viuvo", "Divorciado", "Noivado" });
            cbbeCivil.Location = new Point(303, 213);
            cbbeCivil.Name = "cbbeCivil";
            cbbeCivil.Size = new Size(121, 23);
            cbbeCivil.TabIndex = 18;
            cbbeCivil.Validating += cbbeCivil_Validating;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // TelaDoCadastro
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(469, 326);
            Controls.Add(cbbeCivil);
            Controls.Add(mskTelefone);
            Controls.Add(btnCancelar);
            Controls.Add(btnLimpar);
            Controls.Add(btnConfirmar);
            Controls.Add(txtEndereco);
            Controls.Add(txtSenha);
            Controls.Add(txtEmail);
            Controls.Add(txtIdade);
            Controls.Add(txtNome);
            Controls.Add(lblTelefone);
            Controls.Add(lvlEndereco);
            Controls.Add(lbleCivil);
            Controls.Add(lblSenha);
            Controls.Add(lblEmail);
            Controls.Add(lblIdade);
            Controls.Add(lblNome);
            MaximizeBox = false;
            Name = "TelaDoCadastro";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "TelaDoCadastro";
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNome;
        private Label lblIdade;
        private Label lblEmail;
        private Label lblSenha;
        private Label lbleCivil;
        private Label lvlEndereco;
        private Label lblTelefone;
        private TextBox txtNome;
        private TextBox txtIdade;
        private TextBox txtEmail;
        private TextBox txtSenha;
        private TextBox txtEndereco;
        private Button btnConfirmar;
        private Button btnLimpar;
        private Button btnCancelar;
        private MaskedTextBox mskTelefone;
        private ComboBox cbbeCivil;
        private ErrorProvider errorProvider1;
    }
}