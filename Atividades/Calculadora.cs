using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;

namespace Atividades
{
    public partial class Calculadora : Form
    {

        public Calculadora()
        {
            InitializeComponent();

        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            double numero1, numero2;
            string texto1 = txtNumero1.Text.Replace(",", ".");
            string texto2 = txtNumero2.Text.Replace(",", ".");
            if (double.TryParse(texto1, NumberStyles.Any, CultureInfo.InvariantCulture, out numero1) &&
                double.TryParse(texto2, NumberStyles.Any, CultureInfo.InvariantCulture, out numero2))
            {
                if (cbbCalculadores.SelectedIndex == 0)
                {
                    lblResultado.Text = (numero1 + numero2).ToString("F2");
                }
                else if (cbbCalculadores.SelectedIndex == 1)
                {
                    lblResultado.Text = (numero1 - numero2).ToString("F2");
                }
                else if (cbbCalculadores.SelectedIndex == 2)
                {
                    lblResultado.Text = (numero1 * numero2).ToString("F2");
                }
                else if (cbbCalculadores.SelectedIndex == 3)
                {
                    if (numero2 != 0)
                    {
                        lblResultado.Text = (numero1 / numero2).ToString("F2");
                    }
                    else
                    {
                        MessageBox.Show("Não é possivel dividir por 0, faça a divisão corretamente",
                            "Atenção",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                    }
                }
            }
            else
            {
                MessageBox.Show("Digite apenas números!",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private void btnLimpar_Click(object sender, EventArgs e)
        {
            LimparCampos();
        }
        private void LimparCampos()
        {
            txtNumero1.Clear();
            txtNumero2.Clear();
            lblResultado.Text = "";

            cbbCalculadores.SelectedIndex = -1;

            txtNumero1.Focus();
        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLojaVirtual_Click(object sender, EventArgs e)
        {
            LojaVirtual lojinha = new LojaVirtual();
            lojinha.ShowDialog();
        }
    }
}
