namespace GSB_2.Forms
{
    partial class Form_addPrescription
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_addPrescription));
            Valider = new Button();
            label1 = new Label();
            label2 = new Label();
            dataGridView_medicine = new DataGridView();
            checkColumn = new DataGridViewCheckBoxColumn();
            comboBox_patient = new ComboBox();
            back = new Button();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView_medicine).BeginInit();
            SuspendLayout();
            // 
            // Valider
            // 
            Valider.ForeColor = Color.LimeGreen;
            Valider.Location = new Point(447, 346);
            Valider.Name = "Valider";
            Valider.Size = new Size(94, 29);
            Valider.TabIndex = 0;
            Valider.Text = "Valider";
            Valider.UseVisualStyleBackColor = true;
            Valider.Click += Valider_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(115, 82);
            label1.Name = "label1";
            label1.Size = new Size(54, 20);
            label1.TabIndex = 3;
            label1.Text = "Patient";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(115, 112);
            label2.Name = "label2";
            label2.Size = new Size(151, 20);
            label2.TabIndex = 4;
            label2.Text = "Medicaments prescrit";
            // 
            // dataGridView_medicine
            // 
            dataGridView_medicine.AllowUserToOrderColumns = true;
            dataGridView_medicine.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView_medicine.Columns.AddRange(new DataGridViewColumn[] { checkColumn });
            dataGridView_medicine.Location = new Point(115, 135);
            dataGridView_medicine.Name = "dataGridView_medicine";
            dataGridView_medicine.RowHeadersWidth = 51;
            dataGridView_medicine.Size = new Size(749, 188);
            dataGridView_medicine.TabIndex = 5;
            // 
            // checkColumn
            // 
            checkColumn.HeaderText = "";
            checkColumn.MinimumWidth = 6;
            checkColumn.Name = "checkColumn";
            checkColumn.Width = 125;
            // 
            // comboBox_patient
            // 
            comboBox_patient.FormattingEnabled = true;
            comboBox_patient.Location = new Point(175, 79);
            comboBox_patient.Name = "comboBox_patient";
            comboBox_patient.Size = new Size(297, 28);
            comboBox_patient.TabIndex = 6;
            // 
            // back
            // 
            back.BackgroundImage = (Image)resources.GetObject("back.BackgroundImage");
            back.BackgroundImageLayout = ImageLayout.Zoom;
            back.Location = new Point(12, 12);
            back.Name = "back";
            back.Size = new Size(40, 42);
            back.TabIndex = 24;
            back.UseVisualStyleBackColor = true;
            back.Click += back_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 15F);
            label3.Location = new Point(356, 19);
            label3.Name = "label3";
            label3.Size = new Size(285, 35);
            label3.TabIndex = 25;
            label3.Text = "Ajouter une ordonnance";
            // 
            // Form_addPrescription
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(982, 398);
            Controls.Add(label3);
            Controls.Add(back);
            Controls.Add(comboBox_patient);
            Controls.Add(dataGridView_medicine);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(Valider);
            Name = "Form_addPrescription";
            Text = "Form_addPrescription";
            ((System.ComponentModel.ISupportInitialize)dataGridView_medicine).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button Valider;
        private Label label1;
        private Label label2;
        private DataGridView dataGridView_medicine;
        private ComboBox comboBox_patient;
        private Button back;
        private DataGridViewCheckBoxColumn checkColumn;
        private Label label3;
    }
}