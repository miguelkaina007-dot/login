using Org.BouncyCastle.Cms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using static login.Modelo;
using static login.DB;
using static login.Cripto;

namespace login
{
    internal class Repositorio
    {
        public class UsuarioRepositorio()
        {
            public void Inserir(Usuario usuario)
            {
                using (var conn = Conexao.GetConnection())
                {
                    conn.Open();

                    string sql = "INSERT INTO Usuarios (Login, senhaHash) VALUES (@Login, @Senha)";
                    
                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Login", usuario.Login);
                        cmd.Parameters.AddWithValue("@Senha", HashHelper.Gerarhash(usuario.SenhaHash));

                        cmd.ExecuteNonQuery();
                    }
                }
            }



            public Usuario ObterPorLoginESenha(string login, string senha)
            {
                using (var conn = Conexao.GetConnection())
                {
                    conn.Open();
                    string sql = @"SELECT Id, Login
FROM Usuarios
WHERE Login = @Login AND SenhaHash = @Senha";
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
                                    Id = reader.GetInt32("Id"),
                                    Login = reader.GetString("Login")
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

