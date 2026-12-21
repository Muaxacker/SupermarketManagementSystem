using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SupermarketManagementSystem
{
    public partial class ManageForm : Form
    {
        // Connection string read from App.config
        private readonly string connStr = ConfigurationManager.ConnectionStrings["SupermarketDBConnection"].ConnectionString;

        public ManageForm()
        {
            InitializeComponent();
        }

        // SAVE (Tab 1): Insert a new item into RecordTable
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtCode.Text.Trim() == "" || txtName.Text.Trim() == "" ||
                txtQuantity.Text.Trim() == "" || txtPrice.Text.Trim() == "")
            {
                MessageBox.Show("Please fill in all required fields.");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    string sql = @"INSERT INTO RecordTable (ItemCode, ItemName, ItemCategory, ItemBrand, ItemMeasurement, Quantity, UnitPrice)
                                   VALUES (@code, @name, @category, @brand, @measurement, @qty, @price)";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@code", txtCode.Text.Trim());
                    cmd.Parameters.AddWithValue("@name", txtName.Text.Trim());
                    cmd.Parameters.AddWithValue("@category", comboBoxCat.Text);
                    cmd.Parameters.AddWithValue("@brand", txtBrand.Text.Trim());
                    cmd.Parameters.AddWithValue("@measurement", comboBoxMesurmnt.Text);
                    cmd.Parameters.AddWithValue("@qty", Convert.ToInt32(txtQuantity.Text));
                    cmd.Parameters.AddWithValue("@price", Convert.ToDecimal(txtPrice.Text));

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Record saved successfully!", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnClearForm_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // CLEAR (Tab 1): Clear Record Item fields
        private void btnClearForm_Click(object sender, EventArgs e)
        {
            txtCode.Clear();
            txtName.Clear();
            comboBoxCat.SelectedIndex = -1;
            txtBrand.Clear();
            comboBoxMesurmnt.SelectedIndex = -1;
            txtQuantity.Clear();
            txtPrice.Clear();
            txtCode.Focus();
        }

        // SEARCH (Tab 2): Find an item by ItemCode using SqlDataReader
        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (txtCode1.Text.Trim() == "")
            {
                MessageBox.Show("Please enter an Item Code to search.");
                txtCode1.Focus();
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("SELECT * FROM RecordTable WHERE ItemCode = @code", conn);
                    cmd.Parameters.AddWithValue("@code", txtCode1.Text.Trim());

                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        txtname1.Text = reader["ItemName"].ToString();
                        comboBoxCat1.Text = reader["ItemCategory"].ToString();
                        txtBrand1.Text = reader["ItemBrand"].ToString();
                        comboBoxMesurment1.Text = reader["ItemMeasurement"].ToString();
                        txtQuantity1.Text = reader["Quantity"].ToString();
                        txtPrice1.Text = reader["UnitPrice"].ToString();
                    }
                    else
                    {
                        MessageBox.Show("No record found with that Item Code.");
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // UPDATE (Tab 2): Save changes to an existing item in RecordTable
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtCode1.Text.Trim() == "")
            {
                MessageBox.Show("Please search for an item first.");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    string sql = @"UPDATE RecordTable
                                   SET ItemName = @name, ItemCategory = @category, ItemBrand = @brand,
                                       ItemMeasurement = @measurement, Quantity = @qty, UnitPrice = @price
                                   WHERE ItemCode = @code";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@code", txtCode1.Text.Trim());
                    cmd.Parameters.AddWithValue("@name", txtname1.Text.Trim());
                    cmd.Parameters.AddWithValue("@category", comboBoxCat1.Text);
                    cmd.Parameters.AddWithValue("@brand", txtBrand1.Text.Trim());
                    cmd.Parameters.AddWithValue("@measurement", comboBoxMesurment1.Text);
                    cmd.Parameters.AddWithValue("@qty", Convert.ToInt32(txtQuantity1.Text));
                    cmd.Parameters.AddWithValue("@price", Convert.ToDecimal(txtPrice1.Text));

                    int rows = cmd.ExecuteNonQuery();
                    if (rows > 0)
                        MessageBox.Show("Record updated successfully!", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    else
                        MessageBox.Show("No record found with that Item Code.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // DELETE (Tab 2): Remove an item from RecordTable
        private void btnDeleteRecord_Click(object sender, EventArgs e)
        {
            if (txtCode1.Text.Trim() == "")
            {
                MessageBox.Show("Please enter an Item Code to delete.");
                txtCode1.Focus();
                return;
            }

            DialogResult confirm = MessageBox.Show("Are you sure you want to delete item " + txtCode1.Text + "?",
                                                   "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("DELETE FROM RecordTable WHERE ItemCode = @code", conn);
                    cmd.Parameters.AddWithValue("@code", txtCode1.Text.Trim());

                    int rows = cmd.ExecuteNonQuery();
                    if (rows > 0)
                    {
                        MessageBox.Show("Record deleted successfully.");
                        btnClear_Click(sender, e);
                    }
                    else
                    {
                        MessageBox.Show("No record found with that Item Code.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // CLEAR (Tab 2): Clear Update / Delete fields
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtCode1.Clear();
            txtname1.Clear();
            comboBoxCat1.SelectedIndex = -1;
            txtBrand1.Clear();
            comboBoxMesurment1.SelectedIndex = -1;
            txtQuantity1.Clear();
            txtPrice1.Clear();
            txtCode1.Focus();
        }
    }
}
