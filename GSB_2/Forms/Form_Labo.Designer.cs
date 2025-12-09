namespace GSB_2.Forms
{
    partial class Form_Labo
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
            dataGridView_LaboListMed = new DataGridView();
            textBoxSearchMedicine = new TextBox();
            searchMedicine = new Button();
            label1 = new Label();
            addMedicine = new Button();
            disconnected = new Button();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView_LaboListMed).BeginInit();
            SuspendLayout();
            // 
            // dataGridView_LaboListMed
            // 
            dataGridView_LaboListMed.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView_LaboListMed.Location = new Point(51, 146);
            dataGridView_LaboListMed.Name = "dataGridView_LaboListMed";
            dataGridView_LaboListMed.RowHeadersWidth = 51;
            dataGridView_LaboListMed.Size = new Size(868, 315);
            dataGridView_LaboListMed.TabIndex = 0;
            dataGridView_LaboListMed.CellContentClick += dataGridView_LaboListMed_CellContentClick_1;
            // 
            // textBoxSearchMedicine
            // 
            textBoxSearchMedicine.Location = new Point(49, 99);
            textBoxSearchMedicine.Name = "textBoxSearchMedicine";
            textBoxSearchMedicine.Size = new Size(332, 27);
            textBoxSearchMedicine.TabIndex = 1;
            textBoxSearchMedicine.TextChanged += textBoxSearchMedicine_TextChanged;
            // 
            // searchMedicine
            // 
            searchMedicine.Location = new Point(387, 99);
            searchMedicine.Name = "searchMedicine";
            searchMedicine.Size = new Size(94, 29);
            searchMedicine.TabIndex = 2;
            searchMedicine.Text = "Rechercher";
            searchMedicine.UseVisualStyleBackColor = true;
            searchMedicine.Click += searchMedicine_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(47, 76);
            label1.Name = "label1";
            label1.Size = new Size(189, 20);
            label1.TabIndex = 3;
            label1.Text = "Rechercher un médicament";
            // 
            // addMedicine
            // 
            addMedicine.Location = new Point(714, 101);
            addMedicine.Name = "addMedicine";
            addMedicine.Size = new Size(205, 29);
            addMedicine.TabIndex = 4;
            addMedicine.Text = "Ajouter un médicament";
            addMedicine.UseVisualStyleBackColor = true;
            addMedicine.Click += addMedicine_Click;
            // 
            // disconnected
            // 
            disconnected.BackColor = Color.White;
            disconnected.Location = new Point(841, 31);
            disconnected.Name = "disconnected";
            disconnected.Size = new Size(115, 29);
            disconnected.TabIndex = 5;
            disconnected.Text = "Déconnexion";
            disconnected.UseVisualStyleBackColor = false;
            disconnected.Click += disconnected_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 15F);
            label2.Location = new Point(44, 23);
            label2.Name = "label2";
            label2.Size = new Size(301, 35);
            label2.TabIndex = 6;
            label2.Text = "Gestion des médicaments";
            // 
            // Form_Labo
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(982, 474);
            Controls.Add(label2);
            Controls.Add(disconnected);
            Controls.Add(addMedicine);
            Controls.Add(label1);
            Controls.Add(searchMedicine);
            Controls.Add(textBoxSearchMedicine);
            Controls.Add(dataGridView_LaboListMed);
            Name = "Form_Labo";
            Text = "Form_admin";
            ((System.ComponentModel.ISupportInitialize)dataGridView_LaboListMed).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView_LaboListMed;
        private TextBox textBoxSearchMedicine;
        private Button searchMedicine;
        private Label label1;
        private Button addMedicine;
        private Button disconnected;
        private Label label2;
    }
}