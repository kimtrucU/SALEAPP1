using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SALEAPP1
{
    public partial class frmMainForm : Form
    {
        public frmMainForm()
        {
            InitializeComponent();
        }

        private void btnStaff_Click(object sender, EventArgs e)
        {
            // Tạo đối tượng form frmStaff
            frmStaff frm = new frmStaff();

            // Ẩn form hiện tại (MainForm)
            this.Hide();

            // Hiển thị frmStaff
            frm.ShowDialog();

            // Khi frmStaff đóng, hiển thị lại MainForm
            this.Show();
        }

        private void btnBillManagement_Click(object sender, EventArgs e)
        {
            frmBill f = new frmBill();
            f.ShowDialog();
        }

        
    }
}
