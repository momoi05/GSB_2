namespace GSB_2.Forms
{
    partial class Form_doctor
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            dataGrid_doctorListPrescription = new DataGridView();
            medicineDAOBindingSource = new BindingSource(components);
            addPrescription = new Button();
            addPatient = new Button();
            textBoxSeachPrescription = new TextBox();
            searchPrescription = new Button();
            searchPatient = new Button();
            label1 = new Label();
            dataGrid_doctorListPatient = new DataGridView();
            label2 = new Label();
            textBoxSeachPatient = new TextBox();
            disconnected = new Button();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGrid_doctorListPrescription).BeginInit();
            ((System.ComponentModel.ISupportInitialize)medicineDAOBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGrid_doctorListPatient).BeginInit();
            SuspendLayout();
            // 
            // dataGrid_doctorListPrescription
            // 
            dataGrid_doctorListPrescription.CellBorderStyle = DataGridViewCellBorderStyle.SunkenHorizontal;
            dataGrid_doctorListPrescription.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGrid_doctorListPrescription.Location = new Point(81, 159);
            dataGrid_doctorListPrescription.Name = "dataGrid_doctorListPrescription";
            dataGrid_doctorListPrescription.RowHeadersWidth = 51;
            dataGrid_doctorListPrescription.Size = new Size(807, 258);
            dataGrid_doctorListPrescription.TabIndex = 0;
            dataGrid_doctorListPrescription.CellContentClick += dataGrid_doctorListPrescription_CellContentClick_1;
            // 
            // medicineDAOBindingSource
            // 
            medicineDAOBindingSource.DataSource = typeof(DAO.MedicineDAO);
            // 
            // addPrescription
            // 
            addPrescription.Location = new Point(681, 124);
            addPrescription.Name = "addPrescription";
            addPrescription.Size = new Size(207, 29);
            addPrescription.TabIndex = 1;
            addPrescription.Text = "Ajouter une ordonnance";
            addPrescription.UseVisualStyleBackColor = true;
            addPrescription.Click += addPrescription_Click;
            // 
            // addPatient
            // 
            addPatient.Location = new Point(681, 496);
            addPatient.Name = "addPatient";
            addPatient.Size = new Size(207, 29);
            addPatient.TabIndex = 2;
            addPatient.Text = "Ajouter un patient";
            addPatient.UseVisualStyleBackColor = true;
            addPatient.Click += addPatient_Click;
            // 
            // textBoxSeachPrescription
            // 
            textBoxSeachPrescription.Location = new Point(81, 127);
            textBoxSeachPrescription.Name = "textBoxSeachPrescription";
            textBoxSeachPrescription.Size = new Size(400, 27);
            textBoxSeachPrescription.TabIndex = 3;
            textBoxSeachPrescription.TextChanged += textBoxSeachPrescription_TextChanged;
            // 
            // searchPrescription
            // 
            searchPrescription.Location = new Point(490, 126);
            searchPrescription.Name = "searchPrescription";
            searchPrescription.Size = new Size(109, 29);
            searchPrescription.TabIndex = 4;
            searchPrescription.Text = "Rechercher";
            searchPrescription.UseVisualStyleBackColor = true;
            searchPrescription.Click += searchPrescription_Click;
            // 
            // searchPatient
            // 
            searchPatient.Location = new Point(491, 500);
            searchPatient.Name = "searchPatient";
            searchPatient.Size = new Size(109, 29);
            searchPatient.TabIndex = 5;
            searchPatient.Text = "Rechercher";
            searchPatient.UseVisualStyleBackColor = true;
            searchPatient.Click += searchPatient_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Location = new Point(79, 107);
            label1.Name = "label1";
            label1.Size = new Size(193, 20);
            label1.TabIndex = 6;
            label1.Text = "Rechercher une ordonnance";
            // 
            // dataGrid_doctorListPatient
            // 
            dataGrid_doctorListPatient.BorderStyle = BorderStyle.Fixed3D;
            dataGrid_doctorListPatient.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGrid_doctorListPatient.Location = new Point(83, 531);
            dataGrid_doctorListPatient.Name = "dataGrid_doctorListPatient";
            dataGrid_doctorListPatient.RowHeadersWidth = 51;
            dataGrid_doctorListPatient.Size = new Size(805, 275);
            dataGrid_doctorListPatient.TabIndex = 7;
            dataGrid_doctorListPatient.CellContentClick += dataGrid_doctorListPatient_CellContentClick;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Location = new Point(81, 479);
            label2.Name = "label2";
            label2.Size = new Size(153, 20);
            label2.TabIndex = 8;
            label2.Text = "Rechercher un patient";
            // 
            // textBoxSeachPatient
            // 
            textBoxSeachPatient.Location = new Point(83, 502);
            textBoxSeachPatient.Name = "textBoxSeachPatient";
            textBoxSeachPatient.Size = new Size(400, 27);
            textBoxSeachPatient.TabIndex = 9;
            textBoxSeachPatient.TextChanged += textBoxSeachPatient_TextChanged;
            // 
            // disconnected
            // 
            disconnected.BackColor = Color.White;
            disconnected.Location = new Point(848, 34);
            disconnected.Name = "disconnected";
            disconnected.Size = new Size(122, 29);
            disconnected.TabIndex = 10;
            disconnected.Text = "Déconnexion";
            disconnected.UseVisualStyleBackColor = false;
            disconnected.Click += disconnected_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 15F);
            label3.Location = new Point(79, 34);
            label3.Name = "label3";
            label3.Size = new Size(466, 35);
            label3.TabIndex = 11;
            label3.Text = "Gestion des ordonnances et des patients";
            // 
            // Form_doctor
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(982, 837);
            Controls.Add(label3);
            Controls.Add(disconnected);
            Controls.Add(textBoxSeachPatient);
            Controls.Add(label2);
            Controls.Add(dataGrid_doctorListPatient);
            Controls.Add(label1);
            Controls.Add(searchPatient);
            Controls.Add(searchPrescription);
            Controls.Add(textBoxSeachPrescription);
            Controls.Add(addPatient);
            Controls.Add(addPrescription);
            Controls.Add(dataGrid_doctorListPrescription);
            Name = "Form_doctor";
            Text = "Form_doctor";
            ((System.ComponentModel.ISupportInitialize)dataGrid_doctorListPrescription).EndInit();
            ((System.ComponentModel.ISupportInitialize)medicineDAOBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGrid_doctorListPatient).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGrid_doctorListPrescription;
        private BindingSource medicineDAOBindingSource;
        private Button addPrescription;
        private Button addPatient;
        private TextBox textBoxSeachPrescription;
        private Button searchPrescription;
        private Button searchPatient;
        private Label label1;
        private DataGridView dataGrid_doctorListPatient;
        private Label label2;
        private TextBox textBoxSeachPatient;
        private Button disconnected;
        private Label label3;
    }
}