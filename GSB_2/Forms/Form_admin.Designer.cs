namespace GSB_2.Forms
{
    partial class Form_admin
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
            dataGridView_doctorListMed = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridView_doctorListMed).BeginInit();
            SuspendLayout();
            // 
            // dataGridView_doctorListMed
            // 
            dataGridView_doctorListMed.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView_doctorListMed.Location = new Point(12, 12);
            dataGridView_doctorListMed.Name = "dataGridView_doctorListMed";
            dataGridView_doctorListMed.RowHeadersWidth = 51;
            dataGridView_doctorListMed.Size = new Size(776, 349);
            dataGridView_doctorListMed.TabIndex = 0;
            // 
            // Form_admin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dataGridView_doctorListMed);
            Name = "Form_admin";
            Text = "Form_admin";
            ((System.ComponentModel.ISupportInitialize)dataGridView_doctorListMed).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView_doctorListMed;
    }
}