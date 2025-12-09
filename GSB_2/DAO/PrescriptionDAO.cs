using System.Xml;
using GSB_2.Models;
using MySql.Data.MySqlClient;

namespace GSB_2.DAO
{
    public class PrescriptionDAO
    {
        private readonly Database db = new Database();

        //Récupération de tous les ordonnaces
        public List<Prescription>? GetAllPrescription()
        {
            List<Prescription> listPrescription = [];

            using (var connection = db.GetConnection())
            {
                try
                {
                    //Crer la commande SQL et set le SQL avec les paramètre
                    connection.Open();
                    MySqlCommand myCommand = new MySqlCommand();
                    myCommand.Connection = connection;
                    myCommand.CommandText = @"SELECT CONCAT(patients.name, ' ' ,patients.firstname) AS Patient,
                                            CONCAT(users.name, ' ' ,users.firstname) AS Medecin,
                                            medicine.name, 
                                            prescription.validity,
                                            prescription.id_prescription,
                                            liaison.quantity FROM prescription 
                                            JOIN users ON users.id_users = prescription.id_users
                                            JOIN patients ON patients.id_patients = prescription.id_patients
                                            JOIN liaison ON liaison.id_prescription = prescription.id_prescription
                                            JOIN medicine ON medicine.id_medicine = liaison.id_medicine";

                    //execute la commande et lis les résultats.
                    using var myReader = myCommand.ExecuteReader();
                    {
                        while (myReader.Read())
                        {
                            Prescription prescription = new Prescription(
                                myReader.GetInt32("id_prescription"),
                                myReader.GetDateTime("validity"),
                                myReader.GetString("Patient"),
                                myReader.GetString("Medecin"),
                                myReader.GetString("name"),
                                myReader.GetInt32("quantity")
                                );
                            listPrescription.Add(prescription);
                        }
                    }
                    return listPrescription;

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                    return null;
                }
            }
        }

        //Récupération d'un ordonnance via son id
        public Prescription? GetPrescriptionById(int id)
        {
            using (var connection = db.GetConnection())
            {
                int prescriptionId, quantity, userId, patientId;
                string nameUser, nameMedicine, namePatient;
                DateTime validity;

                try
                {
                    //Crer la commande SQL et set le SQL avec les paramètre
                    connection.Open();
                    MySqlCommand myCommand = new MySqlCommand();
                    myCommand.Connection = connection;
                    myCommand.CommandText = @"SELECT CONCAT(patients.name, ' ' ,patients.firstname) AS Patient,
                                            CONCAT(users.name, ' ' ,users.firstname) AS Medecin,
                                            medicine.name, 
                                            medicine.molecule, 
                                            prescription.validity, 
                                            prescription.id_prescription,
                                            prescription.id_users,
                                            prescription.id_patients,
                                            liaison.quantity  FROM `prescription` 
                                            JOIN users ON users.id_users = prescription.id_users
                                            JOIN patients ON patients.id_patients = prescription.id_patients
                                            JOIN liaison ON liaison.id_prescription = prescription.id_prescription
                                            JOIN medicine ON medicine.id_medicine = liaison.id_medicine
                                            WHERE prescription.id_prescription= @id";
                    myCommand.Parameters.AddWithValue("id", id);

                    //execute la commande et lis les résultats.
                    using var myReader = myCommand.ExecuteReader();
                    {
                        if (myReader.Read())
                        {
                            prescriptionId = myReader.GetInt32("id_prescription");
                            userId = myReader.GetInt32("id_users");
                            patientId = myReader.GetInt32("id_patients");
                            validity = myReader.GetDateTime("validity");
                            namePatient = myReader.GetString("Patient");

                            nameUser = myReader.GetString("Medecin");

                            nameMedicine = myReader.GetString("name");
                            quantity = myReader.GetInt32("quantity");
                        }
                        else
                        {
                            return null;
                        }
                    }
                    connection.Close();
                    Prescription prescription = new Prescription(prescriptionId, patientId, userId, validity, nameUser, namePatient, nameMedicine, quantity);
                    return prescription;

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                    return null;
                }
            }
        }

