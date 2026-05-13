namespace ProjetoLinguagem2026_1
{
    partial class Clientes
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
            dgvListaPessoas = new DataGridView();
            btnInserir = new Button();
            btnDeletar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvListaPessoas).BeginInit();
            SuspendLayout();
            // 
            // dgvListaPessoas
            // 
            dgvListaPessoas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvListaPessoas.Location = new Point(0, 33);
            dgvListaPessoas.Name = "dgvListaPessoas";
            dgvListaPessoas.Size = new Size(800, 417);
            dgvListaPessoas.TabIndex = 0;
            // 
            // btnInserir
            // 
            btnInserir.Location = new Point(554, 4);
            btnInserir.Name = "btnInserir";
            btnInserir.Size = new Size(101, 23);
            btnInserir.TabIndex = 1;
            btnInserir.Text = "Inserir Cliente";
            btnInserir.UseVisualStyleBackColor = true;
            btnInserir.Click += btnInserir_Click;
            // 
            // btnDeletar
            // 
            btnDeletar.BackColor = Color.Red;
            btnDeletar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDeletar.ForeColor = Color.White;
            btnDeletar.Location = new Point(661, 4);
            btnDeletar.Name = "btnDeletar";
            btnDeletar.Size = new Size(127, 23);
            btnDeletar.TabIndex = 2;
            btnDeletar.Text = "Deletar Selecionado";
            btnDeletar.UseVisualStyleBackColor = false;
            btnDeletar.Click += btnDeletar_Click;
            // 
            // Clientes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnDeletar);
            Controls.Add(btnInserir);
            Controls.Add(dgvListaPessoas);
            Name = "Clientes";
            Text = "Clientes";
            ((System.ComponentModel.ISupportInitialize)dgvListaPessoas).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvListaPessoas;
        private Button btnInserir;
        private Button btnDeletar;
    }
}