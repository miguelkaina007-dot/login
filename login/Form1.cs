namespace login
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            txtSenha.UseSystemPasswordChar = true;
        }

        private void btnNovo_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLogin.Text) ||
                string.IsNullOrWhiteSpace(txtSenha.Text))
            {
                MessageBox.Show("Preencha login e senha!");
                return;
            }

            var repo = new Repositorio.UsuarioRepositorio();

            var usuario = new Modelo.Usuario
            {
                Login = txtLogin.Text,
                Senha = txtSenha.Text
            };

            repo.Inserir(usuario);

            MessageBox.Show("Usuário cadastrado com sucesso!");

            txtLogin.Clear();
            txtSenha.Clear();
            txtLogin.Focus();
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLogin.Text) ||
                string.IsNullOrWhiteSpace(txtSenha.Text))
            {
                MessageBox.Show("Preencha login e senha!");
                return;
            }

            var repo = new Repositorio.UsuarioRepositorio();

            var usuario = repo.ObterPorLoginESenha(
                txtLogin.Text,
                txtSenha.Text
            );
            if (usuario != null)
            {
                // Passa o login do usuário que entrou
                Exibir exibirForm = new Exibir(usuario.Login);
                exibirForm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Login ou senha inválidos!");
            }
        }
    }
}
