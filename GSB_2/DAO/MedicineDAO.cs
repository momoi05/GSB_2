using GSB_2.Models;
using MySql.Data.MySqlClient;

namespace GSB_2.DAO
{
    public class MedicineDAO
    {
        private readonly Database db = new Database();

        //Récupération de tous les médicaments
        public List<Medicine>? GetAllMedicine()
        {
            List<Medicine> listMedicine = [];

            using (var connection = db.GetConnection())
            {


                try
                {
                    //Crer la commande SQL et set le SQL avec les paramètre
                    connection.Open();
                    MySqlCommand myCommand = new MySqlCommand();
                    myCommand.Connection = connection;
                    myCommand.CommandText = @"SELECT *, molecule.id, molecule.nom FROM medicine 
                                            JOIN medicament_molecule 
                                                ON medicament_molecule.id_medicine = medicine.id_medicine
                                            JOIN molecule 
                                                ON molecule.id = medicament_molecule.molecule_id ";

                    //execute la commande et lis les résultats.
                    using var myReader = myCommand.ExecuteReader();
                    {
                        while (myReader.Read())
                        {
                            Medicine medicine = new Medicine(
                                myReader.GetInt32("id_medicine"),
                                myReader.GetInt32("id_users"),
                                myReader.GetString("name"),
                                myReader.GetInt32("dosage"),
                                myReader.GetString("description"),
                                myReader.GetString("nom")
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

        //Récupération d'un médicament via son id
        public Medicine? GetMedicineById(int id)
        {
            using (var connection = db.GetConnection())
            {
                int medicineId, userId, dosage;
                string name, description, molecule;

                try
                {
                    //Crer la commande SQL et set le SQL avec les paramètre
                    connection.Open();
                    MySqlCommand myCommand = new MySqlCommand();
                    myCommand.Connection = connection;
                    myCommand.CommandText = @"SELECT *, molecule.id, molecule.nom FROM medicine 
                                            JOIN medicament_molecule 
                                                ON medicament_molecule.id_medicine = medicine.id_medicine
                                            JOIN molecule 
                                                ON molecule.id = medicament_molecule.molecule_id   
                                                WHERE id_medicine= @id";
                    myCommand.Parameters.AddWithValue("id", id);

                    //execute la commande et lis les résultats.
                    using var myReader = myCommand.ExecuteReader();
                    {
                        if (myReader.Read())
                        {
                            medicineId = myReader.GetInt32("id_medicine");
                            name = myReader.GetString("name");
                            description = myReader.GetString("description");
                            molecule = myReader.GetString("nom");
                            dosage = myReader.GetInt32("dosage");
                        }
                        else
                        {
                            return null;
                        }
                    }
                    connection.Close();
                    Medicine medicine = new Medicine(medicineId, name, dosage, description, molecule);
                    return medicine;

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                    return null;
                }
            }
        }

        //Ajout d'un médicament en base
        public bool InsertMedicine(Medicine medicine)
        {
            using (var connection = db.GetConnection())
            {
                try
                {
                    //Crer la commande SQL et set le SQL avec les paramètre
                    connection.Open();
                    MySqlCommand myCommand = new MySqlCommand();
                    myCommand.Connection = connection;
                    myCommand.CommandText = @"INSERT INTO medicine (id_users, name, molecule, dosage, description)
                                            VALUES (@idUsers, @name, @molecule, @dosage, @description)";
                    myCommand.Parameters.AddWithValue("@idUsers", medicine.UserId);
                    myCommand.Parameters.AddWithValue("@name", medicine.Name);
                    myCommand.Parameters.AddWithValue("@molecule", medicine.Molecule);
                    myCommand.Parameters.AddWithValue("@dosage", medicine.Dosage);
                    myCommand.Parameters.AddWithValue("@description", medicine.Description);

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

        //Suppression d'un médicament
        public bool DeleteMedicine(int medicineId)
        {
            using (var connection = db.GetConnection())
            {
                try
                {
                    //Crer la commande SQL et set le SQL avec les paramètre
                    connection.Open();
                    MySqlCommand myCommand = new MySqlCommand();
                    myCommand.Connection = connection;
                    myCommand.CommandText = @"DELETE FROM medicine WHERE id_medicine = @id";
                    myCommand.Parameters.AddWithValue("@id", medicineId);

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

        //Mise à jour d'un médicament
        public bool UpdateMedicine(Medicine medicine)
        {
            using (var connection = db.GetConnection())
            {
                try
                {
                    //Crer la commande SQL et set le SQL avec les paramètre
                    connection.Open();
                    MySqlCommand myCommand = new MySqlCommand();
                    myCommand.Connection = connection;
                    myCommand.CommandText = @"Update medicine SET id_users = @idUsers,
                                            name = @Name,
                                            molecule = @Molecule,
                                            dosage = @Dosage,
                                            description = @Description
                                            WHERE id_medicine = @idMedicine";
                    myCommand.Parameters.AddWithValue("@idUsers", medicine.UserId);
                    myCommand.Parameters.AddWithValue("@Name", medicine.Name);
                    myCommand.Parameters.AddWithValue("@Molecule", medicine.Molecule);
                    myCommand.Parameters.AddWithValue("@Dosage", medicine.Dosage);
                    myCommand.Parameters.AddWithValue("@Description", medicine.Description);
                    myCommand.Parameters.AddWithValue("@idMedicine", medicine.MedicineId);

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

        //Recherche d'un médicament
        public List<Medicine>? SearchMedicine(string searchText)
        {
            List<Medicine> listMedicine = [];

            using (var connection = db.GetConnection())
            {
                try
                {
                    //Crer la commande SQL et set le SQL avec les paramètre
                    connection.Open();
                    MySqlCommand myCommand = new MySqlCommand();
                    myCommand.Connection = connection;
                    myCommand.CommandText = @"SELECT * FROM medicine 
                                              WHERE name LIKE @searchText OR molecule LIKE @searchText";
                    myCommand.Parameters.AddWithValue("@searchText", "%" + searchText + "%");

                    //execute la commande et lis les résultats.
                    using var myReader = myCommand.ExecuteReader();
                    {
                        while (myReader.Read())
                        {
                            Medicine medicine = new Medicine(
                             myReader.GetInt32("id_medicine"),
                                myReader.GetInt32("id_users"),
                                myReader.GetString("name"),
                                myReader.GetInt32("dosage"),
                                myReader.GetString("description"),
                                myReader.GetString("molecule")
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

        //Récupération de l'id d'un médicament via son nom
        public int GetMedicineIdByName(string name)
        {
            using (var connection = db.GetConnection())
            {
                connection.Open();
                string sql = "SELECT id_medicine FROM medicine WHERE name LIKE @name LIMIT 1";
                MySqlCommand cmd = new MySqlCommand(sql, connection);
                cmd.Parameters.AddWithValue("@name", "%" + name + "%");

                object result = cmd.ExecuteScalar();
                return result != null ? Convert.ToInt32(result) : 0;
            }
        }

    }
}
