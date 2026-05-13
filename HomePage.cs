using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjetoLinguagem2026_1
{
    public partial class HomePage : Form
    {
        private Form formAtivo = null;
        public HomePage()
        {
            InitializeComponent();
        }

        private void AbrirTela(Form formTela)
        {
            /*AQUI VALIDAMOS SE EXISTE ALGUM FORM, PRA FECHAR E ABRIR O NOVO*/
            if (formAtivo != null) 
            {
                formAtivo.Close();
            }
            formAtivo = formTela;
            /*AQUI FORÇAMOS O FORM SER UM CONTENT*/
            formTela.TopLevel = false; 
            formTela.Dock = DockStyle.Fill;
            formTela.FormBorderStyle = FormBorderStyle.None;

            /*AQUI FAZEMOS O CONTROLE DO FORMPANEL EM TELA, LIMPAMOS O ATUAL E DEPOIS ADICIONAMOS O NOVO*/
            formPanel.Controls.Clear(); 
            formPanel.Controls.Add(formTela);
            formPanel.Tag = formTela;

            /*AQUI FAZEMOS O FORMTELA ABRIR O FORM NOVO CLICADO NO MENU*/
            formTela.BringToFront();
            formTela.Show(); 
        }
            private void button1_Click(object sender, EventArgs e)
        {
            AbrirTela(new Clientes());
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //AbrirTela(new CadastroCliente());
            CadastroCliente cc = new CadastroCliente();
            cc.InserirCliente(this.Name);

        }
    }
}
