using System.Globalization;

namespace ProjetoLinguagem2026_1
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
          }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string Usuario = "admin";
            string Senha = "123";

            if (txbLogin.Text == Usuario && txbSenha.Text == Senha)
            {
                HomePage hp = new HomePage();
                hp.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Usuário e/ou Senha inválidos");
            }
        }
    }
}


//private string connectionSTRING = "Server=localhost\\SQLEXPRESS;Database=SantaCruz;Integrated Security=True;Encrypt=No";
//private string connectionSTRING = "Server=localhost\\SQLEXPRESS;Database=SantaCruz;Uid=sa;Password=santacruz;Encrypt=No";

