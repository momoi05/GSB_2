using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Intrinsics.Arm;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using GSB_2.DAO;
using GSB_2.Models;

namespace GSB_2.Forms
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            Database db = new Database();
            try
            {
                var connection = db.GetConnection();
                connection.Open();
                MessageBox.Show(connection.State.ToString());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void button_login_Click(object sender, EventArgs e)
        {
            SHA256 sha256 = SHA256.Create();
            byte[] hasValue = sha256.ComputeHash(Encoding.UTF8.GetBytes(this.textBox_loginPassword.Text));
            string hashString = BitConverter.ToString(hasValue).Replace("-", "").ToLowerInvariant();
            //MessageBox.Show("login:" + this.textBox_loginEmail.Text + "password: " + this.textBox_loginPassword.Text + "hash: " + hashString);

            var email = this.textBox_loginEmail.Text;

            UserDAO userDAO = new UserDAO();
            User user = userDAO.Login(email, hashString);
            if (user != null && user.Role == true)
            {
                this.Hide();
                Form_admin formAdmin = new Form_admin();
                formAdmin.Show();
            }
            else if (user != null && user.Role == false)
            {
                this.Hide();
                Form_doctor formDoctor = new Form_doctor();
                formDoctor.Show();
            }
            else
            {
                MessageBox.Show("Incorrect email or password");
            }

        }

    }
}
