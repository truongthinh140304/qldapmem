using System;
using System.Windows.Forms;

namespace _1150080157nguyentruongthinh_lap2
{
    public partial class apdung2 : Form
    {
        public apdung2()
        {
            InitializeComponent();

            // Gán sự kiện chung cho các nút số
            btn1.Click += Digit_Click;
            btn2.Click += Digit_Click;
            btn3.Click += Digit_Click;
            btn4.Click += Digit_Click;
            btn5.Click += Digit_Click;
            btn6.Click += Digit_Click;
            btn7.Click += Digit_Click;
            btn8.Click += Digit_Click;
            btn9.Click += Digit_Click;
        }

        private void Digit_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            txtPassword.Text += btn.Text;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtPassword.Clear();
        }

        private void btnEnter_Click(object sender, EventArgs e)
        {
            string pass = txtPassword.Text.Trim();
            string group = "Không có";
            string result = "Từ chối!";

            if (pass == "1496" || pass == "2673")
            {
                group = "Phát triển công nghệ";
                result = "Chấp nhận!";
            }
            else if (pass == "7462")
            {
                group = "Nghiên cứu viên";
                result = "Chấp nhận!";
            }
            else if (pass == "8884" || pass == "3842" || pass == "3383")
            {
                group = "Thiết kế mô hình";
                result = "Chấp nhận!";
            }

            dgvLog.Rows.Add(DateTime.Now.ToString(), group, result);
            txtPassword.Clear();
        }

        private void btnRing_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Chuông báo động đang kêu!", "RING", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
