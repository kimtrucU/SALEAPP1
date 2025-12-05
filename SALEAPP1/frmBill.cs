using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Windows.Forms;

namespace SALEAPP1
{
    public partial class frmBill : Form
    {
        string connectionString =
            "Data Source=LAPTOP-7UD2UJM0\\UKIMTRUC;Initial Catalog=LaptopPhoneStore;Integrated Security=True";

        public frmBill()
        {
            InitializeComponent();
        }

        private void frmBill_Load(object sender, EventArgs e)
        {
            LoadStaff();
            LoadCustomer();
            LoadProduct();
            LoadInvoiceList();
            ClearForm();
        }

        // ================= LOAD STAFF =================
        private void LoadStaff()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = "SELECT EmployeeID FROM EMPLOYEE";
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cboStaffID.DataSource = dt;
                cboStaffID.DisplayMember = "EmployeeID";
                cboStaffID.ValueMember = "EmployeeID";
                cboStaffID.SelectedIndex = -1;
            }
        }

        // ================= LOAD CUSTOMER =================
        private void LoadCustomer()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = "SELECT CustomerID FROM CUSTOMER";
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cboCustomerID.DataSource = dt;
                cboCustomerID.DisplayMember = "CustomerID";
                cboCustomerID.ValueMember = "CustomerID";
                cboCustomerID.SelectedIndex = -1;
            }
        }

        // ================= LOAD PRODUCT =================
        private void LoadProduct()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = "SELECT ProductID, ProductName, Price, QuantityInStock FROM PRODUCT";
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cboProductID.DataSource = dt;
                cboProductID.DisplayMember = "ProductID";
                cboProductID.ValueMember = "ProductID";
                cboProductID.SelectedIndex = -1;
            }
        }

        // ================= LOAD INVOICE LIST =================
        private void LoadInvoiceList()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = "SELECT OrderID FROM [ORDER]";
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cboSearchInvoiceID.DataSource = dt;
                cboSearchInvoiceID.DisplayMember = "OrderID";
                cboSearchInvoiceID.ValueMember = "OrderID";
                cboSearchInvoiceID.SelectedIndex = -1;
            }
        }

        // ================= PRODUCT SELECTED =================
        private void cboProductID_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboProductID.SelectedIndex < 0 || cboProductID.SelectedValue is DataRowView)
                return;

            txtProductName.Clear();
            txtUnitPrice.Clear();
            txtStock.Clear();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = "SELECT ProductName, Price, QuantityInStock FROM PRODUCT WHERE ProductID=@ID";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@ID", cboProductID.SelectedValue.ToString());

                conn.Open();
                SqlDataReader rd = cmd.ExecuteReader();

                if (rd.Read())
                {
                    txtProductName.Text = rd["ProductName"].ToString();
                    txtUnitPrice.Text = rd["Price"].ToString();
                    txtStock.Text = rd["QuantityInStock"].ToString();
                }
            }
        }

        // ================= STAFF SELECTED =================
        private void cboStaffID_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboStaffID.SelectedIndex < 0 || cboStaffID.SelectedValue is DataRowView)
                return;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = "SELECT LastName + ' ' + FirstName AS FullName FROM EMPLOYEE WHERE EmployeeID=@ID";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@ID", cboStaffID.SelectedValue.ToString());

                conn.Open();
                SqlDataReader rd = cmd.ExecuteReader();

                if (rd.Read())
                {
                    txtStaffName.Text = rd["FullName"].ToString();
                }
            }
        }

        // ================= CUSTOMER SELECTED =================
        private void cboCustomerID_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboCustomerID.SelectedIndex < 0 || cboCustomerID.SelectedValue is DataRowView)
                return;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql =
                    "SELECT FullName, Address, PhoneNumber FROM CUSTOMER WHERE CustomerID=@ID";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@ID", cboCustomerID.SelectedValue.ToString());

                conn.Open();
                SqlDataReader rd = cmd.ExecuteReader();

                if (rd.Read())
                {
                    txtCustomerName.Text = rd["FullName"].ToString();
                    txtAddress.Text = rd["Address"].ToString();
                    txtPhoneNumber.Text = rd["PhoneNumber"].ToString();
                }
            }
        }

        // ================= ADD PRODUCT =================
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cboProductID.SelectedIndex < 0)
            {
                MessageBox.Show("Please select a product!");
                return;
            }

            if (!int.TryParse(txtQuantity.Text, out int qty) || qty <= 0)
            {
                MessageBox.Show("Invalid quantity!");
                return;
            }

            int stock = int.Parse(txtStock.Text);
            if (qty > stock)
            {
                MessageBox.Show("Not enough stock!");
                return;
            }

            decimal price = decimal.Parse(txtUnitPrice.Text);
            decimal total = qty * price;

            if (dgvInvoiceDetails.DataSource == null)
            {
                DataTable dt = new DataTable();
                dt.Columns.Add("ProductID");
                dt.Columns.Add("ProductName");
                dt.Columns.Add("Quantity");
                dt.Columns.Add("UnitPrice");
                dt.Columns.Add("Total");

                dgvInvoiceDetails.DataSource = dt;
            }

            DataTable table = dgvInvoiceDetails.DataSource as DataTable;

            foreach (DataRow row in table.Rows)
            {
                if (row["ProductID"].ToString() == cboProductID.Text)
                {
                    int oldQty = Convert.ToInt32(row["Quantity"]);
                    int newQty = oldQty + qty;

                    if (newQty > stock)
                    {
                        MessageBox.Show("Not enough stock.");
                        return;
                    }

                    row["Quantity"] = newQty;
                    row["Total"] = newQty * price;

                    dgvInvoiceDetails.Refresh();
                    CalculateTotalAmount();
                    return;
                }
            }

            table.Rows.Add(cboProductID.Text, txtProductName.Text, qty, price, total);
            dgvInvoiceDetails.Refresh();
            CalculateTotalAmount();
        }

        // ================= CALCULATE TOTAL AMOUNT =================
        private void CalculateTotalAmount()
        {
            decimal total = 0;

            foreach (DataGridViewRow row in dgvInvoiceDetails.Rows)
            {
                if (row.IsNewRow) continue;
                total += Convert.ToDecimal(row.Cells["Total"].Value);
            }

            txtTotalAmount.Text = total.ToString();
        }

        // ================= SAVE INVOICE =================
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (dgvInvoiceDetails.Rows.Count <= 1)
            {
                MessageBox.Show("No invoice details!");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlTransaction trans = conn.BeginTransaction();

                try
                {
                    string sqlOrder =
                        @"INSERT INTO [ORDER] (CustomerID, EmployeeID, OrderDate, DeliveryDate)
                          VALUES (@C, @E, @D, NULL);
                          SELECT SCOPE_IDENTITY();";

                    SqlCommand cmdOrder = new SqlCommand(sqlOrder, conn, trans);
                    cmdOrder.Parameters.AddWithValue("@C", cboCustomerID.Text);
                    cmdOrder.Parameters.AddWithValue("@E", cboStaffID.Text);
                    cmdOrder.Parameters.AddWithValue("@D", dtpSaleDate.Value);

                    int orderID = Convert.ToInt32(cmdOrder.ExecuteScalar());

                    foreach (DataGridViewRow row in dgvInvoiceDetails.Rows)
                    {
                        if (row.IsNewRow) continue;

                        string sqlDetail =
                            @"INSERT INTO ORDER_DETAIL (OrderID, ProductID, Quantity)
                              VALUES (@O, @P, @Q)";

                        SqlCommand cmdDetail = new SqlCommand(sqlDetail, conn, trans);
                        cmdDetail.Parameters.AddWithValue("@O", orderID);
                        cmdDetail.Parameters.AddWithValue("@P", row.Cells["ProductID"].Value.ToString());
                        cmdDetail.Parameters.AddWithValue("@Q", Convert.ToInt32(row.Cells["Quantity"].Value));

                        cmdDetail.ExecuteNonQuery();
                    }

                    trans.Commit();
                    MessageBox.Show("Invoice saved successfully!");

                    LoadInvoiceList();
                    ClearForm();
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        // ================= FIND INVOICE =================
        private void btnFindInvoice_Click(object sender, EventArgs e)
        {
            if (cboSearchInvoiceID.SelectedIndex < 0)
            {
                MessageBox.Show("Select Invoice ID!");
                return;
            }

            int id = Convert.ToInt32(cboSearchInvoiceID.Text);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string sqlHeader =
                    @"SELECT o.OrderID, o.OrderDate, 
                             c.CustomerID, c.FullName, c.Address, c.PhoneNumber,
                             e.EmployeeID, e.LastName + ' ' + e.FirstName AS FullName
                      FROM [ORDER] o
                      JOIN CUSTOMER c ON o.CustomerID = c.CustomerID
                      JOIN EMPLOYEE e ON o.EmployeeID = e.EmployeeID
                      WHERE o.OrderID = @ID";

                SqlCommand cmd = new SqlCommand(sqlHeader, conn);
                cmd.Parameters.AddWithValue("@ID", id);
                SqlDataReader rd = cmd.ExecuteReader();

                if (rd.Read())
                {
                    txtInvoiceID.Text = rd["OrderID"].ToString();
                    dtpSaleDate.Value = Convert.ToDateTime(rd["OrderDate"]);

                    cboCustomerID.Text = rd["CustomerID"].ToString();
                    txtCustomerName.Text = rd["FullName"].ToString();
                    txtAddress.Text = rd["Address"].ToString();
                    txtPhoneNumber.Text = rd["PhoneNumber"].ToString();

                    cboStaffID.Text = rd["EmployeeID"].ToString();
                    txtStaffName.Text = rd["FullName"].ToString();
                }
                rd.Close();

                string sqlDetail =
                    @"SELECT d.ProductID, p.ProductName, d.Quantity, p.Price,
                             (d.Quantity * p.Price) AS Total
                      FROM ORDER_DETAIL d
                      JOIN PRODUCT p ON d.ProductID = p.ProductID
                      WHERE d.OrderID = @ID";

                SqlDataAdapter da = new SqlDataAdapter(sqlDetail, conn);
                da.SelectCommand.Parameters.AddWithValue("@ID", id);

                DataTable dt = new DataTable();
                da.Fill(dt);

                dt.Columns["Price"].ColumnName = "UnitPrice";

                dgvInvoiceDetails.DataSource = dt;
            }
        }

        // ================= CLEAR FORM =================
        private void ClearForm()
        {
            txtInvoiceID.Clear();
            txtStaffName.Clear();
            txtCustomerName.Clear();
            txtAddress.Clear();
            txtPhoneNumber.Clear();
            txtProductName.Clear();
            txtUnitPrice.Clear();
            txtStock.Clear();
            txtQuantity.Clear();
            txtTotalAmount.Clear();

            cboCustomerID.SelectedIndex = -1;
            cboStaffID.SelectedIndex = -1;
            cboProductID.SelectedIndex = -1;

            dgvInvoiceDetails.DataSource = null;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        // ================= PRINT =================
        PrintDocument printDocument = new PrintDocument();
        string printContent = "";

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtInvoiceID.Text))
            {
                MessageBox.Show("Save or load invoice first!");
                return;
            }

            printContent =
                "========= INVOICE =========\n\n" +
                $"Invoice ID: {txtInvoiceID.Text}\n" +
                $"Date: {dtpSaleDate.Value.ToShortDateString()}\n\n" +

                $"Customer ID: {cboCustomerID.Text}\n" +
                $"Customer Name: {txtCustomerName.Text}\n" +
                $"Address: {txtAddress.Text}\n" +
                $"Phone: {txtPhoneNumber.Text}\n\n" +

                $"Staff ID: {cboStaffID.Text}\n" +
                $"Staff Name: {txtStaffName.Text}\n\n" +

                "------ Invoice Details ------\n";

            foreach (DataGridViewRow row in dgvInvoiceDetails.Rows)
            {
                if (row.IsNewRow) continue;

                printContent +=
                    $"Product: {row.Cells["ProductName"].Value} \n" +
                    $"Qty: {row.Cells["Quantity"].Value}   " +
                    $"Price: {row.Cells["UnitPrice"].Value}   " +
                    $"Total: {row.Cells["Total"].Value}\n\n";
            }

            printContent += "\n============================\n";
            printContent += $"Total Amount: {txtTotalAmount.Text}\n";
            printContent += "============================\n";

            printDocument.PrintPage += PrintDocument_PrintPage;

            PrintPreviewDialog preview = new PrintPreviewDialog();
            preview.Document = printDocument;
            preview.Width = 900;
            preview.Height = 700;
            preview.ShowDialog();
        }

        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            e.Graphics.DrawString(printContent, new Font("Arial", 12), Brushes.Black, 50, 50);
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
