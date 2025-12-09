using GSB_2.DAO;
using GSB_2.Models;

namespace GSB_2.Forms
{
    public partial class Form_addPatient : Form
    {

        private int UserId { get; set; }

        public Form_addPatient()
        {
            InitializeComponent();
        }

        public Form_addPatient(int userId)
        {
            InitializeComponent();
            this.UserId = userId;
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

            PatientDAO patientDAO = new PatientDAO();
            bool patientadd = patientDAO.InsertPatient(patient);

            if (patientadd == true)
            {
                MessageBox.Show("Patient ajouter avec succès");
                this.Close();
                Form_doctor formDoctor = new Form_doctor(UserId);
                formDoctor.Show();
            }else
            {
                MessageBox.Show("Impossible d'ajouter un patient");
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
