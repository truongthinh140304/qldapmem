using System;
using System.Windows.Forms;

namespace _1150080157nguyentruongthinh_lap2
{
    public partial class apdung1 : Form
    {
        public apdung1()
        {
            InitializeComponent();
        }

        private int GCD(int a, int b)
        {
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            return a;
        }

        private int LCM(int a, int b)
        {
            return (a * b) / GCD(a, b);
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            try
            {
                int a = int.Parse(txtA.Text);
                int b = int.Parse(txtB.Text);

                if (rdoUSCLN.Checked)
                {
                    txtKetQua.Text = GCD(a, b).ToString();
                }
                else if (rdoBSCNN.Checked)
                {
                    txtKetQua.Text = LCM(a, b).ToString();
                }
                else
                {
                    MessageBox.Show("Hãy chọn USCLN hoặc BSCNN!");
                }
            }
            catch
            {
                MessageBox.Show("Dữ liệu nhập không hợp lệ!");
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
