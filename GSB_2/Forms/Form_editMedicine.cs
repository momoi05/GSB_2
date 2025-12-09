using GSB_2.DAO;
using GSB_2.Models;
using Microsoft.VisualBasic.ApplicationServices;

namespace GSB_2.Forms
{
    public partial class Form_editMedicine : Form
    {
        private int UserId { get; set; }
        private int idMed; // variable qui garde l'ID

        public Form_editMedicine()
        {
            InitializeComponent();
        }

        public Form_editMedicine(int id, int userId)
        {
            InitializeComponent();
            idMed = id;
            this.UserId = userId;
        }

        //Affecte les valeurs dans les champs 
        private void Form_editMedicine_Load_1(object sender, EventArgs e)
        {
            MedicineDAO medicineDAO = new MedicineDAO();
            Medicine medicineEdit = medicineDAO.GetMedicineById(idMed);

            textBoxName.Text = medicineEdit.Name;
            textBoxMolecule.Text = medicineEdit.Molecule;
            textBoxDosage.Text = medicineEdit.Dosage.ToString();
            textBoxDescription.Text = medicineEdit.Description;
        }

        //Ajout d'un médicament
        private void valider_Click(object sender, EventArgs e)
        {
            var medicine = new Medicine();
            medicine.UserId = UserId;
            medicine.MedicineId = idMed;
            medicine.Name = this.textBoxName.Text;
            medicine.Molecule = this.textBoxMolecule.Text;
            medicine.Dosage = Int32.Parse(this.textBoxDosage.Text);
            medicine.Description = this.textBoxDescription.Text;

            MedicineDAO medicineDAO = new MedicineDAO();
            bool medicienedit = medicineDAO.UpdateMedicine(medicine);

            if (medicienedit == true)
            {
                MessageBox.Show("Medicament modifier avec succès");
                this.Close();
                Form_Labo formLabo = new Form_Labo(UserId);
                formLabo.Show();
            }
            else
            {

                MessageBox.Show("xxx");
            }

        }

        //Suppression d'un médicaments
        private void delete_Click(object sender, EventArgs e)
        {
            MedicineDAO medicineDAO = new MedicineDAO();
            bool medicinedelete = medicineDAO.DeleteMedicine(idMed);

            if (medicinedelete == true)
            {
                MessageBox.Show("Médicament supprimer avec succès");
                this.Close();
                Form_Labo formLabo = new Form_Labo(UserId);
                formLabo.Show();
            }
        }

        //Bouton retour
        private void back_Click(object sender, EventArgs e)
        {
            this.Close();
            Form_Labo formLabo = new Form_Labo(UserId);
            formLabo.Show();
        }
    }
}
