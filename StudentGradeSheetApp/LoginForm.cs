using System;
using System.Windows.Forms;

namespace SDLabGradeSheet
{
    public partial class LoginForm : Form
    {
        private const string USERNAME = "SDlab";
        private const string PASSWORD = "12345";

        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text == USERNAME && txtPassword.Text == PASSWORD)
            {
                MainForm mainForm = new MainForm();
                mainForm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid credentials!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
