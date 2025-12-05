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

namespace SALEAPP1
{
    public partial class frmLogin : Form
    {
        string connectionString =
        "Data Source=LAPTOP-7UD2UJM0\\UKIMTRUC;Initial Catalog=LaptopPhoneStore;Integrated Security=True;";

        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUser.Text.Trim();
            string password = txtPass.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter your username and password!");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // 1️⃣ Kiểm tra số lần đăng nhập sai
                    string checkAttemptsQuery =
                        "SELECT FailedAttempts, IsActive FROM ACCOUNT WHERE Username = @user";
                    SqlCommand checkCmd = new SqlCommand(checkAttemptsQuery, conn);
                    checkCmd.Parameters.AddWithValue("@user", username);

                    SqlDataReader checkReader = checkCmd.ExecuteReader();
                    int failedAttempts = 0;
                    bool isActive = true;

                    if (checkReader.Read())
                    {
                        failedAttempts = Convert.ToInt32(checkReader["FailedAttempts"]);
                        isActive = Convert.ToBoolean(checkReader["IsActive"]);
                    }
                    checkReader.Close();

                    if (!isActive)
                    {
                        MessageBox.Show("Your account is locked.");
                        return;
                    }

                    if (failedAttempts >= 8)
                    {
                        MessageBox.Show("Your account has been locked after 8 failed attempts!");
                        return;
                    }

                    // 2️⃣ Kiểm tra username & password
                    string query =
                        "SELECT a.Username, e.FirstName, e.LastName, a.RoleName " +
                        "FROM ACCOUNT a " +
                        "JOIN EMPLOYEE e ON a.EmployeeID = e.EmployeeID " +
                        "WHERE a.Username = @user AND a.PasswordHash = @pass AND a.IsActive = 1";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@user", username);
                    cmd.Parameters.AddWithValue("@pass", password);

                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        // LẤY DỮ LIỆU TRƯỚC KHI reader.Close()
                        string fullName = reader["FirstName"].ToString() + " " + reader["LastName"].ToString();
                        string role = reader["RoleName"].ToString();
                        reader.Close();

                        // Reset số lần sai
                        string resetAttemptsQuery = "UPDATE ACCOUNT SET FailedAttempts = 0 WHERE Username = @user";
                        SqlCommand resetCmd = new SqlCommand(resetAttemptsQuery, conn);
                        resetCmd.Parameters.AddWithValue("@user", username);
                        resetCmd.ExecuteNonQuery();

                        // Thông báo đăng nhập thành công
                        MessageBox.Show($"Welcome {fullName} ({role})!", "Login Successful");

                        // Mở form chính
                        frmMainForm main = new frmMainForm();
                        main.Show();
                        this.Hide();
                    }
                    else
                    {
                        reader.Close();

                        // 3️⃣ Tăng số lần nhập sai
                        failedAttempts++;

                        string updateAttemptsQuery =
                            "UPDATE ACCOUNT SET FailedAttempts = @fa WHERE Username = @user";

                        SqlCommand updateCmd = new SqlCommand(updateAttemptsQuery, conn);
                        updateCmd.Parameters.AddWithValue("@fa", failedAttempts);
                        updateCmd.Parameters.AddWithValue("@user", username);
                        updateCmd.ExecuteNonQuery();

                        if (failedAttempts >= 8)
                        {
                            string lockQuery = "UPDATE ACCOUNT SET IsActive = 0 WHERE Username = @user";
                            SqlCommand lockCmd = new SqlCommand(lockQuery, conn);
                            lockCmd.Parameters.AddWithValue("@user", username);
                            lockCmd.ExecuteNonQuery();

                            MessageBox.Show("Your account has been locked after 8 failed attempts!");
                        }
                        else
                        {
                            MessageBox.Show("Invalid username or password!", "Login Failed");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // ⭐ CANCEL BUTTON
        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to exit?",
                "Confirm Exit",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
