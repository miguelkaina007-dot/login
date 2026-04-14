using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace login
{
    public partial class Exibir : Form
    {
        private string loginAtual;

        public Exibir(string login)
        {
            InitializeComponent();
            loginAtual = login; // guarda o login que entrou
        }

        private void Exibir_Load(object sender, EventArgs e)
        {
            CarregarGrid(); // carrega apenas o usuário logado
        }

        private void CarregarGrid()
        {
            var repo = new LoginCrud();
            var usuario = repo.ObterPorLogin(loginAtual); // pega só o usuário logado

            if (usuario != null)
            {
                dgvLogin.DataSource = new[] { new { Login = usuario.Login } }.ToList();
            }
            else
            {
                dgvLogin.DataSource = null; // limpa caso não encontre
            }
        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            Form1 login = new Form1();
            login.Show();
            this.Close();
        }
    }
}