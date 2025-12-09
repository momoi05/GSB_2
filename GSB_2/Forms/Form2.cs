using System.Security.Cryptography;
using System.Text;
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
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

        }

        // Connexion via mdp et email
        private void button_login_Click(object sender, EventArgs e)
        {
            SHA256 sha256 = SHA256.Create();
            byte[] hasValue = sha256.ComputeHash(Encoding.UTF8.GetBytes(this.textBox_loginPassword.Text));
            string hashString = BitConverter.ToString(hasValue).Replace("-", "").ToLowerInvariant();
           
            var email = this.textBox_loginEmail.Text;

            UserDAO userDAO = new UserDAO();
            User user = userDAO.Login(email, hashString);
            var userId = user.UserId;
            if (user != null && user.Role == true)
            {
                this.Hide();
                Form_doctor formDoctor = new Form_doctor(userId);
                formDoctor.Show();
            }
            else if (user != null && user.Role == false)
            {
                this.Hide();
                Form_Labo formLabo = new Form_Labo(userId);
                formLabo.Show();
            }
            else
            {
                MessageBox.Show("Incorrect email or password");
            }
        }
    }
}
