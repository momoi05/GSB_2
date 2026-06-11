namespace GSB_2.Forms
{
    partial class Form_addMedicine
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_addMedicine));
            textBoxName = new TextBox();
            textBoxDosage = new TextBox();
            textBoxDescription = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            valider = new Button();
            back = new Button();
            label9 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            comboBox_molecule = new ComboBox();
            listBox_molecules = new ListBox();
            SuspendLayout();
            // 
            // textBoxName
            // 
            textBoxName.Location = new Point(147, 69);
            textBoxName.Name = "textBoxName";
            textBoxName.Size = new Size(161, 27);
            textBoxName.TabIndex = 0;
            // 
            // textBoxDosage
            // 
            textBoxDosage.Location = new Point(147, 112);
            textBoxDosage.Name = "textBoxDosage";
            textBoxDosage.Size = new Size(161, 27);
            textBoxDosage.TabIndex = 1;
            // 
            // textBoxDescription
            // 
            textBoxDescription.Location = new Point(147, 302);
            textBoxDescription.Multiline = true;
            textBoxDescription.Name = "textBoxDescription";
            textBoxDescription.Size = new Size(161, 97);
            textBoxDescription.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(54, 75);
            label1.Name = "label1";
            label1.Size = new Size(42, 20);
            label1.TabIndex = 4;
            label1.Text = "Nom";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(53, 114);
            label2.Name = "label2";
            label2.Size = new Size(60, 20);
            label2.TabIndex = 5;
            label2.Text = "Dosage";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(54, 155);
            label3.Name = "label3";
            label3.Size = new Size(70, 20);
            label3.TabIndex = 6;
            label3.Text = "Molécule";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(53, 305);
            label4.Name = "label4";
            label4.Size = new Size(85, 20);
            label4.TabIndex = 7;
            label4.Text = "Description";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 15F);
            label5.Location = new Point(83, 18);
            label5.Name = "label5";
            label5.Size = new Size(267, 35);
            label5.TabIndex = 8;
            label5.Text = "Ajoute un médicament";
            // 
            // valider
            // 
            valider.ForeColor = Color.LimeGreen;
            valider.Location = new Point(142, 420);
            valider.Name = "valider";
            valider.Size = new Size(94, 29);
            valider.TabIndex = 9;
            valider.Text = "Valider";
            valider.UseVisualStyleBackColor = true;
            valider.Click += valider_Click_1;
            // 
            // back
            // 
            back.BackgroundImage = (Image)resources.GetObject("back.BackgroundImage");
            back.BackgroundImageLayout = ImageLayout.Zoom;
            back.Location = new Point(6, 4);
            back.Name = "back";
            back.Size = new Size(40, 42);
            back.TabIndex = 23;
            back.UseVisualStyleBackColor = true;
            back.Click += back_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.ForeColor = Color.Red;
            label9.Location = new Point(119, 154);
            label9.Name = "label9";
            label9.Size = new Size(15, 20);
            label9.TabIndex = 28;
            label9.Text = "*";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.ForeColor = Color.Red;
            label6.Location = new Point(133, 302);
            label6.Name = "label6";
            label6.Size = new Size(15, 20);
            label6.TabIndex = 29;
            label6.Text = "*";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.ForeColor = Color.Red;
            label7.Location = new Point(108, 111);
            label7.Name = "label7";
            label7.Size = new Size(15, 20);
            label7.TabIndex = 30;
            label7.Text = "*";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.ForeColor = Color.Red;
            label8.Location = new Point(92, 73);
            label8.Name = "label8";
            label8.Size = new Size(15, 20);
            label8.TabIndex = 31;
            label8.Text = "*";
            // 
            // comboBox_molecule
            // 
            comboBox_molecule.FormattingEnabled = true;
            comboBox_molecule.Location = new Point(147, 152);
            comboBox_molecule.Name = "comboBox_molecule";
            comboBox_molecule.Size = new Size(161, 28);
            comboBox_molecule.TabIndex = 32;
            // 
            // listBox_molecules
            // 
            listBox_molecules.FormattingEnabled = true;
            listBox_molecules.Location = new Point(147, 186);
            listBox_molecules.Name = "listBox_molecules";
            listBox_molecules.Size = new Size(161, 104);
            listBox_molecules.TabIndex = 33;
            // 
            // Form_addMedicine
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(382, 492);
            Controls.Add(listBox_molecules);
            Controls.Add(comboBox_molecule);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label9);
            Controls.Add(back);
            Controls.Add(valider);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(textBoxDescription);
            Controls.Add(textBoxDosage);
            Controls.Add(textBoxName);
            Name = "Form_addMedicine";
            Text = "Form_addMedicine";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxName;
        private TextBox textBoxDosage;
        private TextBox textBoxDescription;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Button valider;
        private Button back;
        private Label label9;
        private Label label6;
        private Label label7;
        private Label label8;
        private ComboBox comboBox_molecule;
        private ListBox listBox_molecules;
    }
}