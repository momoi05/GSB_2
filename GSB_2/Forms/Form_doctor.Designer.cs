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
            dataGridView_doctorListMed = new DataGridView();
            medicineDAOBindingSource = new BindingSource(components);
            ((System.ComponentModel.ISupportInitialize)dataGridView_doctorListMed).BeginInit();
            ((System.ComponentModel.ISupportInitialize)medicineDAOBindingSource).BeginInit();
            SuspendLayout();
            // 
            // dataGridView_doctorListMed
            // 
            dataGridView_doctorListMed.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView_doctorListMed.Location = new Point(12, 12);
            dataGridView_doctorListMed.Name = "dataGridView_doctorListMed";
            dataGridView_doctorListMed.RowHeadersWidth = 51;
            dataGridView_doctorListMed.Size = new Size(765, 407);
            dataGridView_doctorListMed.TabIndex = 0;
            // 
            // medicineDAOBindingSource
            // 
            medicineDAOBindingSource.DataSource = typeof(DAO.MedicineDAO);
            // 
            // Form_doctor
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dataGridView_doctorListMed);
            Name = "Form_doctor";
            Text = "Form_doctor";
            ((System.ComponentModel.ISupportInitialize)dataGridView_doctorListMed).EndInit();
            ((System.ComponentModel.ISupportInitialize)medicineDAOBindingSource).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView_doctorListMed;
        private BindingSource medicineDAOBindingSource;
    }
}