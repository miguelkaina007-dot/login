using MySql.Data.MySqlClient;
using static login.Modelo;
using static login.DB;
using static login.Cripto;

namespace login
{
    internal class Repositorio
    {
        public class UsuarioRepositorio
        {
            public void Inserir(Usuario usuario)
            {
                using (var conn = Conexao.GetConnection())
                {
                    conn.Open();

                    // ✅ nomes iguais ao banco
                    string sql = "INSERT INTO Usuario (login, senha) VALUES (@Login, @Senha)";

                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Login", usuario.Login);
                        cmd.Parameters.AddWithValue("@Senha", HashHelper.Gerarhash(usuario.Senha));

                        try
                        {
                            cmd.ExecuteNonQuery();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                    }
                }
            }

            public Usuario ObterPorLoginESenha(string login, string senha)
            {
                using (var conn = Conexao.GetConnection())
                {
                    conn.Open();
                    string sql = @"SELECT Id, Login
FROM Usuario
WHERE Login = @Login AND Senha = @Senha";
                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Login", login);
                        cmd.Parameters.AddWithValue("@Senha", HashHelper.Gerarhash(senha));
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new Usuario
                                {
                                    Id = Convert.ToInt32(reader["id"]),

                                    Login = reader["login"].ToString()

                                };
                            }
                        }
                    }

                }

                return null;

            }
        }
    }
}
