using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace SALEAPP1
{
    public partial class frmStaff : Form
    {
        string connectionString =
            "Data Source=LAPTOP-7UD2UJM0\\UKIMTRUC;Initial Catalog=LaptopPhoneStore;Integrated Security=True;";

        public frmStaff()
        {
            InitializeComponent();
            LoadData();
        }

        // ============================================================
        // LOAD DATA
        // ============================================================
        private void LoadData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = @"
                        SELECT EmployeeID, LastName, FirstName, Gender, BirthDate,
                               Address, PhoneNumber, PhotoPath
                        FROM EMPLOYEE";

                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    datView.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading employees: " + ex.Message);
            }
        }

        // ============================================================
        // SAVE IMAGE SAFE
        // ============================================================
        private string SaveImageAndGetRelativePath(PictureBox pic, string id)
        {
            try
            {
                if (pic == null || pic.Image == null || pic.Tag == null)
                    return null;

                string srcPath = pic.Tag.ToString();
                if (!File.Exists(srcPath)) return null;

                string imagesDir = Path.Combine(Application.StartupPath, "Images");
                if (!Directory.Exists(imagesDir))
                    Directory.CreateDirectory(imagesDir);

                string ext = Path.GetExtension(srcPath);
                string fileName = $"{id}_{Path.GetFileNameWithoutExtension(srcPath)}{ext}";
                string destPath = Path.Combine(imagesDir, fileName);

                File.Copy(srcPath, destPath, true);

                return Path.Combine("Images", fileName);
            }
            catch
            {
                return null;
            }
        }

        // ============================================================
        // ADD EMPLOYEE
        // ============================================================
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmployeeID.Text) ||
                string.IsNullOrWhiteSpace(txtLastName.Text) ||
                string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                MessageBox.Show("Please fill all required fields.");
                return;
            }

            if (!rdoMale.Checked && !rdoFemale.Checked)
            {
                MessageBox.Show("Please select gender.");
                return;
            }

            if (!string.IsNullOrWhiteSpace(txtPhoneNumber.Text) &&
                !Regex.IsMatch(txtPhoneNumber.Text.Trim(), @"^\d{9,11}$"))
            {
                MessageBox.Show("Phone number must be 9–11 digits.");
                return;
            }

            if (picPhoto.Image == null)
            {
                MessageBox.Show("Please choose an image.");
                return;
            }

            string id = txtEmployeeID.Text.Trim();
            string lastName = txtLastName.Text.Trim();
            string firstName = txtFirstName.Text.Trim();
            bool gender = rdoMale.Checked;
            DateTime dob = dtpDateOfBirth.Value;
            string address = txtAddress.Text.Trim();
            string phone = txtPhoneNumber.Text.Trim();

            string image = SaveImageAndGetRelativePath(picPhoto, id);

            string sqlCheck = "SELECT COUNT(*) FROM EMPLOYEE WHERE EmployeeID=@ID";
            string sqlInsert = @"
                INSERT INTO EMPLOYEE 
                (EmployeeID, LastName, FirstName, Gender, BirthDate, Address, PhoneNumber, PhotoPath)
                VALUES (@ID, @LastName, @FirstName, @Gender, @BirthDate, @Address, @Phone, @Image)";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    using (SqlCommand cmdCheck = new SqlCommand(sqlCheck, conn))
                    {
                        cmdCheck.Parameters.AddWithValue("@ID", id);
                        if (Convert.ToInt32(cmdCheck.ExecuteScalar()) > 0)
                        {
                            MessageBox.Show("Employee ID already exists.");
                            return;
                        }
                    }

                    using (SqlCommand cmd = new SqlCommand(sqlInsert, conn))
                    {
                        cmd.Parameters.AddWithValue("@ID", id);
                        cmd.Parameters.AddWithValue("@LastName", lastName);
                        cmd.Parameters.AddWithValue("@FirstName", firstName);
                        cmd.Parameters.AddWithValue("@Gender", gender);
                        cmd.Parameters.AddWithValue("@BirthDate", dob);
                        cmd.Parameters.AddWithValue("@Address", (object)address ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@Phone", (object)phone ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@Image", image);

                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Employee added successfully!");
                    LoadData();
                    ClearInputs();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Add error: " + ex.Message);
            }
        }

        // ============================================================
        // EDIT EMPLOYEE
        // ============================================================
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmployeeID.Text))
            {
                MessageBox.Show("Select an employee first.");
                return;
            }

            string id = txtEmployeeID.Text.Trim();
            string lastName = txtLastName.Text.Trim();
            string firstName = txtFirstName.Text.Trim();
            bool gender = rdoMale.Checked;
            DateTime dob = dtpDateOfBirth.Value;
            string address = txtAddress.Text.Trim();
            string phone = txtPhoneNumber.Text.Trim();

            string image = SaveImageAndGetRelativePath(picPhoto, id);

            string sql = @"
                UPDATE EMPLOYEE SET
                    LastName=@LastName,
                    FirstName=@FirstName,
                    Gender=@Gender,
                    BirthDate=@BirthDate,
                    Address=@Address,
                    PhoneNumber=@Phone,
                    PhotoPath=@Image
                WHERE EmployeeID=@ID";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@ID", id);
                    cmd.Parameters.AddWithValue("@LastName", lastName);
                    cmd.Parameters.AddWithValue("@FirstName", firstName);
                    cmd.Parameters.AddWithValue("@Gender", gender);
                    cmd.Parameters.AddWithValue("@BirthDate", dob);
                    cmd.Parameters.AddWithValue("@Address", address);
                    cmd.Parameters.AddWithValue("@Phone", phone);
                    cmd.Parameters.AddWithValue("@Image", (object)image ?? DBNull.Value);

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Employee updated successfully!");
                    LoadData();
                    ClearInputs();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Edit error: " + ex.Message);
            }
        }

        // ============================================================
        // DELETE EMPLOYEE
        // ============================================================
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmployeeID.Text))
            {
                MessageBox.Show("Select employee first.");
                return;
            }

            string id = txtEmployeeID.Text.Trim();

            if (MessageBox.Show("Delete this employee?", "Confirm", MessageBoxButtons.YesNo)
                != DialogResult.Yes)
                return;

            string sql = "DELETE FROM EMPLOYEE WHERE EmployeeID=@ID";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@ID", id);
                    conn.Open();
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Employee deleted successfully!");
                    LoadData();
                    ClearInputs();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Delete error: " + ex.Message);
            }
        }

        // ============================================================
        // SEARCH
        // ============================================================
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string id = txtEmployeeID.Text.Trim();
            string name = txtFirstName.Text.Trim();

            string sql = @"
                SELECT EmployeeID, LastName, FirstName, Gender, BirthDate,
                       Address, PhoneNumber, PhotoPath
                FROM EMPLOYEE
                WHERE (@ID='' OR EmployeeID LIKE '%' + @ID + '%')
                  AND (@Name='' OR FirstName LIKE '%' + @Name + '%')";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@ID", id);
                    cmd.Parameters.AddWithValue("@Name", name);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    datView.DataSource = dt;

                    if (dt.Rows.Count == 0)
                        MessageBox.Show("No matching employee found.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Search error: " + ex.Message);
            }
        }

        // ============================================================
        // CLICK ROW → LOAD EMPLOYEE
        // ============================================================
        private void datView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = datView.Rows[e.RowIndex];

            txtEmployeeID.Text = row.Cells["EmployeeID"].Value?.ToString();
            txtLastName.Text = row.Cells["LastName"].Value?.ToString();
            txtFirstName.Text = row.Cells["FirstName"].Value?.ToString();
            txtAddress.Text = row.Cells["Address"].Value?.ToString();
            txtPhoneNumber.Text = row.Cells["PhoneNumber"].Value?.ToString();

            // Gender
            bool gender = false;
            if (row.Cells["Gender"].Value != DBNull.Value)
                gender = Convert.ToBoolean(row.Cells["Gender"].Value);

            rdoMale.Checked = gender;
            rdoFemale.Checked = !gender;

            // Birthdate
            if (row.Cells["BirthDate"].Value != DBNull.Value)
                dtpDateOfBirth.Value = Convert.ToDateTime(row.Cells["BirthDate"].Value);

            // Load image safely
            string img = row.Cells["PhotoPath"].Value?.ToString();
            try
            {
                if (!string.IsNullOrEmpty(img))
                {
                    string fullPath = Path.Combine(Application.StartupPath, img);
                    if (File.Exists(fullPath))
                    {
                        picPhoto.Image = Image.FromFile(fullPath);
                        picPhoto.Tag = fullPath;
                    }
                    else
                    {
                        picPhoto.Image = null;
                        picPhoto.Tag = null;
                    }
                }
                else
                {
                    picPhoto.Image = null;
                    picPhoto.Tag = null;
                }
            }
            catch
            {
                picPhoto.Image = null;
                picPhoto.Tag = null;
            }
        }


        // ============================================================
        // CHOOSE IMAGE
        // ============================================================
        private void btnChooseImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog()
            {
                Filter = "Image Files (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png"
            })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    picPhoto.ImageLocation = ofd.FileName;
                    picPhoto.Tag = ofd.FileName;
                }
            }
        }

        // ============================================================
        // CLEAR INPUTS
        // ============================================================
        private void ClearInputs()
        {
            txtEmployeeID.Clear();
            txtLastName.Clear();
            txtFirstName.Clear();
            txtAddress.Clear();
            txtPhoneNumber.Clear();

            rdoMale.Checked = true;
            dtpDateOfBirth.Value = DateTime.Today;

            picPhoto.Image = null;
            picPhoto.Tag = null;
        }
        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }

}
