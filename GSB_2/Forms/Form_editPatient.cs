using GSB_2.DAO;
using GSB_2.Models;
using Microsoft.VisualBasic.ApplicationServices;

namespace GSB_2.Forms
{
    public partial class Form_editPatient : Form
    {
        private int UserId { get; set; }

        private int idPatient; // variable qui garde l'ID

        public Form_editPatient()
        {
            InitializeComponent();
        }

        public Form_editPatient(int userId, int id)
        {
            InitializeComponent();
            this.UserId = userId;
            idPatient = id;

            PrescriptionDAO prescriptionDAO = new PrescriptionDAO();
            List<Prescription> presList = prescriptionDAO.SearchPrescription(id.ToString());

            this.dataGridView_prescription.DataSource = presList;

        }

        //Affecte les valeurs dans les champs 
        private void Form_editPatient_Load(object sender, EventArgs e)
        {
            PatientDAO patientDAO = new PatientDAO();
            Patient patientedit = patientDAO.GetPatientById(idPatient);

            textBoxName.Text = patientedit.Name;
            textBoxFirstname.Text = patientedit.Firstname;
            textBoxAge.Text = patientedit.Age.ToString();
            radioHomme.Checked = patientedit.Gender;
            radioFemme.Checked = !patientedit.Gender;
        }

        //Ajout d'un patient
        private void valider_Click(object sender, EventArgs e)
        {
            var patient = new Patient();
            patient.UserId = UserId;
            patient.Name = this.textBoxName.Text;
            patient.Firstname = this.textBoxFirstname.Text;
            patient.Age = Int32.Parse(this.textBoxAge.Text);
            patient.Gender = this.radioHomme.Checked;
            patient.PatientId = idPatient;

            PatientDAO patientDAO = new PatientDAO();
            bool patientupdate = patientDAO.UpdatePatient(patient);

            if (patientupdate == true)
            {
                MessageBox.Show("Patient modifier avec succès");
                this.Close();
                Form_doctor formDoctor = new Form_doctor(UserId);
                formDoctor.Show();
            }
            else
            {

                MessageBox.Show("xxx");
            }
        }

        //Suppression d'un patient
        private void delete_Click(object sender, EventArgs e)
        {
            PatientDAO patientDAO = new PatientDAO();
            bool patientdelete = patientDAO.DeletePatient(idPatient);

            if (patientdelete == true)
            {
                MessageBox.Show("Patient supprimer avec succès");
                this.Close();
                Form_doctor formDoctor = new Form_doctor(UserId);
                formDoctor.Show();
            }
        }

        //Bouton retour
        private void back_Click(object sender, EventArgs e)
        {
            this.Close();
            Form_doctor formDoctor = new Form_doctor(UserId);
            formDoctor.Show();
        }

    }
}
