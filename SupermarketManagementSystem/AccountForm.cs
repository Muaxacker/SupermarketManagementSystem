using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SupermarketManagementSystem
{
    public partial class AccountForm : Form
    {
        // Connection string read from App.config
        private readonly string connStr = ConfigurationManager.ConnectionStrings["SupermarketDBConnection"].ConnectionString;

        public AccountForm()
        {
            InitializeComponent();
        }

        // ADD: Insert a new user into LoginTable with the UserID typed by the user
        private void btnAddAccount_Click(object sender, EventArgs e)
        {
            if (txtAddUserId.Text.Trim() == "" || txtAddUserName.Text.Trim() == "" || txtAddPassword.Text == "")
            {
                MessageBox.Show("Please enter User ID, User Name, and Password.");
                return;
            }

            if (!int.TryParse(txtAddUserId.Text.Trim(), out int userId))
            {
                MessageBox.Show("User ID must be a number.");
                txtAddUserId.Focus();
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    string sql = "INSERT INTO LoginTable (UserID, Username, Password) VALUES (@id, @username, @password)";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@id", userId);
                    cmd.Parameters.AddWithValue("@username", txtAddUserName.Text.Trim());
                    cmd.Parameters.AddWithValue("@password", txtAddPassword.Text);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Account added successfully! User ID: " + userId);
                txtAddUserId.Clear();
                txtAddUserName.Clear();
                txtAddPassword.Clear();
                txtAddUserId.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // SEARCH: Find a user by UserID or Username using SqlDataReader
        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (txtSearchUserId.Text.Trim() == "" && txtSearchUserName.Text.Trim() == "")
            {
                MessageBox.Show("Enter a User ID or User Name to search.");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    SqlCommand cmd;

                    if (txtSearchUserId.Text.Trim() != "")
                    {
                        cmd = new SqlCommand("SELECT UserID, Username, Password FROM LoginTable WHERE UserID = @id", conn);
                        cmd.Parameters.AddWithValue("@id", txtSearchUserId.Text.Trim());
                    }
                    else
                    {
                        cmd = new SqlCommand("SELECT UserID, Username, Password FROM LoginTable WHERE Username = @username", conn);
                        cmd.Parameters.AddWithValue("@username", txtSearchUserName.Text.Trim());
                    }

                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        txtSearchUserId.Text = reader["UserID"].ToString();
                        txtSearchUserName.Text = reader["Username"].ToString();
                        txtSearchPassword.Text = reader["Password"].ToString();
                        txtNewPassword.Clear();
                        txtConfirmPassword.Clear();
                    }
                    else
                    {
                        MessageBox.Show("Account not found.");
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // UPDATE: Change username and password in LoginTable
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtSearchUserId.Text.Trim() == "")
            {
                MessageBox.Show("Please search for an account first.");
                return;
            }

            if (txtNewPassword.Text == "" || txtNewPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("New Password and Confirm Password must match.");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    string sql = "UPDATE LoginTable SET Username = @username, Password = @password WHERE UserID = @id";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@username", txtSearchUserName.Text.Trim());
                    cmd.Parameters.AddWithValue("@password", txtNewPassword.Text);
                    cmd.Parameters.AddWithValue("@id", txtSearchUserId.Text.Trim());

                    int rows = cmd.ExecuteNonQuery();
                    if (rows > 0)
                    {
                        MessageBox.Show("Account updated successfully!");
                        txtSearchPassword.Text = txtNewPassword.Text;
                        txtNewPassword.Clear();
                        txtConfirmPassword.Clear();
                    }
                    else
                    {
                        MessageBox.Show("Account not found.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // DELETE: Remove an account from LoginTable
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtSearchUserId.Text.Trim() == "")
            {
                MessageBox.Show("Please enter a User ID to delete.");
                return;
            }

            DialogResult confirm = MessageBox.Show("Are you sure you want to delete User ID " + txtSearchUserId.Text + "?",
                                                   "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("DELETE FROM LoginTable WHERE UserID = @id", conn);
                    cmd.Parameters.AddWithValue("@id", txtSearchUserId.Text.Trim());

                    int rows = cmd.ExecuteNonQuery();
                    if (rows > 0)
                    {
                        MessageBox.Show("Account deleted successfully.");
                        btnClearForm_Click(sender, e);
                    }
                    else
                    {
                        MessageBox.Show("Account not found.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // CLEAR: Reset all textboxes on the form
        private void btnClearForm_Click(object sender, EventArgs e)
        {
            txtAddUserId.Clear();
            txtAddUserName.Clear();
            txtAddPassword.Clear();
            txtSearchUserId.Clear();
            txtSearchUserName.Clear();
            txtSearchPassword.Clear();
            txtNewPassword.Clear();
            txtConfirmPassword.Clear();
        }

        private void panelAddCard_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
