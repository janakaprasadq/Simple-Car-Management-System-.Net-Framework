using CarManagementApp;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CarManagementSystem
{
    public partial class CarManagementForm : Form
    {
        public CarManagementForm()
        {
            InitializeComponent();
            LoadAllCars();
        }

        // LOAD ALL CARS
        private async void LoadAllCars()
        {
            try
            {
                string sql = "SELECT * FROM Cars ORDER BY regNo";
                DataTable dt = await Db.ExecuteQueryAsync(sql);
                dgvCars.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load cars.\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // SEARCH CAR BY REGNO
        private async void btnSearch_Click(object sender, EventArgs e)
        {
            if (txtSearchRegNo.Text.Trim() == "")
            {
                MessageBox.Show("Enter a Registration Number to search.",
                    "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string sql = "SELECT * FROM Cars WHERE regNo LIKE @r";

                DataTable dt = await Db.ExecuteQueryAsync(sql,
                    new SqlParameter("@r", "%" + txtSearchRegNo.Text.Trim() + "%"));

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("No car found with this Registration No.",
                        "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                dgvCars.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Search failed.\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // REFRESH LIST
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadAllCars();
            txtSearchRegNo.Clear();
        }

        // DELETE SELECTED ROW
        private async void btnDeleteSelected_Click(object sender, EventArgs e)
        {
            if (dgvCars.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a car from the list to delete.",
                    "Select Row", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string regNo = dgvCars.SelectedRows[0].Cells["regNo"].Value.ToString();

            if (MessageBox.Show(
                $"Are you sure you want to delete car '{regNo}'?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            ) != DialogResult.Yes)
                return;

            try
            {
                string sql = "DELETE FROM Cars WHERE regNo = @r";

                int rows = await Db.ExecuteNonQueryAsync(sql,
                    new SqlParameter("@r", regNo));

                if (rows > 0)
                {
                    MessageBox.Show("Car deleted successfully.", "Deleted",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadAllCars();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Delete failed.\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // EDIT SELECTED ROW
        private async void btnEditSelected_Click(object sender, EventArgs e)
        {
            if (dgvCars.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a car to edit.",
                    "Select Row", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string regNo = dgvCars.SelectedRows[0].Cells["regNo"].Value.ToString();

            CarRegistrationForm editForm = new CarRegistrationForm();
            await editForm.LoadCarDetails(regNo); // call custom method to load data
            editForm.ShowDialog();

            LoadAllCars(); // refresh after editing
        }

        // EXIT SCREEN
        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtSearchRegNo_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
