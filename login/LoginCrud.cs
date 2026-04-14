using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static login.DB;
using static login.Modelo;

namespace login
{
    public class LoginCrud
    {
        // Inserir usuário
        public void Inserir(Usuario u)
        {
            using (var con = Conexao.GetConnection())
            {
                con.Open();
                string sql = "INSERT INTO usuario (login, senha) VALUES (@login, @senha)";
                using (MySqlCommand cmd = new MySqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@login", u.Login);
                    cmd.Parameters.AddWithValue("@senha", u.Senha);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Obter todos os usuários
        public List<Usuario> ObterTodos()
        {
            var lista = new List<Usuario>();
            using (var con = Conexao.GetConnection())
            {
                con.Open();
                string sql = "SELECT login FROM usuario";
                using (MySqlCommand cmd = new MySqlCommand(sql, con))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new Usuario
                        {
                            Login = reader.GetString("login")
                        });
                    }
                }
            }
            return lista;
        }

        // Obter apenas o usuário que fez login
        public Usuario? ObterPorLogin(string login)
        {
            using (var con = Conexao.GetConnection())
            {
                con.Open();
                string sql = "SELECT login FROM usuario WHERE login = @login LIMIT 1";
                using (MySqlCommand cmd = new MySqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@login", login);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Usuario
                            {
                                Login = reader.GetString("login")
                            };
                        }
                    }
                }
            }

            return null; // agora não dá erro
        }
    }
}