        //Ajout d'un ordonnance en base
        public bool InsertPrescription(Prescription prescription, List<Liaison> liaisons)
        {
            using (var connection = db.GetConnection())
            {
                try
                {
                    connection.Open();

                    // 1️⃣ Insertion prescription
                    string sql = @"INSERT INTO prescription (id_users, id_patients, validity)
                           VALUES (@idUsers, @idPatients, @Validity)";

                    MySqlCommand cmd = new MySqlCommand(sql, connection);
                    cmd.Parameters.AddWithValue("@idUsers", prescription.UserId);
                    cmd.Parameters.AddWithValue("@idPatients", prescription.PatientId);
                    cmd.Parameters.AddWithValue("@Validity", prescription.Validity);

                    cmd.ExecuteNonQuery();

                    // Récupérer l’ID auto incrémenté
                    int newId = (int)cmd.LastInsertedId;

                    // 2️⃣ Insertion liaison
                    string sqlLiaison = @"INSERT INTO liaison (id_prescription, id_medicine, quantity)
                                  VALUES (@idPrescription, @idMedicine, @qty)";

                    foreach (var l in liaisons)
                    {
                        MySqlCommand cmd2 = new MySqlCommand(sqlLiaison, connection);
                        cmd2.Parameters.AddWithValue("@idPrescription", newId);
                        cmd2.Parameters.AddWithValue("@idMedicine", l.MedicineId);
                        cmd2.Parameters.AddWithValue("@qty", l.Quantity);

                        cmd2.ExecuteNonQuery();
                    }

                    return true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                    return false;
                }
            }
        }

        //Suppression d'un ordonnance
        public bool DeletePrescription(int prescriptionId)
        {
            using (var connection = db.GetConnection())
            {
                try
                {
                    //Crer la commande SQL et set le SQL avec les paramètre
                    connection.Open();
                    MySqlCommand myCommand = new MySqlCommand();
                    myCommand.Connection = connection;
                    myCommand.CommandText = @"DELETE FROM prescriptions WHERE id_prescriptions = @id";
                    myCommand.Parameters.AddWithValue("@id", prescriptionId);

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

        //Recherche d'un ordonnance
        public List<Prescription>? SearchPrescription(string searchText)
        {
            List<Prescription> listPrescription = [];

            using (var connection = db.GetConnection())
            {
                try
                {
                    //Crer la commande SQL et set le SQL avec les paramètre
                    connection.Open();
                    MySqlCommand myCommand = new MySqlCommand();
                    myCommand.Connection = connection;
                    myCommand.CommandText = @"SELECT CONCAT(patients.name, ' ' ,patients.firstname) AS Patient,
                                            CONCAT(users.name, ' ' ,users.firstname) AS Medecin,
                                            medicine.name, 
                                            prescription.validity, 
                                            prescription.id_prescription,
                                            liaison.quantity  FROM `prescription` 
                                            JOIN users ON users.id_users = prescription.id_users
                                            JOIN patients ON patients.id_patients = prescription.id_patients
                                            JOIN liaison ON liaison.id_prescription = prescription.id_prescription
                                            JOIN medicine ON medicine.id_medicine = liaison.id_medicine
                                            WHERE prescription.id_patients LIKE @searchText OR
                                                  CONCAT(patients.name, ' ' ,patients.firstname) LIKE @searchText OR 
                                                  CONCAT(users.name, ' ' ,users.firstname) LIKE @searchText OR 
                                                  medicine.name LIKE @searchText OR
                                                  medicine.molecule LIKE @searchText";
                    myCommand.Parameters.AddWithValue("@searchText", "%" + searchText + "%");

                    //execute la commande et lis les résultats.
                    using var myReader = myCommand.ExecuteReader();
                    {
                        while (myReader.Read())
                        {
                            Prescription prescription = new Prescription(
                              myReader.GetInt32("id_prescription"),
                              myReader.GetDateTime("validity"),
                              myReader.GetString("Patient"),
                              myReader.GetString("Medecin"),
                              myReader.GetString("name"),
                              myReader.GetInt32("quantity")
                              );
                            listPrescription.Add(prescription);
                        }
                    }
                    return listPrescription;

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                    return null;
                }
            }
        }

        //Récupère les quantités des médicament en focntion de l'ordonnance
        public List<Liaison> GetMedicinesByPrescriptionId(int id)
        {
            List<Liaison> list = new List<Liaison>();

            using (var connection = db.GetConnection())
            {
                connection.Open();

                MySqlCommand cmd = new MySqlCommand();
                cmd.Connection = connection;

                cmd.CommandText = @"
                                    SELECT 
                                    medicine.id_medicine,
                                    medicine.name,
                                    medicine.molecule,
                                    liaison.quantity
                                    FROM liaison
                                    JOIN medicine ON medicine.id_medicine = liaison.id_medicine
                                    WHERE liaison.id_prescription = @id";

                cmd.Parameters.AddWithValue("@id", id);

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var item = new Liaison
                        {
                            MedicineId = reader.GetInt32("id_medicine"),
                            Quantity = reader.GetInt32("quantity")
                        };

                        list.Add(item);
                    }
                }
            }
            return list;
        }
    }
}
