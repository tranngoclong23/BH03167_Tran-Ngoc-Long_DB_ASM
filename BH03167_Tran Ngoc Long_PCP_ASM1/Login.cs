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
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {

        }

        private void object_dec239a5_7819_4133_9605_1d789aaf34a2_Load(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtLogin.Text.Trim();
            string password = txtPass.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both username and password!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = "SELECT EmID, EmName, EmRole FROM Employees WHERE EmID = @Name and Pass = @Pass";
            SqlParameter[] p =
            {
                new SqlParameter("@Name", username),
                new SqlParameter("@Pass", password)
            };

            DataTable dt = DatabaseConnection.ExecuteQuery(query, p);

            if (dt.Rows.Count > 0)
            {
                UserSession.EmployeeID = dt.Rows[0]["EmID"].ToString();
                UserSession.EmployeeName = dt.Rows[0]["EmName"].ToString();
                UserSession.Role = dt.Rows[0]["EmRole"].ToString();

                MessageBox.Show($"Login successful! Role: {UserSession.Role}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                GameStore gameStore = new GameStore();
                this.Hide();
                gameStore.ShowDialog();
                this.Close();
            }
            else
            {
                MessageBox.Show("Invalid username or password!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); 
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Close Application successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Application.Exit();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Register signIn = new Register();
            this.Hide();
            signIn.ShowDialog();
            this.Close();
        }
    }
}
