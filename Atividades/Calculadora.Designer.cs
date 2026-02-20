namespace Atividades
{
    partial class Calculadora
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
            txtNumero1 = new TextBox();
            txtNumero2 = new TextBox();
            lblResultado = new Label();
            label2 = new Label();
            cbbCalculadores = new ComboBox();
            btnCalcular = new Button();
            btnVoltar = new Button();
            btnLimpar = new Button();
            btnLojaVirtual = new Button();
            SuspendLayout();
            // 
            // txtNumero1
            // 
            txtNumero1.Font = new Font("Consolas", 11.25F, FontStyle.Bold);
            txtNumero1.Location = new Point(60, 93);
            txtNumero1.Name = "txtNumero1";
            txtNumero1.Size = new Size(100, 25);
            txtNumero1.TabIndex = 0;
            // 
            // txtNumero2
            // 
            txtNumero2.Font = new Font("Consolas", 11.25F, FontStyle.Bold);
            txtNumero2.Location = new Point(182, 93);
            txtNumero2.Name = "txtNumero2";
            txtNumero2.Size = new Size(100, 25);
            txtNumero2.TabIndex = 1;
            // 
            // lblResultado
            // 
            lblResultado.AutoSize = true;
            lblResultado.Font = new Font("Consolas", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblResultado.Location = new Point(164, 140);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(16, 18);
            lblResultado.TabIndex = 3;
            lblResultado.Text = "=";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Consolas", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(99, 34);
            label2.Name = "label2";
            label2.Size = new Size(144, 18);
            label2.TabIndex = 4;
            label2.Text = "Minha Calculadora";
            // 
            // cbbCalculadores
            // 
            cbbCalculadores.Font = new Font("Consolas", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cbbCalculadores.FormattingEnabled = true;
            cbbCalculadores.Items.AddRange(new object[] { "Somar", "Subtração", "Multiplicação", "Divisão" });
            cbbCalculadores.Location = new Point(111, 173);
            cbbCalculadores.Name = "cbbCalculadores";
            cbbCalculadores.Size = new Size(121, 26);
            cbbCalculadores.TabIndex = 8;
            // 
            // btnCalcular
            // 
            btnCalcular.Font = new Font("Consolas", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCalcular.Location = new Point(85, 212);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(81, 27);
            btnCalcular.TabIndex = 9;
            btnCalcular.Text = "Calcular";
            btnCalcular.UseVisualStyleBackColor = true;
            btnCalcular.Click += btnCalcular_Click;
            // 
            // btnVoltar
            // 
            btnVoltar.Font = new Font("Consolas", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVoltar.Location = new Point(275, 270);
            btnVoltar.Name = "btnVoltar";
            btnVoltar.Size = new Size(75, 27);
            btnVoltar.TabIndex = 11;
            btnVoltar.Text = "Voltar";
            btnVoltar.UseVisualStyleBackColor = true;
            btnVoltar.Click += btnVoltar_Click;
            // 
            // btnLimpar
            // 
            btnLimpar.Font = new Font("Consolas", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLimpar.Location = new Point(199, 212);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(79, 27);
            btnLimpar.TabIndex = 12;
            btnLimpar.Text = "Limpar";
            btnLimpar.UseVisualStyleBackColor = true;
            btnLimpar.Click += btnLimpar_Click;
            // 
            // btnLojaVirtual
            // 
            btnLojaVirtual.Font = new Font("Consolas", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLojaVirtual.Location = new Point(12, 270);
            btnLojaVirtual.Name = "btnLojaVirtual";
            btnLojaVirtual.Size = new Size(75, 27);
            btnLojaVirtual.TabIndex = 13;
            btnLojaVirtual.Text = "Loja Virtual";
            btnLojaVirtual.UseVisualStyleBackColor = true;
            btnLojaVirtual.Click += btnLojaVirtual_Click;
            // 
            // Calculadora
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(362, 309);
            Controls.Add(btnLojaVirtual);
            Controls.Add(btnLimpar);
            Controls.Add(btnVoltar);
            Controls.Add(btnCalcular);
            Controls.Add(cbbCalculadores);
            Controls.Add(label2);
            Controls.Add(lblResultado);
            Controls.Add(txtNumero2);
            Controls.Add(txtNumero1);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Calculadora";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Calculadora";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNumero1;
        private TextBox txtNumero2;
        private Label lblResultado;
        private Label label2;
        private ComboBox cbbCalculadores;
        private Button btnCalcular;
        private Button btnVoltar;
        private Button btnLimpar;
        private Button btnLojaVirtual;
    }
}