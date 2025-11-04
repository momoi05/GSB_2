using GSB_2.Models;
using MySql.Data.MySqlClient;

namespace GSB_2.DAO
{
    public class MedicineDAO
    {
        private readonly Database db = new Database();

        public List<Medicine>? GetAllMedicine()
        {
            List<Medicine> listMedicine = [];

            using (var connection = db.GetConnection())
            {
                int MedicineId, userId, dosage;
                string name, description, molecule;

                try
                {
                    //Crer la commande SQL et set le SQL avec les paramètre
                    connection.Open();
                    MySqlCommand myCommand = new MySqlCommand();
                    myCommand.Connection = connection;
                    myCommand.CommandText = @"SELECT * FROM medicine";

                    //execute la commande et lis les résultats.
                    using var myReader = myCommand.ExecuteReader();
                    {
                        while (myReader.Read())
                        {
                            Medicine medicine = new Medicine(
                                MedicineId = myReader.GetInt32("id_medicine"), 
                                userId = myReader.GetInt32("id_users"), 
                                name = myReader.GetString("name"),
                                dosage = myReader.GetInt32("dosage"),
                                description = myReader.GetString("description"),
                                molecule = myReader.GetString("molecule")
                                );
                            listMedicine.Add(medicine);
                        }
                    }
                    return listMedicine;

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                    return null;
                }
            }
        }
        //public Medicine? GetMedicineById(string id)
        //{
        //    using (var connection = db.GetConnection())
        //    {
        //        int medicineId, userId, dosage;
        //        string name, description, molecule;

        //        try
        //        {
        //            //Crer la commande SQL et set le SQL avec les paramètre
        //            connection.Open();
        //            MySqlCommand myCommand = new MySqlCommand();
        //            myCommand.Connection = connection;
        //            myCommand.CommandText = @"SELECT * FROM medicine WHERE id_medicine= @id";
        //            myCommand.Parameters.AddWithValue("id", id);

        //            //execute la commande et lis les résultats.
        //            using var myReader = myCommand.ExecuteReader();
        //            {
        //                if (myReader.Read())
        //                {
        //                    medicineId = myReader.GetInt32("id_medicine");
        //                    userId = myReader.GetInt32("id_user");
        //                    name = myReader.GetString("name");
        //                    description = myReader.GetString("description");
        //                    molecule = myReader.GetString("molecule");
        //                    dosage = myReader.GetInt32("dosage");
        //                }
        //                else
        //                {
        //                    return null;
        //                }
        //            }
        //            connection.Close();
        //            Medicine medicine = new Medicine(medicineId, userId, name, dosage, description, molecule);
        //            return medicine;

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
