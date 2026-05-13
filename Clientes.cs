using ProjetoLinguagem2026_1.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.DirectoryServices;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjetoLinguagem2026_1
{
    public partial class Clientes : Form
    {
        Model.Pessoa p = new Model.Pessoa();
        public Clientes()
        {
            InitializeComponent();
            dgvListaPessoas.DataSource = p.getPessoas();
        }

        private void btnInserir_Click(object sender, EventArgs e)
        {
            CadastroCliente cli = new CadastroCliente();
            cli.ShowDialog();
            dgvListaPessoas.DataSource = p.getPessoas();
        }

        private void btnDeletar_Click(object sender, EventArgs e)
        {
           foreach (DataGridViewRow row in dgvListaPessoas.SelectedRows)
            {
                Pessoa p = new Pessoa();
                MessageBox.Show (
                    p.deletePessoa(Convert.ToInt32(row.Cells[0].Value)));

            }
            dgvListaPessoas.DataSource = p.getPessoas();
        }
    }
}
