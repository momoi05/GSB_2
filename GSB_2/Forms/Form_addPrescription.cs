using System.Data;
using GSB_2.DAO;
using GSB_2.Models;

namespace GSB_2.Forms
{
    public partial class Form_addPrescription : Form
    {
        private int UserId { get; set; }

        public Form_addPrescription(int usrId)
        {
            InitializeComponent();
            SetupPatientDropdown();
            SetupDataGridView();
            this.UserId = usrId;
        }

        //Dropdown des patients
        private void SetupPatientDropdown()
        {
            comboBox_patient.Items.Clear();

            PatientDAO patientDAO = new PatientDAO();
            List<Patient> patients = patientDAO.GetAllPatient();

            comboBox_patient.Items.AddRange(patients.ToArray());

            comboBox_patient.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        //Tableau des medicaments
        private void SetupDataGridView()
        {
            dataGridView_medicine.Columns.Clear();
            dataGridView_medicine.Rows.Clear();

            dataGridView_medicine.AllowUserToAddRows = false;

            // Colonne CheckBox
            var checkColumn = new DataGridViewCheckBoxColumn();
            checkColumn.HeaderText = "Sélection";
            checkColumn.Name = "checkColumn";
            dataGridView_medicine.Columns.Add(checkColumn);

            // Colonne Nom
            var nomColumn = new DataGridViewTextBoxColumn();
            nomColumn.HeaderText = "Médicament";
            nomColumn.Name = "Nom";
            dataGridView_medicine.Columns.Add(nomColumn);

            // Colonne Quantité
            var qtyColumn = new DataGridViewTextBoxColumn();
            qtyColumn.HeaderText = "Quantité";
            qtyColumn.Name = "Quantité";
            dataGridView_medicine.Columns.Add(qtyColumn);


            MedicineDAO medicineDAO = new MedicineDAO();
            List<Medicine> medicaments = medicineDAO.GetAllMedicine();

            foreach (var med in medicaments)
            {
                int rowIndex = dataGridView_medicine.Rows.Add(false, med.Name, 0);
                dataGridView_medicine.Rows[rowIndex].Cells["Quantité"].ReadOnly = true;
            }

            dataGridView_medicine.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dataGridView_medicine.CurrentCellDirtyStateChanged += dataGridView_medicine_CurrentCellDirtyStateChanged;
            dataGridView_medicine.CellValueChanged += dataGridView_medicine_CellValueChanged;
        }

        private void dataGridView_medicine_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dataGridView_medicine.IsCurrentCellDirty)
                dataGridView_medicine.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        //Lorsqu'une case est cocher possibiliter d'ajouter une quantité
        private void dataGridView_medicine_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (e.ColumnIndex == dataGridView_medicine.Columns["checkColumn"].Index)
            {
                var row = dataGridView_medicine.Rows[e.RowIndex];
                bool isChecked = Convert.ToBoolean(row.Cells["checkColumn"].Value ?? false);

                row.Cells["Quantité"].ReadOnly = !isChecked;
                if (!isChecked)
                    row.Cells["Quantité"].Value = 0;

                //SortCheckedRowsOnTop();
            }
        }

        //Ajout d'une ordonnance
        private void Valider_Click(object sender, EventArgs e)
        {
            // 1️⃣ Création de la prescription
            Patient selectedPatient = comboBox_patient.SelectedItem as Patient;

            if (selectedPatient == null)
            {
                MessageBox.Show("Veuillez sélectionner un patient.");
                return;
            }

            Prescription prescription = new Prescription
            {
                UserId = UserId,
                PatientId = selectedPatient.PatientId,
                Validity = DateTime.Now.AddDays(30)
            };

            // 2️⃣ Construire la liste des liaisons (médicaments cochés)
            List<Liaison> liaisons = new List<Liaison>();

            foreach (DataGridViewRow row in dataGridView_medicine.Rows)
            {
                if (row.IsNewRow) continue;

                bool isChecked = Convert.ToBoolean(row.Cells["checkColumn"].Value ?? false);
                if (!isChecked) continue;

                string medName = row.Cells["Nom"].Value.ToString();
                int qty = Convert.ToInt32(row.Cells["Quantité"].Value ?? 0);

                // Récupérer l'ID du médicament
                MedicineDAO medicineDAO = new MedicineDAO();
                int medId = medicineDAO.GetMedicineIdByName(medName);

                liaisons.Add(new Liaison
                {
                    MedicineId = medId,
                    Quantity = qty
                });
            }

            // 3️⃣ Enregistrement dans la BDD
            PrescriptionDAO prescriptionDAO = new PrescriptionDAO();
            bool ok = prescriptionDAO.InsertPrescription(prescription, liaisons);

            if (ok)
            {
                MessageBox.Show("Prescription enregistrée !");
                this.Close();
                Form_doctor formDoctor = new Form_doctor(UserId);
                formDoctor.Show();
            }
            else
                MessageBox.Show("Erreur lors de l’enregistrement.");

        }

        //Bouton retour
        private void back_Click(object sender, EventArgs e)
        {
            this.Close();
            new Form_doctor(UserId).Show();
        }
    }
}
