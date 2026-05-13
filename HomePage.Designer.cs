namespace ProjetoLinguagem2026_1
{
    partial class HomePage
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HomePage));
            formPanel = new Panel();
            btnClientes = new Button();
            btnCatalogo = new Button();
            SuspendLayout();
            // 
            // formPanel
            // 
            formPanel.Location = new Point(0, 71);
            formPanel.Name = "formPanel";
            formPanel.Size = new Size(800, 379);
            formPanel.TabIndex = 1;
            // 
            // btnClientes
            // 
            btnClientes.Image = (Image)resources.GetObject("btnClientes.Image");
            btnClientes.ImageAlign = ContentAlignment.TopCenter;
            btnClientes.Location = new Point(35, 8);
            btnClientes.Name = "btnClientes";
            btnClientes.Size = new Size(90, 57);
            btnClientes.TabIndex = 2;
            btnClientes.Text = "Clientes";
            btnClientes.TextAlign = ContentAlignment.BottomCenter;
            btnClientes.UseVisualStyleBackColor = true;
            btnClientes.Click += button1_Click;
            // 
            // btnCatalogo
            // 
            btnCatalogo.Image = Properties.Resources.watching_a_movie;
            btnCatalogo.ImageAlign = ContentAlignment.TopCenter;
            btnCatalogo.Location = new Point(173, 10);
            btnCatalogo.Name = "btnCatalogo";
            btnCatalogo.Size = new Size(75, 55);
            btnCatalogo.TabIndex = 3;
            btnCatalogo.Text = "Catálogo";
            btnCatalogo.TextAlign = ContentAlignment.BottomCenter;
            btnCatalogo.UseVisualStyleBackColor = true;
            btnCatalogo.Click += button2_Click;
            // 
            // HomePage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnCatalogo);
            Controls.Add(btnClientes);
            Controls.Add(formPanel);
            Name = "HomePage";
            Text = "HomePage";
            ResumeLayout(false);
        }

        #endregion
        private Panel formPanel;
        private Button btnClientes;
        private Button btnCatalogo;
    }
}