using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SupermarketManagementSystem
{
    public partial class ReportForm : Form
    {
        // Connection string read from App.config
        private readonly string connStr = ConfigurationManager.ConnectionStrings["SupermarketDBConnection"].ConnectionString;

        public ReportForm()
        {
            InitializeComponent();

            // Match each DataGridView column to its SQL column name
            colOrderId.DataPropertyName = "OrderID";
            colDate.DataPropertyName = "OrderDate";
            colItemName.DataPropertyName = "ItemName";
            colQuantity.DataPropertyName = "Quantity";
            colTotal.DataPropertyName = "TotalAmount";
            dgvReport.AutoGenerateColumns = false;

            if (cmbReportType.Items.Count > 0)
            {
                cmbReportType.SelectedIndex = 0;
            }
        }

        // Loads report data into dgvReport using SqlDataAdapter + DataSet
        private void GenerateReport()
        {
            string reportType = cmbReportType.Text;
            string sql;

            if (reportType == "Low Stock Items")
            {
                sql = "SELECT ItemCode AS OrderID, GETDATE() AS OrderDate, ItemName, Quantity, UnitPrice AS TotalAmount FROM RecordTable WHERE Quantity <= 10";
            }
            else if (reportType == "Sales by Date Range")
            {
                sql = "SELECT OrderID, OrderDate, ItemName, Quantity, TotalAmount FROM OrdersTable WHERE CAST(OrderDate AS DATE) BETWEEN @from AND @to";
            }
            else
            {
                sql = "SELECT OrderID, OrderDate, ItemName, Quantity, TotalAmount FROM OrdersTable WHERE CAST(OrderDate AS DATE) = CAST(GETDATE() AS DATE)";
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(sql, conn);
                    if (reportType == "Sales by Date Range")
                    {
                        adapter.SelectCommand.Parameters.AddWithValue("@from", dtpFrom.Value.Date);
                        adapter.SelectCommand.Parameters.AddWithValue("@to", dtpTo.Value.Date);
                    }

                    DataSet ds = new DataSet();
                    adapter.Fill(ds, "Report");
                    DataTable dt = ds.Tables["Report"];
                    dgvReport.DataSource = dt;

                    if (reportType == "Low Stock Items")
                    {
                        lblTotalOrders.Text = "Low Stock Items: " + dt.Rows.Count;
                        lblTotalSales.Text = "Threshold: <= 10";
                    }
                    else
                    {
                        decimal totalSales = 0;
                        foreach (DataRow row in dt.Rows)
                        {
                            totalSales += Convert.ToDecimal(row["TotalAmount"]);
                        }
                        lblTotalOrders.Text = "Total Orders: " + dt.Rows.Count;
                        lblTotalSales.Text = "Total Sales: $" + totalSales.ToString("0.00");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // Runs when ReportForm opens
        private void ReportForm_Load(object sender, EventArgs e)
        {
            GenerateReport();
        }

        // Generate Report button
        private void btnGenerate_Click(object sender, EventArgs e)
        {
            GenerateReport();
        }

        // Auto-refresh when dropdown changes
        private void cmbReportType_SelectedIndexChanged(object sender, EventArgs e)
        {
            GenerateReport();
        }

        private void dgvReport_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
