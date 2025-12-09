using GSB_2.DAO;
using GSB_2.Models;

namespace GSB_2.Forms
{
    public partial class Form_addMedicine : Form
    {

        private int UserId { get; set; }

        public Form_addMedicine()
        {
            InitializeComponent();
        }

        public Form_addMedicine(int userId)
        {
            InitializeComponent();
            this.UserId = userId;
        }

        //Ajout d'un patient
        private void valider_Click_1(object sender, EventArgs e)
        {
            var medicine = new Medicine();
            medicine.UserId = UserId;
            medicine.Name = this.textBoxName.Text;
            medicine.Dosage = Int32.Parse(this.textBoxDosage.Text);
            medicine.Description = this.textBoxDescription.Text;
            medicine.Molecule = this.textBoxMolecule.Text;

            MedicineDAO medicineDAO = new MedicineDAO();
            bool medicineadd = medicineDAO.InsertMedicine(medicine);

            if (medicineadd == true)
            {
                MessageBox.Show("Medicament ajouter avec succès");
                this.Close();
                Form_Labo formLabo = new Form_Labo(UserId);
                formLabo.Show();
            }
            else
            {
                MessageBox.Show("Impossible d'ajouter un medicament");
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
