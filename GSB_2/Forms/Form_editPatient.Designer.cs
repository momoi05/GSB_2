namespace GSB_2.Forms
{
    partial class Form_editPatient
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_editPatient));
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            radioHomme = new RadioButton();
            radioFemme = new RadioButton();
            label4 = new Label();
            textBoxAge = new TextBox();
            textBoxFirstname = new TextBox();
            textBoxName = new TextBox();
            valider = new Button();
            label5 = new Label();
            delete = new Button();
            groupBox1 = new GroupBox();
            back = new Button();
            dataGridView_prescription = new DataGridView();
            label6 = new Label();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView_prescription).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(39, 119);
            label1.Name = "label1";
            label1.Size = new Size(42, 20);
            label1.TabIndex = 0;
            label1.Text = "Nom";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(39, 158);
            label2.Name = "label2";
            label2.Size = new Size(60, 20);
            label2.TabIndex = 1;
            label2.Text = "Prénom";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(39, 196);
            label3.Name = "label3";
            label3.Size = new Size(36, 20);
            label3.TabIndex = 2;
            label3.Text = "Age";
            // 
            // radioHomme
            // 
            radioHomme.AutoSize = true;
            radioHomme.Location = new Point(0, 10);
            radioHomme.Name = "radioHomme";
            radioHomme.Size = new Size(84, 24);
            radioHomme.TabIndex = 3;
            radioHomme.TabStop = true;
            radioHomme.Text = "Homme";
            radioHomme.UseVisualStyleBackColor = true;
            // 
            // radioFemme
            // 
            radioFemme.AutoSize = true;
            radioFemme.Location = new Point(97, 10);
            radioFemme.Name = "radioFemme";
            radioFemme.Size = new Size(79, 24);
            radioFemme.TabIndex = 4;
            radioFemme.TabStop = true;
            radioFemme.Text = "Femme";
            radioFemme.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(39, 234);
            label4.Name = "label4";
            label4.Size = new Size(48, 20);
            label4.TabIndex = 5;
            label4.Text = "Genre";
            // 
            // textBoxAge
            // 
            textBoxAge.Location = new Point(123, 193);
            textBoxAge.Name = "textBoxAge";
            textBoxAge.Size = new Size(191, 27);
            textBoxAge.TabIndex = 6;
            // 
            // textBoxFirstname
            // 
            textBoxFirstname.Location = new Point(123, 155);
            textBoxFirstname.Name = "textBoxFirstname";
            textBoxFirstname.Size = new Size(191, 27);
            textBoxFirstname.TabIndex = 7;
            // 
            // textBoxName
            // 
            textBoxName.Location = new Point(123, 116);
            textBoxName.Name = "textBoxName";
            textBoxName.Size = new Size(191, 27);
            textBoxName.TabIndex = 8;
            // 
            // valider
            // 
            valider.ForeColor = Color.LimeGreen;
            valider.Location = new Point(125, 291);
            valider.Name = "valider";
            valider.Size = new Size(94, 29);
            valider.TabIndex = 9;
            valider.Text = "Valider";
            valider.UseVisualStyleBackColor = true;
            valider.Click += valider_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F);
            label5.Location = new Point(94, 64);
            label5.Name = "label5";
            label5.Size = new Size(181, 28);
            label5.TabIndex = 11;
            label5.Text = "Modifier un patient";
            // 
            // delete
            // 
            delete.ForeColor = Color.Red;
            delete.Location = new Point(123, 326);
            delete.Name = "delete";
            delete.Size = new Size(94, 29);
            delete.TabIndex = 10;
            delete.Text = "Supprimer";
            delete.UseVisualStyleBackColor = true;
            delete.Click += delete_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(radioHomme);
            groupBox1.Controls.Add(radioFemme);
            groupBox1.Location = new Point(123, 226);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(186, 36);
            groupBox1.TabIndex = 13;
            groupBox1.TabStop = false;
            // 
            // back
            // 
            back.BackgroundImage = (Image)resources.GetObject("back.BackgroundImage");
            back.BackgroundImageLayout = ImageLayout.Zoom;
            back.Location = new Point(4, 3);
            back.Name = "back";
            back.Size = new Size(40, 42);
            back.TabIndex = 23;
            back.UseVisualStyleBackColor = true;
            back.Click += back_Click;
            // 
            // dataGridView_prescription
            // 
            dataGridView_prescription.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView_prescription.Location = new Point(365, 116);
            dataGridView_prescription.Name = "dataGridView_prescription";
            dataGridView_prescription.RowHeadersWidth = 51;
            dataGridView_prescription.Size = new Size(578, 266);
            dataGridView_prescription.TabIndex = 24;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(362, 81);
            label6.Name = "label6";
            label6.Size = new Size(120, 20);
            label6.TabIndex = 25;
            label6.Text = "Ses ordonnances";
            // 
            // Form_editPatient
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(982, 453);
            Controls.Add(label6);
            Controls.Add(dataGridView_prescription);
            Controls.Add(back);
            Controls.Add(groupBox1);
            Controls.Add(label5);
            Controls.Add(delete);
            Controls.Add(valider);
            Controls.Add(textBoxName);
            Controls.Add(textBoxFirstname);
            Controls.Add(textBoxAge);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form_editPatient";
            Text = "Form_addPatient";
            Load += Form_editPatient_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView_prescription).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private RadioButton radioHomme;
        private RadioButton radioFemme;
        private Label label4;
        private TextBox textBoxAge;
        private TextBox textBoxFirstname;
        private TextBox textBoxName;
        private Button valider;
        private Label label5;
        private Button delete;
        private GroupBox groupBox1;
        private Button back;
        private DataGridView dataGridView_prescription;
        private Label label6;
    }
}