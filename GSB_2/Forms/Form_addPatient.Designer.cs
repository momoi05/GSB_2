namespace GSB_2.Forms
{
    partial class Form_addPatient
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_addPatient));
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            radioHomme = new RadioButton();
            radioButton2 = new RadioButton();
            label4 = new Label();
            textBoxAge = new TextBox();
            textBoxFirstname = new TextBox();
            textBoxName = new TextBox();
            valider = new Button();
            label5 = new Label();
            group = new GroupBox();
            back = new Button();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            group.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(51, 100);
            label1.Name = "label1";
            label1.Size = new Size(42, 20);
            label1.TabIndex = 0;
            label1.Text = "Nom";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(51, 139);
            label2.Name = "label2";
            label2.Size = new Size(60, 20);
            label2.TabIndex = 1;
            label2.Text = "Prénom";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(51, 177);
            label3.Name = "label3";
            label3.Size = new Size(36, 20);
            label3.TabIndex = 2;
            label3.Text = "Age";
            // 
            // radioHomme
            // 
            radioHomme.AutoSize = true;
            radioHomme.Location = new Point(0, 5);
            radioHomme.Name = "radioHomme";
            radioHomme.Size = new Size(84, 24);
            radioHomme.TabIndex = 3;
            radioHomme.TabStop = true;
            radioHomme.Text = "Homme";
            radioHomme.UseVisualStyleBackColor = true;
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.Location = new Point(99, 4);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(79, 24);
            radioButton2.TabIndex = 4;
            radioButton2.TabStop = true;
            radioButton2.Text = "Femme";
            radioButton2.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(51, 215);
            label4.Name = "label4";
            label4.Size = new Size(48, 20);
            label4.TabIndex = 5;
            label4.Text = "Genre";
            // 
            // textBoxAge
            // 
            textBoxAge.ImeMode = ImeMode.NoControl;
            textBoxAge.Location = new Point(135, 174);
            textBoxAge.Name = "textBoxAge";
            textBoxAge.Size = new Size(191, 27);
            textBoxAge.TabIndex = 6;
            // 
            // textBoxFirstname
            // 
            textBoxFirstname.Location = new Point(135, 136);
            textBoxFirstname.Name = "textBoxFirstname";
            textBoxFirstname.Size = new Size(191, 27);
            textBoxFirstname.TabIndex = 7;
            // 
            // textBoxName
            // 
            textBoxName.Location = new Point(135, 97);
            textBoxName.Name = "textBoxName";
            textBoxName.Size = new Size(191, 27);
            textBoxName.TabIndex = 8;
            // 
            // valider
            // 
            valider.ForeColor = Color.LimeGreen;
            valider.Location = new Point(137, 272);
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
            label5.Font = new Font("Segoe UI", 15F);
            label5.Location = new Point(94, 29);
            label5.Name = "label5";
            label5.Size = new Size(215, 35);
            label5.TabIndex = 11;
            label5.Text = "Ajouter un patient";
            // 
            // group
            // 
            group.BackColor = SystemColors.Control;
            group.BackgroundImageLayout = ImageLayout.None;
            group.Controls.Add(radioButton2);
            group.Controls.Add(radioHomme);
            group.Location = new Point(135, 210);
            group.Name = "group";
            group.Size = new Size(191, 29);
            group.TabIndex = 12;
            group.TabStop = false;
            // 
            // back
            // 
            back.BackgroundImage = (Image)resources.GetObject("back.BackgroundImage");
            back.BackgroundImageLayout = ImageLayout.Zoom;
            back.Location = new Point(6, 3);
            back.Name = "back";
            back.Size = new Size(40, 42);
            back.TabIndex = 23;
            back.UseVisualStyleBackColor = true;
            back.Click += back_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.ForeColor = Color.Red;
            label6.Location = new Point(84, 176);
            label6.Name = "label6";
            label6.Size = new Size(15, 20);
            label6.TabIndex = 24;
            label6.Text = "*";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.ForeColor = Color.Red;
            label7.Location = new Point(97, 214);
            label7.Name = "label7";
            label7.Size = new Size(15, 20);
            label7.TabIndex = 25;
            label7.Text = "*";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.ForeColor = Color.Red;
            label8.Location = new Point(107, 138);
            label8.Name = "label8";
            label8.Size = new Size(15, 20);
            label8.TabIndex = 26;
            label8.Text = "*";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.ForeColor = Color.Red;
            label9.Location = new Point(87, 97);
            label9.Name = "label9";
            label9.Size = new Size(15, 20);
            label9.TabIndex = 27;
            label9.Text = "*";
            // 
            // Form_addPatient
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(382, 353);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(back);
            Controls.Add(group);
            Controls.Add(label5);
            Controls.Add(valider);
            Controls.Add(textBoxName);
            Controls.Add(textBoxFirstname);
            Controls.Add(textBoxAge);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form_addPatient";
            Text = "Form_addPatient";
            group.ResumeLayout(false);
            group.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private RadioButton radioHomme;
        private RadioButton radioButton2;
        private Label label4;
        private TextBox textBoxAge;
        private TextBox textBoxFirstname;
        private TextBox textBoxName;
        private Button valider;
        private Label label5;
        private GroupBox group;
        private Button back;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
    }
}