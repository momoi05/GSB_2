using System.Xml.Linq;
using GSB_2.Models;
using MySql.Data.MySqlClient;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace GSB_2.DAO
{
    public class PatientDAO
    {
        private readonly Database db = new Database();

        //Récupération de tous les pateients
        public List<Patient>? GetAllPatient()
        {
            List<Patient> listPatient = [];

            using (var connection = db.GetConnection())
            {
                try
                {
                    //Crer la commande SQL et set le SQL avec les paramètre
                    connection.Open();
                    MySqlCommand myCommand = new MySqlCommand();
                    myCommand.Connection = connection;
                    myCommand.CommandText = @"SELECT * FROM patients";

                    //execute la commande et lis les résultats.
                    using var myReader = myCommand.ExecuteReader();
                    {
                        while (myReader.Read())
                        {
                            Patient patient = new Patient(
                            myReader.GetInt32("id_patients"),
                            myReader.GetInt32("id_users"),
                            myReader.GetString("name"),
                            myReader.GetString("firstname"),
                            myReader.GetInt32("age"),
                            myReader.GetBoolean("gender")
                                );
                            listPatient.Add(patient);
                        }
                    }
                    return listPatient;

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                    return null;
                }
            }
        }

        //Récupération d'un patient via son id
        public Patient? GetPatientById(int id)
        {
            using (var connection = db.GetConnection())
            {
                int patientId, userId, age;
                string name, firstname;
                bool gender;

                try
                {
                    //Crer la commande SQL et set le SQL avec les paramètre
                    connection.Open();
                    MySqlCommand myCommand = new MySqlCommand();
                    myCommand.Connection = connection;
                    myCommand.CommandText = @"SELECT * FROM patients WHERE id_patients = @id";
                    myCommand.Parameters.AddWithValue("id", id);

                    //execute la commande et lis les résultats.
                    using var myReader = myCommand.ExecuteReader();
                    {
                        if (myReader.Read())
                        {
                            patientId = myReader.GetInt32("id_patients");
                            userId = myReader.GetInt32("id_users");
                            name = myReader.GetString("name");
                            firstname = myReader.GetString("firstname");
                            age = myReader.GetInt32("age");
                            gender = myReader.GetBoolean("gender");
                        }
                        else
                        {
                            return null;
                        }
                    }
                    connection.Close();
                    Patient patient = new Patient(patientId, userId, name, firstname, age, gender);
                    return patient;

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                    return null;
                }
            }
        }

        //Ajout d'un patient en base
        public bool InsertPatient(Patient patient)
        {
            using (var connection = db.GetConnection())
            {
                try
                {
                    //Crer la commande SQL et set le SQL avec les paramètre
                    connection.Open();
                    MySqlCommand myCommand = new MySqlCommand();
                    myCommand.Connection = connection;
                    myCommand.CommandText = @"INSERT INTO patients (id_users, name, firstname, age, gender)
                                            VALUES (@idUsers, @name, @firstname, @age, @gender)";
                    myCommand.Parameters.AddWithValue("@idUsers", patient.UserId);
                    myCommand.Parameters.AddWithValue("@name", patient.Name);
                    myCommand.Parameters.AddWithValue("@firstname", patient.Firstname);
                    myCommand.Parameters.AddWithValue("@age", patient.Age);
                    myCommand.Parameters.AddWithValue("@gender", patient.Gender);

                    int rows = myCommand.ExecuteNonQuery();
                    return rows > 0; 

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                    return false;
                }
            }
        }

        //Suppression d'un patient
        public bool DeletePatient(int patientId)
        {
            using (var connection = db.GetConnection())
            {
                try
                {
                    //Crer la commande SQL et set le SQL avec les paramètre
                    connection.Open();
                    MySqlCommand myCommand = new MySqlCommand();
                    myCommand.Connection = connection;
                    myCommand.CommandText = @"DELETE FROM patients WHERE id_patients = @id";
                    myCommand.Parameters.AddWithValue("@id", patientId);

                    int rows = myCommand.ExecuteNonQuery();
                    return rows > 0; // renvoie true si une ligne a été supprimée

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                    return false;
                }
            }
        }

        //Mise à jour d'un patient
        public bool UpdatePatient(Patient patient)
        {
            using (var connection = db.GetConnection())
            {
                try
                {
                    //Crer la commande SQL et set le SQL avec les paramètre
                    connection.Open();
                    MySqlCommand myCommand = new MySqlCommand();
                    myCommand.Connection = connection;
                    myCommand.CommandText = @"Update patients SET id_users = @idUsers,
                                            name = @name,
                                            firstname = @firstname,
                                            age = @age,
                                            gender = @gender
                                            WHERE id_patients = @idPatients";
                    myCommand.Parameters.AddWithValue("@idUsers", patient.UserId);
                    myCommand.Parameters.AddWithValue("@name", patient.Name);
                    myCommand.Parameters.AddWithValue("@firstname", patient.Firstname);
                    myCommand.Parameters.AddWithValue("@age", patient.Age);
                    myCommand.Parameters.AddWithValue("@gender", patient.Gender);
                    myCommand.Parameters.AddWithValue("@idPatients", patient.PatientId);

                    int rows = myCommand.ExecuteNonQuery();
                    return rows > 0; // renvoie true si une ligne a été modifiée

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                    return false;
                }
            }
        }

        //Recherche d'un patient
        public List<Patient>? SearchPatient(string searchText)
        {
            List<Patient> listPatient = [];

            using (var connection = db.GetConnection())
            {
                try
                {
                    //Crer la commande SQL et set le SQL avec les paramètre
                    connection.Open();
                    MySqlCommand myCommand = new MySqlCommand();
                    myCommand.Connection = connection;
                    myCommand.CommandText = @"SELECT * FROM patients 
                                              WHERE name LIKE @searchText OR firstname LIKE @searchText";
                    myCommand.Parameters.AddWithValue("@searchText","%"+ searchText+"%");

                    //execute la commande et lis les résultats.
                    using var myReader = myCommand.ExecuteReader();
                    {
                        while (myReader.Read())
                        {
                            Patient patient = new Patient(
                            myReader.GetInt32("id_patients"),
                            myReader.GetInt32("id_users"),
                            myReader.GetString("name"),
                            myReader.GetString("firstname"),
                            myReader.GetInt32("age"),
                            myReader.GetBoolean("gender")
                                );
                            listPatient.Add(patient);
                        }
                    }
                    return listPatient;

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
