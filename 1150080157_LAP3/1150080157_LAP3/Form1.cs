using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Net;
using System.Windows.Forms;

namespace _1150080157_LAP3
{
    public partial class Form1 : Form
    {
        private DataTable table = new DataTable();

        public Form1()
        {
            InitializeComponent();

            try
            {
                string imageUrl = "https://png.pngtree.com/background/20230413/original/pngtree-food-burger-delicious-tempting-background-picture-image_2423373.jpg";
                using (WebClient webClient = new WebClient())
                {
                    byte[] data = webClient.DownloadData(imageUrl);
                    using (MemoryStream mem = new MemoryStream(data))
                    {
                        pictureBox1.Image = Image.FromStream(mem);
                        pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải hình từ Internet!\n" + ex.Message);
            }

            table.Columns.Add("Tên món", typeof(string));
            table.Columns.Add("Số lượng", typeof(int));
            dgvMonAn.DataSource = table;
        }

        private void btnMon_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            string tenMon = btn.Text;

            foreach (DataRow row in table.Rows)
            {
                if (row["Tên món"].ToString() == tenMon)
                {
                    row["Số lượng"] = (int)row["Số lượng"] + 1;
                    return;
                }
            }
            table.Rows.Add(tenMon, 1);
        }

        private void btnOrder_Click(object sender, EventArgs e)
        {
            if (table.Rows.Count == 0)
            {
                MessageBox.Show("Chưa chọn món nào để order!");
                return;
            }

            string tenBan = cboBan.SelectedItem.ToString();
            string filePath = $"Order_{tenBan.Replace(' ', '_')}.txt";

            using (StreamWriter sw = new StreamWriter(filePath))
            {
                sw.WriteLine($"===== DANH SÁCH ORDER {tenBan} =====");
                sw.WriteLine($"Thời gian: {DateTime.Now}");
                sw.WriteLine("-------------------------------------");
                foreach (DataRow row in table.Rows)
                    sw.WriteLine($"{row["Tên món"],-25} : {row["Số lượng"]}");
            }

            MessageBox.Show($"Đã lưu đơn hàng xuống file {filePath}", "Thành công",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            table.Rows.Clear();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvMonAn.SelectedRows.Count == 0)
            {
                MessageBox.Show("Hãy chọn món để xóa!");
                return;
            }

            foreach (DataGridViewRow row in dgvMonAn.SelectedRows)
                dgvMonAn.Rows.Remove(row);
        }
    }
}
