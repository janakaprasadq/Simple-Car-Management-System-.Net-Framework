using CarManagementApp;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CarManagementSystem
{
    public partial class CarRegistrationForm : Form
    {
        public CarRegistrationForm()
        {
            InitializeComponent();
            LoadRegNumbers();

            // Attach dropdown events
            cmbRegNo.SelectedIndexChanged += cmbRegNo_SelectedIndexChanged;
            cmbRegNo.TextChanged += cmbRegNo_TextChanged;

            Placeholder.SetPlaceholder(txtMake, "Enter make (brand)...");
            Placeholder.SetPlaceholder(txtModel, "Enter model...");
            Placeholder.SetPlaceholder(txtYear, "Manufacture year (e.g., 2018)");
            Placeholder.SetPlaceholder(txtColor, "Optional");
            Placeholder.SetPlaceholder(txtOwnerName, "Owner full name");
            Placeholder.SetPlaceholder(txtOwnerPhone, "07X-XXXXXXX");
        }

        public static class Placeholder
        {
            [DllImport("user32.dll", CharSet = CharSet.Auto)]
            private static extern Int32 SendMessage(IntPtr hWnd, int msg, int wParam, string lParam);

            private const int EM_SETCUEBANNER = 0x1501;

            public static void SetPlaceholder(TextBox textBox, string hintText)
            {
                SendMessage(textBox.Handle, EM_SETCUEBANNER, 0, hintText);
            }
        }


        // LOAD ALL REGISTERED CAR NUMBERS
        private async void LoadRegNumbers()
        {
            try
            {
                string sql = "SELECT regNo FROM Cars ORDER BY regNo";
                DataTable dt = await Db.ExecuteQueryAsync(sql);

                cmbRegNo.Items.Clear();

                foreach (DataRow row in dt.Rows)
                    cmbRegNo.Items.Add(row["regNo"].ToString());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading Reg Nos:\n" + ex.Message);
            }
        }

        // AUTO-FILL WHEN USER TYPES / SELECTS REGNO
        private async void cmbRegNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            await LoadCarDetails(cmbRegNo.Text.Trim());
        }

        private async void cmbRegNo_TextChanged(object sender, EventArgs e)
        {
            string regNo = cmbRegNo.Text.Trim();

            // If user is typing a REGNO that exists → load it
            if (cmbRegNo.Items.Contains(regNo))
            {
                await LoadCarDetails(regNo);
            }
            else
            {
                // New regno → clear form but KEEP regno
                ClearFields(false);
            }
        }

        // LOAD CAR DETAILS FROM DATABASE
        public async Task LoadCarDetails(string regNo)
        {
            if (string.IsNullOrWhiteSpace(regNo))
                return;

            string sql = "SELECT * FROM Cars WHERE regNo LIKE @reg + '%'";

            try
            {
                DataTable dt = await Db.ExecuteQueryAsync(sql,
                    new SqlParameter("@reg", regNo));

                if (dt.Rows.Count == 0)
                {
                    ClearFields(false);
                    return;
                }

                var row = dt.Rows[0];

                cmbRegNo.Text = row["regNo"].ToString();
                cmbRegNo.Enabled = false;

                txtMake.Text = row["make"].ToString();
                txtModel.Text = row["model"].ToString();
                txtYear.Text = row["manufactureYear"].ToString();
                txtColor.Text = row["color"].ToString();
                txtOwnerName.Text = row["ownerName"].ToString();
                txtOwnerPhone.Text = row["ownerPhone"].ToString();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading car details:\n" + ex.Message);
            }
        }

        // VALIDATION
        private bool ValidateFields()
        {
            if (cmbRegNo.Text.Trim() == "" ||
                txtMake.Text.Trim() == "" ||
                txtModel.Text.Trim() == "" ||
                txtYear.Text.Trim() == "" ||
                txtOwnerName.Text.Trim() == "")
            {
                MessageBox.Show("Please fill all required fields.");
                return false;
            }

            if (!int.TryParse(txtYear.Text.Trim(), out _))
            {
                MessageBox.Show("Manufacture Year must be a number.");
                return false;
            }

            return true;
        }

        // SAVE (INSERT)
        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateFields()) return;

            string sql = @"INSERT INTO Cars 
                (regNo, make, model, manufactureYear, color, ownerName, ownerPhone)
                VALUES (@r, @m, @mo, @y, @c, @on, @op)";

            try
            {
                await Db.ExecuteNonQueryAsync(sql,
                    new SqlParameter("@r", cmbRegNo.Text.Trim()),
                    new SqlParameter("@m", txtMake.Text.Trim()),
                    new SqlParameter("@mo", txtModel.Text.Trim()),
                    new SqlParameter("@y", int.Parse(txtYear.Text.Trim())),
                    new SqlParameter("@c", txtColor.Text.Trim()),
                    new SqlParameter("@on", txtOwnerName.Text.Trim()),
                    new SqlParameter("@op", txtOwnerPhone.Text.Trim())
                );

                MessageBox.Show("Car saved successfully.");
                ClearFields(true);
                LoadRegNumbers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving car:\n" + ex.Message);
            }
        }

        // UPDATE
        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!ValidateFields()) return;

            string sql = @"UPDATE Cars SET
                make=@m,
                model=@mo,
                manufactureYear=@y,
                color=@c,
                ownerName=@on,
                ownerPhone=@op
                WHERE regNo=@r";

            try
            {
                await Db.ExecuteNonQueryAsync(sql,
                    new SqlParameter("@r", cmbRegNo.Text.Trim()),
                    new SqlParameter("@m", txtMake.Text.Trim()),
                    new SqlParameter("@mo", txtModel.Text.Trim()),
                    new SqlParameter("@y", int.Parse(txtYear.Text.Trim())),
                    new SqlParameter("@c", txtColor.Text.Trim()),
                    new SqlParameter("@on", txtOwnerName.Text.Trim()),
                    new SqlParameter("@op", txtOwnerPhone.Text.Trim())
                );

                MessageBox.Show("Car updated successfully.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating car:\n" + ex.Message);
            }
        }

        // DELETE
        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (cmbRegNo.Text.Trim() == "")
            {
                MessageBox.Show("Select a Registration No to delete.");
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this car?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                != DialogResult.Yes) return;

            string sql = "DELETE FROM Cars WHERE regNo=@r";

            try
            {
                await Db.ExecuteNonQueryAsync(sql,
                    new SqlParameter("@r", cmbRegNo.Text.Trim()));

                MessageBox.Show("Car deleted successfully.");
                ClearFields(true);
                LoadRegNumbers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting car:\n" + ex.Message);
            }
        }

        // CLEAR
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields(true);
        }

        private void ClearFields(bool clearRegNo = false)
        {
            if (clearRegNo)
            {
                cmbRegNo.Text = "";
                cmbRegNo.Enabled = true;
            }
                
            txtMake.Clear();
            txtModel.Clear();
            txtYear.Clear();
            txtColor.Clear();
            txtOwnerName.Clear();
            txtOwnerPhone.Clear();
        }

        // EXIT
        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
