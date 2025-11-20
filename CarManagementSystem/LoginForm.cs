using CarManagementApp;
using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CarManagementSystem
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        // LOGIN BUTTON CLICK
        private async void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (username == "" || password == "")
            {
                MessageBox.Show("Please enter Username and Password.",
                    "Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string sql = "SELECT COUNT(*) FROM Logins WHERE username=@u AND passwordHash=@p";

            try
            {
                object result = await Db.ExecuteScalarAsync(
                    sql,
                    new SqlParameter("@u", username),
                    new SqlParameter("@p", password)
                );

                int count = Convert.ToInt32(result);

                if (count == 1)
                {
                    MessageBox.Show("Login Successful!",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.Hide();
                    DashboardForm dash = new DashboardForm(username);
                    dash.ShowDialog();
                    this.Show();
                }
                else
                {
                    MessageBox.Show("Invalid Username or Password.",
                        "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error connecting to database:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // CLEAR BUTTON
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtUsername.Clear();
            txtPassword.Clear();
            txtUsername.Focus();
        }

        // EXIT BUTTON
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
