namespace Atividades
{
    public partial class FrmPagina_Inicial : Form
    {
        public FrmPagina_Inicial()
        {
            InitializeComponent();
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            string Usuario = txtLogin.Text;
            string Senha = txtSenha.Text;

            string[] linhas = File.ReadAllLines("usuarios.txt");

            foreach (string linha in linhas)
            {
                string[] dados = linha.Split(';');
                if (dados.Length >= 2)
                {
                    if (dados[0] == Usuario && dados[1] == Senha)
                    {
                        MessageBox.Show("Seja Bem-Vindo! " + Usuario);
                        Calculadora calcular = new Calculadora();
                        calcular.ShowDialog();
                        return;
                    }
                }
                /*if (Usuario == "admin" && Senha == "1234")
                {
                    MessageBox.Show("Seja Bem-Vindo! " + Usuario);
                    Calculadora calcular = new Calculadora();
                    calcular.ShowDialog();
                }*/
            }
               
                {
                    MessageBox.Show("Úsuario ou senha incorretos!",
                        "Atenção",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    txtLogin.Focus();
                    txtSenha.Text = "";

                }
            
        }
        private void btnCadastrar_Click_2(object sender, EventArgs e)
        {
            TelaDoCadastro cadastro = new TelaDoCadastro(this); 
            cadastro.ShowDialog();
        }

        private void txtLogin_Enter(object sender, EventArgs e)
        {
            txtLogin.BackColor = Color.LightYellow;
        }

        private void txtLogin_Leave(object sender, EventArgs e)
        {
            txtSenha.BackColor = Color.LightYellow;
        }

        private void txtLogin_KeyPress(object sender, KeyPressEventArgs e)
        {
            int tecla = (int)e.KeyChar;
            if(!char.IsLetterOrDigit(e.KeyChar) && tecla != 08 && tecla != 32 )
            {
                e.Handled = true;
                MessageBox.Show("Digite apenas letras ou números!!! ",
                    "Atenção",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }
    }
}
