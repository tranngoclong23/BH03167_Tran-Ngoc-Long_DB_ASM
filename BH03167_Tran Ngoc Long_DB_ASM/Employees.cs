using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BH03167_Tran_Ngoc_Long_PCP_ASM1
{
    public partial class Employees : UserControl
    {
        public Employees()
        {
            InitializeComponent();
            if (UserSession.Role != "Manager")
            {
                MessageBox.Show("You do not have permission to access this screen!", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Parent?.Controls.Remove(this);
                return;
            }
            LoadCombos();
            LoadEmployee();
            GenerateNextEmployeeID();
        }

        private void LoadCombos()
        {
            try
            {
                cboRoleSearch.Items.Clear();
                cboRoleSearch.Items.Add("All Roles");
                cboRoleSearch.Items.Add("Manager");
                cboRoleSearch.Items.Add("Staff");
                cboRoleSearch.SelectedIndex = 0;

                cboRole.Items.Clear();
                cboRole.Items.Add("Manager");
                cboRole.Items.Add("Staff");
                cboRole.SelectedIndex = 0;
            }
            catch (Exception e)
            {
                MessageBox.Show("Error loading roles: " + e.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GenerateNextEmployeeID()
        {
            try
            {
                string query = "SELECT MAX(EmID) FROM Employees WHERE EmID LIKE 'EM%'";
                object result = DatabaseConnection.ExecuteScalar(query);

                if (result != null && result != DBNull.Value)
                {
                    string maxID = result.ToString();
                    string numberPart = maxID.Substring(2);
                    if (int.TryParse(numberPart, out int number))
                    {
                        number++;
                        txtEmID.Text = "EM" + number.ToString("D2");
                    }
                    else
                    {
                        txtEmID.Text = "EM00";
                    }
                }
                else
                {
                    txtEmID.Text = "EM00";
                }
                txtUser.Text = txtEmID.Text;
            }
            catch
            {
                txtEmID.Text = "EM00";
                txtUser.Text = "EM00";
            }
        }

        private void LoadEmployee()
        {
            string query = "SELECT EmID, EmName, Phone, Email, Salary, EmRole, EmStatus FROM Employees";
            dgvEmployees.DataSource = DatabaseConnection.ExecuteQuery(query);
        }

        private void ClearFields()
        {
            txtEmName.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtPass.Clear();
            rdoActive.Checked = true;
            cboRole.SelectedIndex = 0;
            GenerateNextEmployeeID();
            txtSearch.Clear();
            cboRoleSearch.SelectedIndex = 0;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtEmName.Text) || string.IsNullOrEmpty(txtPhone.Text))
            {
                MessageBox.Show("Please enter employee name and phone!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string role = cboRole.SelectedItem?.ToString() ?? "Staff";
            string status = rdoActive.Checked ? "Active" : "Inactive";
            string query = @"INSERT INTO Employees (EmID, EmName, Pass, Phone, Email, Salary, EmRole, EmStatus)
                            VALUES (@EmID, @Name, @Pass, @Phone, @Email, 9000000, @Role, @Status)";
            SqlParameter[] p =
            {
                new SqlParameter("@EmID", txtEmID.Text.Trim()),
                new SqlParameter("@Name", txtEmName.Text.Trim()),
                new SqlParameter("@Pass", txtPass.Text.Trim()),
                new SqlParameter("@Phone", txtPhone.Text.Trim()),
                new SqlParameter("@Email", txtEmail.Text.Trim()),
                new SqlParameter("@Role", role),
                new SqlParameter("@Status", status)
            };

            try
            {
                DatabaseConnection.ExecuteNonQuery(query, p);
                MessageBox.Show("Employee added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadEmployee();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding employee: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtEmID_TextChanged(object sender, EventArgs e)
        {
            txtUser.Text = txtEmID.Text;
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtEmID.Text))
            {
                MessageBox.Show("Please select an employee from table to edit!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string role = cboRole.SelectedItem?.ToString() ?? "Staff";
            string status = rdoActive.Checked ? "Active" : "Inactive";
            string query = @"UPDATE Employees
                            SET EmName = @Name, Phone = @Phone, Email = @Email, EmRole = @Role, EmStatus = @Status
                            WHERE EmID = @EmID";
            SqlParameter[] p =
            {
                new SqlParameter("@Name", txtEmName.Text.Trim()),
                new SqlParameter("@Phone", txtPhone.Text.Trim()),
                new SqlParameter("@Email", txtEmail.Text.Trim()),
                new SqlParameter("@Role", role),
                new SqlParameter("@Status", status),
                new SqlParameter("@EmID", txtEmID.Text.Trim())
            };

            try
            {
                DatabaseConnection.ExecuteNonQuery(query, p);
                MessageBox.Show("Employee updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadEmployee();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating employee: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtEmID.Text))
            {
                MessageBox.Show("Please select an employee from table to delete!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = @"DELETE FROM Employees
                            WHERE EmID = @EmID";
            SqlParameter[] p = { new SqlParameter("@EmID", txtEmID.Text.Trim()) };

            try
            {
                DatabaseConnection.ExecuteNonQuery(query, p);
                MessageBox.Show("Employee deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadEmployee();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting employee: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
            LoadEmployee();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();
            string query = @"SELECT EmID, EmName, Phone, Email, Salary, EmRole, EmStatus FROM Employees
                             WHERE (EmName LIKE @Keyword OR EmID LIKE @Keyword OR Phone LIKE @Keyword)";
            var sqlParams = new System.Collections.Generic.List<SqlParameter>
            {
                new SqlParameter("@Keyword", "%" + keyword + "%")
            };

            if (cboRoleSearch.SelectedItem != null && cboRoleSearch.SelectedItem.ToString() != "All Roles")
            {
                query += " AND EmRole = @Role";
                sqlParams.Add(new SqlParameter("@Role", cboRoleSearch.SelectedItem.ToString()));
            }
            dgvEmployees.DataSource = DatabaseConnection.ExecuteQuery(query, sqlParams.ToArray());
        }

        private void dgvEmployees_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvEmployees.Rows[e.RowIndex];
                txtEmID.Text = row.Cells["EmID"].Value.ToString();
                txtUser.Text = row.Cells["EmID"].Value.ToString();
                txtEmName.Text = row.Cells["EmName"].Value.ToString();
                txtPhone.Text = row.Cells["Phone"].Value?.ToString() ?? "";
                txtEmail.Text = row.Cells["Email"].Value?.ToString() ?? "";
                cboRole.Text = row.Cells["EmRole"].Value?.ToString() ?? "Staff";

                string status = row.Cells["EmStatus"].Value?.ToString() ?? "Active";
                if (status == "Active")
                {
                    rdoActive.Checked = true;
                }
                else
                {
                    rdoInactive.Checked = true;
                }
            }
        }

        private void txtUser_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
