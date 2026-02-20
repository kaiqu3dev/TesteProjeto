using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Atividades
{
    public partial class LojaVirtual : Form
    {
        public LojaVirtual()
        {
            InitializeComponent();
        }

        private void btnAdicionar_Click(object sender, EventArgs e)
        {
            string lanche = txtLanche.Text.Trim();

            if (string.IsNullOrEmpty(lanche))
            {
                MessageBox.Show("Porfavor digite o nome do lanche.");
                return;
            }
            List<string> adicionais = new List<string>();
            if (ccbCebola.Checked) adicionais.Add("Cebola");
            if (ccbBacon.Checked) adicionais.Add("Bacon");
            if (ccbCheddar.Checked) adicionais.Add("Cheddar");
            if (ccbPicles.Checked) adicionais.Add("picles");

            string pedido = $"Você pediu: {lanche}";

            if (adicionais.Count > 0)
            {
                pedido += "\nAdicionais: " + string.Join(",", adicionais);
            }
            MessageBox.Show(pedido, "Pedido", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            LimparCampos();
        }
        private void LimparCampos()
        {
            txtLanche.Clear();
            ccbBacon.Checked = false;
            ccbCebola.Checked = false;
            ccbCheddar.Checked = false;
            ccbPicles.Checked = false;

            txtLanche.Focus();
        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
