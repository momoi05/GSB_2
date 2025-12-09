using GSB_2.DAO;
using GSB_2.Models;

namespace GSB_2.Forms
{
    public partial class Form_Labo : Form
    {
        private int UserId { get; set; }

        public Form_Labo()
        {
            InitializeComponent();
        }

        public Form_Labo(int userId)
        {
            InitializeComponent();
            this.UserId = userId;

            MedicineDAO medicineDAO = new MedicineDAO();
            List<Medicine> medList = medicineDAO.GetAllMedicine();

            this.dataGridView_LaboListMed.DataSource = medList;
        }

        // Redirection vers la page d'ajout d'un médicament
        private void addMedicine_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form_addMedicine formAddMedicine = new Form_addMedicine(UserId);
            formAddMedicine.Show();
        }

        //Recherche d'un médicament via un boutton
        private void searchMedicine_Click(object sender, EventArgs e)
        {
            var searchTextMedicine = this.textBoxSearchMedicine.Text;

            MedicineDAO medicineDAO = new MedicineDAO();
            List<Medicine> medicineList = medicineDAO.SearchMedicine(searchTextMedicine);

            this.dataGridView_LaboListMed.DataSource = medicineList;
        }

        // Recherche d'un médicament via la touche entrée
        private void textBoxSearchMedicine_TextChanged(object sender, EventArgs e)
        {
            var searchTextMedicine = this.textBoxSearchMedicine.Text;

            MedicineDAO medicineDAO = new MedicineDAO();
            List<Medicine> medicineList = medicineDAO.SearchMedicine(searchTextMedicine);

            this.dataGridView_LaboListMed.DataSource = medicineList;
        }

        //Redicrection vers la page de modification d'un médicament via une ligne du tableau
        private void dataGridView_LaboListMed_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            // Empêche les clics sur l’en-tête
            if (e.RowIndex < 0)
                return;

            // Récupère la ligne cliquée
            DataGridViewRow row = dataGridView_LaboListMed.Rows[e.RowIndex];

            // Exemple : récupérer la valeur d'une colonne
            int id = Convert.ToInt32(row.Cells["MedicineId"].Value);

            // Fais ton action ici
            this.Hide();
            Form_editMedicine formEditMedicine = new Form_editMedicine(id, UserId);
            formEditMedicine.Show();
        }

        //Bouton de déconnexion
        private void disconnected_Click(object sender, EventArgs e)
        {

            this.Close();
            Form2 form2 = new Form2();
            form2.Show();
        }
    }
}
