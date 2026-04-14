using MySql.Data.MySqlClient;

namespace login
{
    public class DB
    {
        public class Conexao
        {
            private static string connectionString =
                "Server=localhost;Database=exemplologin;Uid=root;Pwd=;";

            public static MySqlConnection GetConnection()
            {
                return new MySqlConnection(connectionString);
            }
        }
    }
}