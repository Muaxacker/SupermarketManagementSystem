using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SupermarketManagementSystem
{
    public partial class ViewForm : Form
    {
        // Connection string read from App.config
        private readonly string connStr = ConfigurationManager.ConnectionStrings["SupermarketDBConnection"].ConnectionString;

        public ViewForm()
        {
            InitializeComponent();

            // Match each DataGridView column to its database column name
            colCode.DataPropertyName = "ItemCode";
            colName.DataPropertyName = "ItemName";
            colCategory.DataPropertyName = "ItemCategory";
            colBrand.DataPropertyName = "ItemBrand";
            colMeasurement.DataPropertyName = "ItemMeasurement";
            colQuantity.DataPropertyName = "Quantity";
            colUnitPrice.DataPropertyName = "UnitPrice";
            dgvRecords.AutoGenerateColumns = false;
        }

        // Loads rows from RecordTable using SqlDataAdapter + DataSet
        private void LoadRecords(string search, string category)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    string sql = @"SELECT ItemCode, ItemName, ItemCategory, ItemBrand, ItemMeasurement, Quantity, UnitPrice
                                   FROM RecordTable
                                   WHERE (@search = '' OR ItemCode LIKE @like OR ItemName LIKE @like OR ItemBrand LIKE @like)
                                     AND (@category = '' OR @category = 'All' OR ItemCategory = @category)";

                    SqlDataAdapter adapter = new SqlDataAdapter(sql, conn);
                    adapter.SelectCommand.Parameters.AddWithValue("@search", search);
                    adapter.SelectCommand.Parameters.AddWithValue("@like", "%" + search + "%");
                    adapter.SelectCommand.Parameters.AddWithValue("@category", category);

                    DataSet ds = new DataSet();
                    adapter.Fill(ds, "RecordTable");
                    dgvRecords.DataSource = ds.Tables["RecordTable"];
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // Runs when ViewForm opens
        private void ViewForm_Load(object sender, EventArgs e)
        {
            LoadRecords("", "");
        }

        // Filter button
        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadRecords(txtSearch.Text.Trim(), cmbCategory.Text);
        }

        // Refresh button (clears filter and reloads all rows)
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            cmbCategory.SelectedIndex = -1;
            LoadRecords("", "");
        }
    }
}
