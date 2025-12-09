using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GSB_2.Models;
using MySql.Data.MySqlClient;

namespace GSB_2.DAO
{
    public class UserDAO
    {
        private readonly Database db = new Database();

        public User? Login(string email, string password)
        {
            using (var connection = db.GetConnection())
            {
                int id;
                string name;
                string firstname;
                bool role;

                try
                {
                    //Crer la commande SQL et set le SQL avec les paramètre
                    connection.Open();
                    MySqlCommand myCommand = new MySqlCommand();
                    myCommand.Connection = connection;
                    myCommand.CommandText = @"SELECT * FROM users WHERE email= @email AND password= @password";
                    myCommand.Parameters.AddWithValue("email", email);
                    myCommand.Parameters.AddWithValue("password", password);

                    //execute la commande et lis les résultats.
                    using var myReader = myCommand.ExecuteReader();
                    {
                        if (myReader.Read())
                        {
                            id = myReader.GetInt32("id_users");
                            name = myReader.GetString("name");
                            firstname = myReader.GetString("firstname");
                            role = myReader.GetBoolean("role");
                        }
                        else
                        {
                            return null;
                        }
                    }
                    connection.Close();
                    User user = new User(id, name, firstname, role);
                    return user;

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                    return null;
                }
            }
        }

        // Récupération d'un user via son id
        public User? GetUserById(int id)
        {
            using (var connection = db.GetConnection())
            {
                string name;
                string firstname;
                bool role;

                try
                {
                    //Crer la commande SQL et set le SQL avec les paramètre
                    connection.Open();
                    MySqlCommand myCommand = new MySqlCommand();
                    myCommand.Connection = connection;
                    myCommand.CommandText = @"SELECT * FROM users WHERE id_users = @id";
                    myCommand.Parameters.AddWithValue("id", id);

                    //execute la commande et lis les résultats.
                    using var myReader = myCommand.ExecuteReader();
                    {
                        if (myReader.Read())
                        {
                            id = myReader.GetInt32("id_users");
                            name = myReader.GetString("name");
                            firstname = myReader.GetString("firstname");
                        }
                        else
                        {
                            return null;
                        }
                    }
                    connection.Close();
                    User patient = new User(id, name, firstname);
                    return patient;

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                    return null;
                }
            }
        }

    }
}
