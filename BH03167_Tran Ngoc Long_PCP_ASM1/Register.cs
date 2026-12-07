using System;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;

namespace BH03167_Tran_Ngoc_Long_PCP_ASM1
{
    public partial class Register : Form
    {
        private const string ManagerSecretKey = "ADMIN2026";

        public string CreatedEmployeeID { get; private set; }

        public Register()
        {
            InitializeComponent();
            LoadRoles();
        }

        private void LoadRoles()
        {
            cboRole.Items.Clear();
            cboRole.Items.Add("Staff");
            cboRole.Items.Add("Manager");
            cboRole.SelectedIndex = 0;
        }

        private string GenerateNextEmployeeID()
        {
            try
            {
                string query = "SELECT TOP 1 EmID FROM Employees WHERE EmID LIKE 'EM%' ORDER BY LEN(EmID) DESC, EmID DESC";
                object result = DatabaseConnection.ExecuteScalar(query);

                if (result != null && result != DBNull.Value)
                {
                    string maxID = result.ToString().Trim();
                    string numberPart = maxID.Length > 2 ? maxID.Substring(2) : "";
                    if (int.TryParse(numberPart, out int number))
                    {
                        number++;
                        return "EM" + number.ToString("D2");
                    }
                }
            }
            catch
            {
                // Fallback when database cannot be queried at design/init time
            }

            return "EM00";
        }

        private void cboRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedRole = cboRole.SelectedItem?.ToString() ?? "Staff";
            txtUsername.Text = GenerateNextEmployeeID();

            bool isManager = selectedRole == "Manager";
            txtPassword.Text = isManager ? "000" : "123";

            lblManagerKey.Visible = isManager;
            txtManagerKey.Visible = isManager;
            if (!isManager)
            {
                txtManagerKey.Clear();
            }
        }

        private void btnSignUp_Click(object sender, EventArgs e)
        {
            string fullName = txtFullName.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();
            string selectedRole = cboRole.SelectedItem?.ToString() ?? "Staff";
            bool isManager = selectedRole == "Manager";

            if (string.IsNullOrEmpty(fullName))
            {
                MessageBox.Show("Please enter Full Name!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFullName.Focus();
                return;
            }

            if (string.IsNullOrEmpty(phone) || !phone.All(char.IsDigit) || phone.Length < 9 || phone.Length > 10)
            {
                MessageBox.Show("Please enter a valid phone number (9-10 digits)!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPhone.Focus();
                return;
            }

            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter Password!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            if (isManager && txtManagerKey.Text.Trim() != ManagerSecretKey)
            {
                MessageBox.Show("Invalid Manager Key!", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtManagerKey.Focus();
                txtManagerKey.SelectAll();
                return;
            }

            string emID = GenerateNextEmployeeID();
            string dbRole = isManager ? "Admin" : "Staff";
            decimal defaultSalary = isManager ? 10000000m : 9000000m;

            string query = @"INSERT INTO Employees (EmID, EmName, Pass, Phone, Email, Salary, EmRole, EmStatus)
                             VALUES (@EmID, @EmName, @Pass, @Phone, @Email, @Salary, @EmRole, 'Active')";

            SqlParameter[] parameters =
            {
                new SqlParameter("@EmID", emID),
                new SqlParameter("@EmName", fullName),
                new SqlParameter("@Pass", password),
                new SqlParameter("@Phone", phone),
                new SqlParameter("@Email", string.IsNullOrEmpty(email) ? (object)DBNull.Value : email),
                new SqlParameter("@Salary", defaultSalary),
                new SqlParameter("@EmRole", dbRole)
            };

            try
            {
                DatabaseConnection.ExecuteNonQuery(query, parameters);
                CreatedEmployeeID = emID;
                MessageBox.Show($"Account created successfully!\nUsername: {emID}\nRole: {selectedRole}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                Login login = new Login();
                this.Hide();
                login.ShowDialog();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error creating account: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
