using GSB_2.DAO;
using GSB_2.Models;
using GSB_2.Utils;
using Microsoft.VisualBasic.ApplicationServices;

namespace GSB_2.Forms
{
    public partial class Form_doctor : Form
    {

        private int UserId { get; set; }

        public Form_doctor()
        {
            InitializeComponent();
        }

        public Form_doctor(int userId)
        {
            InitializeComponent();
            this.UserId = userId;

            PatientDAO patientDAO = new PatientDAO();
            List<Patient> patientList = patientDAO.GetAllPatient();

            this.dataGrid_doctorListPatient.DataSource = patientList;

            PrescriptionDAO prescriptionDAO = new PrescriptionDAO();
            List<Prescription> presList = prescriptionDAO.GetAllPrescription();

            this.dataGrid_doctorListPrescription.DataSource = presList;

            foreach (DataGridViewColumn col in dataGrid_doctorListPatient.Columns)
            {
                Console.WriteLine(col.Name);
            }
        }

        #region Patient

        // Redirection vers la page d'ajout d'un patient
        private void addPatient_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form_addPatient formAddPatient = new Form_addPatient(UserId);
            formAddPatient.Show();
        }

        //Recherche d'un patient via un boutton
        private void searchPatient_Click(object sender, EventArgs e)
        {
            var searchTextPatient = this.textBoxSeachPatient.Text;

            PatientDAO patientDAO = new PatientDAO();
            List<Patient> patientList = patientDAO.SearchPatient(searchTextPatient);

            this.dataGrid_doctorListPatient.DataSource = patientList;
        }

        // Recherche d'un patient via la touche entrée
        private void textBoxSeachPatient_TextChanged(object sender, EventArgs e)
        {
            var searchTextPatient = this.textBoxSeachPatient.Text;

            PatientDAO patientDAO = new PatientDAO();
            List<Patient> patientList = patientDAO.SearchPatient(searchTextPatient);

            this.dataGrid_doctorListPatient.DataSource = patientList;
        }

        //Redicrection vers la page de modification d'un patient via une ligne du tableau
        private void dataGrid_doctorListPatient_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Empêche les clics sur l’en-tête
            if (e.RowIndex < 0)
                return;

            // Récupère la ligne cliquée
            DataGridViewRow row = dataGrid_doctorListPatient.Rows[e.RowIndex];

            // Exemple : récupérer la valeur d'une colonne
            int id = Convert.ToInt32(row.Cells["PatientId"].Value);

            // Fais ton action ici
            this.Hide();
            Form_editPatient formModifyPatient = new Form_editPatient(UserId, id);
            formModifyPatient.Show();
        }

        #endregion

        #region Prescription 

        // Redirection vers la page d'ajout d'une ordonnance
        private void addPrescription_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form_addPrescription formAddPrescription = new Form_addPrescription(UserId);
            formAddPrescription.Show();
        }

        //Recherche d'une ordonnance via un boutton
        private void searchPrescription_Click(object sender, EventArgs e)
        {
            var searchTextPrescription = this.textBoxSeachPrescription.Text;

            PrescriptionDAO prescriptionDAO = new PrescriptionDAO();
            List<Prescription> prescriptionList = prescriptionDAO.SearchPrescription(searchTextPrescription);

            this.dataGrid_doctorListPrescription.DataSource = prescriptionList;
        }

        //Recherche d'une ordonnance via un boutton
        private void textBoxSeachPrescription_TextChanged(object sender, EventArgs e)
        {
            var searchTextPrescription = this.textBoxSeachPrescription.Text;

            PrescriptionDAO prescriptionDAO = new PrescriptionDAO();
            List<Prescription> prescriptionList = prescriptionDAO.SearchPrescription(searchTextPrescription);

            this.dataGrid_doctorListPrescription.DataSource = prescriptionList;
        }

        // Export en PDF d'une ordonnance en fonction de la ligne du tableau 
        private void dataGrid_doctorListPrescription_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            // Empêche les clics sur l’en-tête
            if (e.RowIndex < 0)
                return;

            // Récupère la ligne cliquée
            DataGridViewRow row = dataGrid_doctorListPrescription.Rows[e.RowIndex];

            // Exemple : récupérer la valeur d'une colonne
            int id = Convert.ToInt32(row.Cells["PrescriptionId"].Value);

            PatientDAO patientDAO = new PatientDAO();
            PrescriptionDAO prescriptionDAO = new PrescriptionDAO();
            UserDAO userDAO = new UserDAO();
            MedicineDAO medicineDAO = new MedicineDAO();

            var presc = prescriptionDAO.GetPrescriptionById(id);
            var patient = patientDAO.GetPatientById(presc.PatientId);

            var meds = prescriptionDAO.GetMedicinesByPrescriptionId(id);

            var doctor = userDAO.GetUserById(presc.UserId);

            PdfExporter.ExportPrescription(presc, patient, doctor, meds);
        }

        #endregion

        //Bouton de déconnexion
        private void disconnected_Click(object sender, EventArgs e)
        {
            this.Close();
            Form2 form2 = new Form2();
            form2.Show();
        }

    }
}
