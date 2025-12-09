namespace GSB_2.Forms
{
    partial class Form_editMedicine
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_editMedicine));
            delete = new Button();
            valider = new Button();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            textBoxDescription = new TextBox();
            textBoxMolecule = new TextBox();
            textBoxDosage = new TextBox();
            textBoxName = new TextBox();
            back = new Button();
            SuspendLayout();
            // 
            // delete
            // 
            delete.ForeColor = Color.Red;
            delete.Location = new Point(182, 368);
            delete.Name = "delete";
            delete.Size = new Size(94, 29);
            delete.TabIndex = 21;
            delete.Text = "Supprimer";
            delete.UseVisualStyleBackColor = true;
            delete.Click += delete_Click;
            // 
            // valider
            // 
            valider.ForeColor = Color.LimeGreen;
            valider.Location = new Point(182, 328);
            valider.Name = "valider";
            valider.Size = new Size(94, 29);
            valider.TabIndex = 20;
            valider.Text = "Valider";
            valider.UseVisualStyleBackColor = true;
            valider.Click += valider_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F);
            label5.Location = new Point(123, 33);
            label5.Name = "label5";
            label5.Size = new Size(227, 28);
            label5.TabIndex = 19;
            label5.Text = "Modifier un médicament";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(69, 213);
            label4.Name = "label4";
            label4.Size = new Size(85, 20);
            label4.TabIndex = 18;
            label4.Text = "Description";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(67, 171);
            label3.Name = "label3";
            label3.Size = new Size(70, 20);
            label3.TabIndex = 17;
            label3.Text = "Molécule";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(66, 130);
            label2.Name = "label2";
            label2.Size = new Size(60, 20);
            label2.TabIndex = 16;
            label2.Text = "Dosage";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(67, 91);
            label1.Name = "label1";
            label1.Size = new Size(42, 20);
            label1.TabIndex = 15;
            label1.Text = "Nom";
            // 
            // textBoxDescription
            // 
            textBoxDescription.Location = new Point(160, 210);
            textBoxDescription.Multiline = true;
            textBoxDescription.Name = "textBoxDescription";
            textBoxDescription.Size = new Size(251, 97);
            textBoxDescription.TabIndex = 14;
            // 
            // textBoxMolecule
            // 
            textBoxMolecule.Location = new Point(160, 168);
            textBoxMolecule.Name = "textBoxMolecule";
            textBoxMolecule.Size = new Size(251, 27);
            textBoxMolecule.TabIndex = 13;
            // 
            // textBoxDosage
            // 
            textBoxDosage.Location = new Point(160, 128);
            textBoxDosage.Name = "textBoxDosage";
            textBoxDosage.Size = new Size(251, 27);
            textBoxDosage.TabIndex = 12;
            // 
            // textBoxName
            // 
            textBoxName.Location = new Point(160, 85);
            textBoxName.Name = "textBoxName";
            textBoxName.Size = new Size(251, 27);
            textBoxName.TabIndex = 11;
            // 
            // back
            // 
            back.BackgroundImage = (Image)resources.GetObject("back.BackgroundImage");
            back.BackgroundImageLayout = ImageLayout.Zoom;
            back.Location = new Point(7, 7);
            back.Name = "back";
            back.Size = new Size(40, 42);
            back.TabIndex = 22;
            back.UseVisualStyleBackColor = true;
            back.Click += back_Click;
            // 
            // Form_editMedicine
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(482, 453);
            Controls.Add(back);
            Controls.Add(delete);
            Controls.Add(valider);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(textBoxDescription);
            Controls.Add(textBoxMolecule);
            Controls.Add(textBoxDosage);
            Controls.Add(textBoxName);
            Name = "Form_editMedicine";
            Text = "Form_editMedicine";
            Load += Form_editMedicine_Load_1;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button delete;
        private Button valider;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox textBoxDescription;
        private TextBox textBoxMolecule;
        private TextBox textBoxDosage;
        private TextBox textBoxName;
        private Button back;
    }
}