using GSB_2.Models;
using MySql.Data.MySqlClient;

namespace GSB_2.DAO
{
    public class MoleculeDAO
    {
        private readonly Database db = new Database();

        //Récupération de tous les médicaments
        public List<Molecule>? GetAllMolecule()
        {
            List<Molecule> listMolecule = [];

            using (var connection = db.GetConnection())
            {
                try
                {
                    //Crer la commande SQL et set le SQL avec les paramètre
                    connection.Open();
                    MySqlCommand myCommand = new MySqlCommand();
                    myCommand.Connection = connection;
                    myCommand.CommandText = @"SELECT * FROM molecule";

                    //execute la commande et lis les résultats.
                    using var myReader = myCommand.ExecuteReader();
                    {
                        while (myReader.Read())
                        {
                            Molecule molecule = new Molecule(
                                myReader.GetInt32("id"),
                                myReader.GetString("nom")
                                );
                            listMolecule.Add(molecule);
                        }
                    }
                    return listMolecule;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                    return null;
                }
            }
        }

        //Récupération d'un médicament via son id
        public Molecule? GetMoleculeById(int id)
        {
            using (var connection = db.GetConnection())
            {
                int moleculeId;
                string name;

                try
                {
                    //Crer la commande SQL et set le SQL avec les paramètre
                    connection.Open();
                    MySqlCommand myCommand = new MySqlCommand();
                    myCommand.Connection = connection;
                    myCommand.CommandText = @"SELECT * FROM molecule WHERE id= @id";
                    myCommand.Parameters.AddWithValue("id", id);

                    //execute la commande et lis les résultats.
                    using var myReader = myCommand.ExecuteReader();
                    {
                        if (myReader.Read())
                        {
                            moleculeId = myReader.GetInt32("id");
                            name = myReader.GetString("nom");
                        }
                        else
                        {
                            return null;
                        }
                    }
                    connection.Close();
                    Molecule molecule = new Molecule(moleculeId, name);
                    return molecule;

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
