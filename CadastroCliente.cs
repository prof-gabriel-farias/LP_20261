using ProjetoLinguagem2026_1.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjetoLinguagem2026_1
{
    public partial class CadastroCliente : Form
    {
        public CadastroCliente()
        {
            InitializeComponent();
        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            Pessoa p = new Pessoa();
            p.Nome = txbNome.Text;
            p.Endereco = txbEndereco.Text;
            p.CPF = txbCPF.Text;
            p.Matricula = "";
            p.Email = "";
            MessageBox.Show (p.insertPessoa(p));
        }

        public string InserirCliente(string tela)
        {
            string todosOsDados = txbCPF.Text + " - "
                + txbNome.Text + " - " + dtNascimento.Text + " - " +
                txbEndereco.Text + " - " + cbPlano.Text;
            
            todosOsDados += " Hora do registro:" + tela;

            MessageBox.Show("FUI CHAMADO DA TELA " + tela);

            return todosOsDados;
        }
    }
}
