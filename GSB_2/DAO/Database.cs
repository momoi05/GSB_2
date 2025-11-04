using MySql.Data.MySqlClient;

namespace GSB_2.DAO
{
    public class Database
    {
        private readonly string myConnectionString = "server=localhost;port=3306;uid=root;pwd=root;database=GSB_2";
        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(myConnectionString);
        }
    }
}
