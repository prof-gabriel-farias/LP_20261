namespace ProjetoLinguagem2026_1
{
    partial class CadastroCliente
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txbNome = new TextBox();
            txbCPF = new TextBox();
            txbEndereco = new TextBox();
            cbPlano = new ComboBox();
            dtNascimento = new DateTimePicker();
            btnConfirmar = new Button();
            btnCancelar = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(249, 36);
            label1.Name = "label1";
            label1.Size = new Size(40, 15);
            label1.TabIndex = 0;
            label1.Text = "Nome";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(249, 98);
            label2.Name = "label2";
            label2.Size = new Size(28, 15);
            label2.TabIndex = 1;
            label2.Text = "CPF";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(249, 153);
            label3.Name = "label3";
            label3.Size = new Size(114, 15);
            label3.TabIndex = 2;
            label3.Text = "Data de Nascimento";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(249, 211);
            label4.Name = "label4";
            label4.Size = new Size(56, 15);
            label4.TabIndex = 3;
            label4.Text = "Endereço";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(251, 320);
            label5.Name = "label5";
            label5.Size = new Size(37, 15);
            label5.TabIndex = 4;
            label5.Text = "Plano";
            // 
            // txbNome
            // 
            txbNome.Location = new Point(249, 54);
            txbNome.Name = "txbNome";
            txbNome.Size = new Size(121, 23);
            txbNome.TabIndex = 5;
            // 
            // txbCPF
            // 
            txbCPF.Location = new Point(249, 116);
            txbCPF.MaxLength = 14;
            txbCPF.Name = "txbCPF";
            txbCPF.Size = new Size(121, 23);
            txbCPF.TabIndex = 7;
            // 
            // txbEndereco
            // 
            txbEndereco.Location = new Point(254, 229);
            txbEndereco.Multiline = true;
            txbEndereco.Name = "txbEndereco";
            txbEndereco.Size = new Size(206, 76);
            txbEndereco.TabIndex = 8;
            // 
            // cbPlano
            // 
            cbPlano.FormattingEnabled = true;
            cbPlano.Items.AddRange(new object[] { "Básico", "Premium", "Premium Plus", "Ultra Mega Plus" });
            cbPlano.Location = new Point(254, 338);
            cbPlano.Name = "cbPlano";
            cbPlano.Size = new Size(121, 23);
            cbPlano.TabIndex = 9;
            // 
            // dtNascimento
            // 
            dtNascimento.Format = DateTimePickerFormat.Short;
            dtNascimento.Location = new Point(254, 173);
            dtNascimento.Name = "dtNascimento";
            dtNascimento.Size = new Size(116, 23);
            dtNascimento.TabIndex = 10;
            // 
            // btnConfirmar
            // 
            btnConfirmar.Location = new Point(249, 367);
            btnConfirmar.Name = "btnConfirmar";
            btnConfirmar.Size = new Size(75, 23);
            btnConfirmar.TabIndex = 11;
            btnConfirmar.Text = "Confirmar";
            btnConfirmar.UseVisualStyleBackColor = true;
            btnConfirmar.Click += btnConfirmar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(345, 367);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(75, 23);
            btnCancelar.TabIndex = 12;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // CadastroCliente
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnCancelar);
            Controls.Add(btnConfirmar);
            Controls.Add(dtNascimento);
            Controls.Add(cbPlano);
            Controls.Add(txbEndereco);
            Controls.Add(txbCPF);
            Controls.Add(txbNome);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "CadastroCliente";
            Text = "CadastroCliente";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txbNome;
        private TextBox txbD;
        private TextBox txbCPF;
        private TextBox txbEndereco;
        private ComboBox cbPlano;
        private DateTimePicker dtNascimento;
        private Button btnConfirmar;
        private Button btnCancelar;
    }
}