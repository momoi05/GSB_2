using GSB_2.Models;
using MySql.Data.MySqlClient;

namespace GSB_2.DAO
{
    public class PatientDAO
    {
        private readonly Database db = new Database();

        public Patient? GetPatientById(string id)
        {
            using (var connection = db.GetConnection())
            {
                int patientId, userId, age ;
                string name, firstname;
                bool gender;

                try
                {
                    //Crer la commande SQL et set le SQL avec les paramètre
                    connection.Open();
                    MySqlCommand myCommand = new MySqlCommand();
                    myCommand.Connection = connection;
                    myCommand.CommandText = @"SELECT * FROM patients WHERE id_patient= @id";
                    myCommand.Parameters.AddWithValue("id", id);

                    //execute la commande et lis les résultats.
                    using var myReader = myCommand.ExecuteReader();
                    {
                        if (myReader.Read())
                        {
                            patientId = myReader.GetInt32("id_patient");
                            userId = myReader.GetInt32("id_user");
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

        //public List<Patient>? GetAllPatient()
        //{
        //    using (var connection = db.GetConnection())
        //    {
        //        int patientId, userId, age ;
        //        string name, firstname;
        //        bool gender;

        //        try
        //        {
        //            //Crer la commande SQL et set le SQL avec les paramètre
        //            connection.Open();
        //            MySqlCommand myCommand = new MySqlCommand();
        //            myCommand.Connection = connection;
        //            myCommand.CommandText = @"SELECT * FROM patients";

        //            //execute la commande et lis les résultats.
        //            using var myReader = myCommand.ExecuteReader();
        //            {
        //                if (myReader.Read())
        //                {
        //                    patientId = myReader.GetInt32("id_patient");
        //                    userId = myReader.GetInt32("id_user");
        //                    name = myReader.GetString("name");
        //                    firstname = myReader.GetString("firstname");
        //                    age = myReader.GetInt32("age");
        //                    gender = myReader.GetBoolean("gender");
        //                }
        //                else
        //                {
        //                    return null;
        //                }
        //            }
        //            connection.Close();
        //            List<Patient> patient = new List<Patient>(patientId, userId, name, firstname, age, gender);
        //            return patient;

        //        }
        //        catch (Exception ex)
        //        {
        //            MessageBox.Show(ex.ToString());
        //            return null;
        //        }
        //    }
        //}
    }
}
