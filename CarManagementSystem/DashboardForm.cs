using System;
using System.Windows.Forms;

namespace CarManagementSystem
{
    public partial class DashboardForm : Form
    {
        private string _username;

        // Updated constructor to accept username
        public DashboardForm(string username)
        {
            InitializeComponent();
            _username = username;
        }

        // Default constructor (needed for Designer)
        public DashboardForm()
        {
            InitializeComponent();
        }

        // When Dashboard loads, show username
        private void DashboardForm_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = "Welcome, " + _username;
        }

        // Register Car button event
        private void btnRegisterCar_Click(object sender, EventArgs e)
        {
            CarRegistrationForm regForm = new CarRegistrationForm();
            regForm.ShowDialog();
        }

        // Manage Cars button event
        private void btnManageCars_Click(object sender, EventArgs e)
        {
            CarManagementForm manageForm = new CarManagementForm();
            manageForm.ShowDialog();
        }

        // Logout link
        private void lnkLogout_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            LoginForm login = new LoginForm();
            login.Show();
            this.Close();
        }

        // Exit button
        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to exit?",
                "Confirm Exit",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
                Application.Exit();
        }
    }
}
