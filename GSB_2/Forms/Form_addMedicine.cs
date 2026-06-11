using GSB_2.DAO;
using GSB_2.Models;

namespace GSB_2.Forms
{
    public partial class Form_addMedicine : Form
    {

        private int UserId { get; set; }
        private List<Molecule> selectedMolecules = new List<Molecule>();

        public Form_addMedicine()
        {
            InitializeComponent();
        }

        public Form_addMedicine(int userId)
        {
            InitializeComponent();
            SetupMoleculeDropdown();
            comboBox_molecule.SelectedIndexChanged += comboBox_molecule_SelectedIndexChanged;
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
            //medicine.Molecule = this.textBoxMolecule.Text;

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


        //Dropdown des molecules
        private void SetupMoleculeDropdown()
        {
            comboBox_molecule.Items.Clear();

            MoleculeDAO moleculeDAO = new MoleculeDAO();
            List<Molecule> molecules = moleculeDAO.GetAllMolecule();

            comboBox_molecule.Items.AddRange(molecules.ToArray());

            comboBox_molecule.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void comboBox_molecule_SelectedIndexChanged(object sender, EventArgs e)
        {
            Molecule selected = (Molecule)comboBox_molecule.SelectedItem;

            if (selected == null)
                return;

            // éviter doublons
            if (!selectedMolecules.Any(m => m.MoleculeId == selected.MoleculeId))
            {
                selectedMolecules.Add(selected);
                RefreshMoleculeList();
            }
        }

        private void RefreshMoleculeList()
        {
            listBox_molecules.Items.Clear();

            foreach (Molecule m in selectedMolecules)
            {
                listBox_molecules.Items.Add(m.Nom);
            }
        }

    }
}
