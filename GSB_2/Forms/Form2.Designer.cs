namespace GSB_2.Forms
{
    partial class Form2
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
            button_login = new Button();
            textBox_loginEmail = new TextBox();
            textBox_loginPassword = new TextBox();
            SuspendLayout();
            // 
            // button_login
            // 
            button_login.Location = new Point(337, 295);
            button_login.Name = "button_login";
            button_login.Size = new Size(94, 29);
            button_login.TabIndex = 0;
            button_login.Text = "login";
            button_login.UseMnemonic = false;
            button_login.UseVisualStyleBackColor = true;
            button_login.Click += button_login_Click;
            // 
            // textBox_loginEmail
            // 
            textBox_loginEmail.Location = new Point(319, 151);
            textBox_loginEmail.Name = "textBox_loginEmail";
            textBox_loginEmail.Size = new Size(384, 27);
            textBox_loginEmail.TabIndex = 1;
            // 
            // textBox_loginPassword
            // 
            textBox_loginPassword.Location = new Point(319, 222);
            textBox_loginPassword.Name = "textBox_loginPassword";
            textBox_loginPassword.Size = new Size(409, 27);
            textBox_loginPassword.TabIndex = 2;
            textBox_loginPassword.UseSystemPasswordChar = true;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(textBox_loginPassword);
            Controls.Add(textBox_loginEmail);
            Controls.Add(button_login);
            Name = "Form2";
            Text = "Form2";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button_login;
        private TextBox textBox_loginEmail;
        private TextBox textBox_loginPassword;
    }
}