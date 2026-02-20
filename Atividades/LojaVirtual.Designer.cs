namespace Atividades
{
    partial class LojaVirtual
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
            lblLanche = new Label();
            txtLanche = new TextBox();
            ccbCebola = new CheckBox();
            ccbBacon = new CheckBox();
            ccbCheddar = new CheckBox();
            ccbPicles = new CheckBox();
            btnAdicionar = new Button();
            btnVoltar = new Button();
            btnLimpar = new Button();
            SuspendLayout();
            // 
            // lblLanche
            // 
            lblLanche.AutoSize = true;
            lblLanche.Font = new Font("Consolas", 11.25F, FontStyle.Bold);
            lblLanche.Location = new Point(118, 29);
            lblLanche.Name = "lblLanche";
            lblLanche.Size = new Size(144, 18);
            lblLanche.TabIndex = 0;
            lblLanche.Text = "Digite seu lanche";
            // 
            // txtLanche
            // 
            txtLanche.Font = new Font("Consolas", 11.25F, FontStyle.Bold);
            txtLanche.Location = new Point(105, 72);
            txtLanche.Name = "txtLanche";
            txtLanche.Size = new Size(171, 25);
            txtLanche.TabIndex = 1;
            // 
            // ccbCebola
            // 
            ccbCebola.AutoSize = true;
            ccbCebola.Font = new Font("Consolas", 11.25F, FontStyle.Italic);
            ccbCebola.Location = new Point(136, 119);
            ccbCebola.Name = "ccbCebola";
            ccbCebola.Size = new Size(75, 22);
            ccbCebola.TabIndex = 2;
            ccbCebola.Text = "Cebola";
            ccbCebola.UseVisualStyleBackColor = true;
            // 
            // ccbBacon
            // 
            ccbBacon.AutoSize = true;
            ccbBacon.Font = new Font("Consolas", 11.25F, FontStyle.Italic);
            ccbBacon.Location = new Point(136, 144);
            ccbBacon.Name = "ccbBacon";
            ccbBacon.Size = new Size(67, 22);
            ccbBacon.TabIndex = 3;
            ccbBacon.Text = "Bacon";
            ccbBacon.UseVisualStyleBackColor = true;
            // 
            // ccbCheddar
            // 
            ccbCheddar.AutoSize = true;
            ccbCheddar.Font = new Font("Consolas", 11.25F, FontStyle.Italic);
            ccbCheddar.Location = new Point(136, 169);
            ccbCheddar.Name = "ccbCheddar";
            ccbCheddar.Size = new Size(83, 22);
            ccbCheddar.TabIndex = 4;
            ccbCheddar.Text = "Cheddar";
            ccbCheddar.UseVisualStyleBackColor = true;
            // 
            // ccbPicles
            // 
            ccbPicles.AutoSize = true;
            ccbPicles.Font = new Font("Consolas", 11.25F, FontStyle.Italic);
            ccbPicles.Location = new Point(136, 194);
            ccbPicles.Name = "ccbPicles";
            ccbPicles.Size = new Size(75, 22);
            ccbPicles.TabIndex = 5;
            ccbPicles.Text = "Picles";
            ccbPicles.UseVisualStyleBackColor = true;
            // 
            // btnAdicionar
            // 
            btnAdicionar.Font = new Font("Consolas", 11.25F, FontStyle.Bold);
            btnAdicionar.Location = new Point(96, 222);
            btnAdicionar.Name = "btnAdicionar";
            btnAdicionar.Size = new Size(99, 27);
            btnAdicionar.TabIndex = 6;
            btnAdicionar.Text = "Adicionar";
            btnAdicionar.UseVisualStyleBackColor = true;
            btnAdicionar.Click += btnAdicionar_Click;
            // 
            // btnVoltar
            // 
            btnVoltar.Font = new Font("Consolas", 11.25F, FontStyle.Bold);
            btnVoltar.Location = new Point(293, 265);
            btnVoltar.Name = "btnVoltar";
            btnVoltar.Size = new Size(75, 26);
            btnVoltar.TabIndex = 7;
            btnVoltar.Text = "Voltar";
            btnVoltar.UseVisualStyleBackColor = true;
            btnVoltar.Click += btnVoltar_Click;
            // 
            // btnLimpar
            // 
            btnLimpar.Font = new Font("Consolas", 11.25F, FontStyle.Bold);
            btnLimpar.Location = new Point(201, 222);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(84, 27);
            btnLimpar.TabIndex = 8;
            btnLimpar.Text = "Limpar";
            btnLimpar.UseVisualStyleBackColor = true;
            btnLimpar.Click += btnLimpar_Click;
            // 
            // LojaVirtual
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(380, 303);
            Controls.Add(btnLimpar);
            Controls.Add(btnVoltar);
            Controls.Add(btnAdicionar);
            Controls.Add(ccbPicles);
            Controls.Add(ccbCheddar);
            Controls.Add(ccbBacon);
            Controls.Add(ccbCebola);
            Controls.Add(txtLanche);
            Controls.Add(lblLanche);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "LojaVirtual";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "LojaVirtual";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblLanche;
        private TextBox txtLanche;
        private CheckBox ccbCebola;
        private CheckBox ccbBacon;
        private CheckBox ccbCheddar;
        private CheckBox ccbPicles;
        private Button btnAdicionar;
        private Button btnVoltar;
        private Button btnLimpar;
    }
}