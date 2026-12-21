using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SupermarketManagementSystem
{
    public partial class SellOrederForm : Form
    {
        // Connection string read from App.config
        private readonly string connStr = ConfigurationManager.ConnectionStrings["SupermarketDBConnection"].ConnectionString;

        private int availableStock = 0;

        public SellOrederForm()
        {
            InitializeComponent();
        }

        // Recalculate grand total from all rows in the cart grid
        private void UpdateTotal()
        {
            decimal total = 0;
            foreach (DataGridViewRow row in dgvCart.Rows)
            {
                total += Convert.ToDecimal(row.Cells["colSubtotal"].Value);
            }
            lblTotalAmount.Text = "$" + total.ToString("0.00");
        }

        // Clear item lookup inputs
        private void ClearItemBox()
        {
            txtItemCode.Clear();
            txtItemName.Clear();
            txtUnitPrice.Clear();
            numQuantity.Value = 1;
            availableStock = 0;
            txtItemCode.Focus();
        }

        // FIND: Look up item name, price, and stock from RecordTable
        private void btnFindItem_Click(object sender, EventArgs e)
        {
            if (txtItemCode.Text.Trim() == "")
            {
                MessageBox.Show("Please enter an Item Code.");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("SELECT ItemName, UnitPrice, Quantity FROM RecordTable WHERE ItemCode = @code", conn);
                    cmd.Parameters.AddWithValue("@code", txtItemCode.Text.Trim());

                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        txtItemName.Text = reader["ItemName"].ToString();
                        txtUnitPrice.Text = Convert.ToDecimal(reader["UnitPrice"]).ToString("0.00");
                        availableStock = Convert.ToInt32(reader["Quantity"]);
                        numQuantity.Value = 1;
                    }
                    else
                    {
                        MessageBox.Show("Item not found.");
                        ClearItemBox();
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // ADD TO CART: Put selected item into the cart DataGridView
        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            if (txtItemName.Text == "")
            {
                MessageBox.Show("Please find an item first.");
                return;
            }

            int qty = (int)numQuantity.Value;
            if (qty > availableStock)
            {
                MessageBox.Show("Not enough stock. Available: " + availableStock);
                return;
            }

            string code = txtItemCode.Text.Trim();
            string name = txtItemName.Text;
            decimal price = Convert.ToDecimal(txtUnitPrice.Text);
            decimal subtotal = price * qty;

            dgvCart.Rows.Add(code, name, price.ToString("0.00"), qty, subtotal.ToString("0.00"));
            UpdateTotal();
            ClearItemBox();
        }

        // REMOVE: Delete selected row from the cart
        private void btnRemoveItem_Click(object sender, EventArgs e)
        {
            if (dgvCart.SelectedRows.Count > 0)
            {
                dgvCart.Rows.Remove(dgvCart.SelectedRows[0]);
                UpdateTotal();
            }
        }

        // CLEAR CART: Remove all rows from the cart
        private void btnClearCart_Click(object sender, EventArgs e)
        {
            dgvCart.Rows.Clear();
            UpdateTotal();
        }

        // COMPLETE SALE: Subtract stock from RecordTable and save into OrdersTable
        private void btnCheckout_Click(object sender, EventArgs e)
        {
            if (dgvCart.Rows.Count == 0)
            {
                MessageBox.Show("Cart is empty.");
                return;
            }

            string totalText = lblTotalAmount.Text;

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    foreach (DataGridViewRow row in dgvCart.Rows)
                    {
                        string code = row.Cells["colCode"].Value.ToString();
                        string name = row.Cells["colName"].Value.ToString();
                        decimal price = Convert.ToDecimal(row.Cells["colPrice"].Value);
                        int qty = Convert.ToInt32(row.Cells["colQty"].Value);
                        decimal subtotal = Convert.ToDecimal(row.Cells["colSubtotal"].Value);

                        // 1. Reduce stock in RecordTable
                        SqlCommand stockCmd = new SqlCommand("UPDATE RecordTable SET Quantity = Quantity - @qty WHERE ItemCode = @code", conn);
                        stockCmd.Parameters.AddWithValue("@qty", qty);
                        stockCmd.Parameters.AddWithValue("@code", code);
                        stockCmd.ExecuteNonQuery();

                        // 2. Save order in OrdersTable
                        string insertSql = @"INSERT INTO OrdersTable (OrderDate, ItemCode, ItemName, UnitPrice, Quantity, TotalAmount)
                                             VALUES (GETDATE(), @code, @name, @price, @qty, @total)";
                        SqlCommand orderCmd = new SqlCommand(insertSql, conn);
                        orderCmd.Parameters.AddWithValue("@code", code);
                        orderCmd.Parameters.AddWithValue("@name", name);
                        orderCmd.Parameters.AddWithValue("@price", price);
                        orderCmd.Parameters.AddWithValue("@qty", qty);
                        orderCmd.Parameters.AddWithValue("@total", subtotal);
                        orderCmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Sale completed! Total: " + totalText, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dgvCart.Rows.Clear();
                UpdateTotal();
                ClearItemBox();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Checkout failed: " + ex.Message);
            }
        }
    }
}
