using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Atividades
{
    public partial class TelaDoCadastro : Form
    {
        private Form frmPagina_Inicial;
        public TelaDoCadastro(Form anterior)
        {
            InitializeComponent(); 
            btnCancelar.CausesValidation = false;
        }

        private void txtNome_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtNome, "Nome é obrigatório! ");
            }
            else
            {
                errorProvider1.SetError(txtNome, "");
            }
        }

        private void txtIdade_Validating(object sender, CancelEventArgs e)
        {
            if (!int.TryParse(txtIdade.Text, out int idade))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtIdade, "Idade inválida");
                return;
            }
            if (idade < 0)
            {
                e.Cancel = true;
                errorProvider1.SetError(txtIdade, "Idade não pode ser negativa.");
                return;
            }
            if(idade < 18)
            {
                errorProvider1.SetError(txtIdade, "Você é menor de idade, cuidado ao acessar nosso app.");

            }
            else
            {
                errorProvider1.SetError(txtIdade, "Você ja é maior de idade, aproveite nosso app.");
            }

        }

        private void mskTelefone_Validating(object sender, CancelEventArgs e)
        {
            if (!mskTelefone.MaskFull)
            {
                e.Cancel = true;
                errorProvider1.SetError(mskTelefone, "Telefone incompleto! ");
            }
            else
            {
                errorProvider1.SetError(mskTelefone, "");
            }
        }

        private void txtEmail_Validating(object sender, CancelEventArgs e)
        {
            string email = txtEmail.Text;
            if (string.IsNullOrWhiteSpace(email))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtEmail, "Email obrigatório.");
                return;
            }
            if (!System.Text.RegularExpressions.Regex.IsMatch(
                email,
                @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtEmail, "Digite o email corretamente");

            }
            else
            {
                errorProvider1.SetError(txtEmail, "");
            }
        }

        private void txtSenha_Validating(object sender, CancelEventArgs e)
        {
            string senha = txtSenha.Text;

            if (string.IsNullOrWhiteSpace(senha))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtSenha, "senha é obrigatória! ");
                return;
            }
            if (senha.Length < 6)
            {
                e.Cancel = true;
                errorProvider1.SetError(txtSenha, "Senha deve ter no mínimo 6 caracteres.");
                return;
            }
            if (!System.Text.RegularExpressions.Regex.IsMatch(senha, @"^(?=.*[A-Za-z])(?=.*\d).+$"))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtSenha, "Senha deve conter letras e números.");
            }
            else
            {
                errorProvider1.SetError(txtSenha, "");
            }
        }

        private void txtEndereco_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEndereco.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtEndereco, "Endereço é obrigatório. ");
            }
            else
            {
                errorProvider1.SetError(txtEndereco, "");
            }
        }

        private void cbbeCivil_Validating(object sender, CancelEventArgs e)
        {
            if (cbbeCivil.SelectedIndex == -1)
            {
                e.Cancel = true;
                errorProvider1.SetError(cbbeCivil, "Selecione o estado civil. ");
            }
            else
            {
                errorProvider1.SetError(cbbeCivil, "");
            }
        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            if (ValidateChildren())
            {
                string mensagem =
                    "DADOS CADASTRADOS: \n\n" +
                    "Nome: " + txtNome.Text + "\n" +
                    "Idade: " + txtIdade.Text + "\n" +
                    "Telefone: " + mskTelefone.Text + "\n" +
                    "Email: " + txtEmail.Text + "\n" +
                    "Senha:********"  + "\n" +
                    "Endereço: " + txtEndereco.Text + "\n" +
                    "Estado Civil: " + cbbeCivil.Text;
                

                StreamWriter sw = new StreamWriter("usuarios.txt", true);
                sw.WriteLine(txtNome.Text + ";" + txtSenha.Text);
                sw.Close();


                MessageBox.Show(mensagem, "Cadastrado com Sucesso!",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                frmPagina_Inicial?.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Corrija os campos inválidos!",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            LimparCampos();
        }
        private void LimparCampos()
        {
            txtNome.Clear();
            txtIdade.Clear();
            txtEmail.Clear();
            txtSenha.Clear();
            txtEndereco.Clear();
            mskTelefone.Clear();

            cbbeCivil.SelectedIndex = -1;

            errorProvider1.Clear();
            txtNome.Focus();
        }

        private void btnCancelar_Click(object sender, EventArgs e)

        {
            this.Close();
        }
    }
}
