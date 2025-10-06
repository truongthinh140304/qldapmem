using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace lap4_TH2
{
    public partial class Form1 : Form
    {
        // 🔹 Chuỗi kết nối (thay lại tên server SQL của bạn cho đúng)
        private string strCon = @"Data Source=ASSUS\TRUONGTHINH;Initial Catalog=QuanlySinhVien;Integrated Security=True;TrustServerCertificate=True";
        private SqlConnection sqlCon = null;

        public Form1()
        {
            InitializeComponent(); // Gọi hàm tạo giao diện — KHÔNG tự định nghĩa lại
        }

        private void InitializeComponent()
        {
            throw new NotImplementedException();
        }

        // 🧮 Mục 2.1 – Truy vấn lấy 1 giá trị (Đếm sinh viên)
        private void btnCount_Click(object sender, EventArgs e)
        {
            try
            {
                // B1. Mở kết nối
                if (sqlCon == null)
                    sqlCon = new SqlConnection(strCon);
                if (sqlCon.State == ConnectionState.Closed)
                    sqlCon.Open();

                // B2. Câu lệnh SQL đếm sinh viên
                string sql = "SELECT COUNT(*) FROM SinhVien";

                // B3. Tạo đối tượng SqlCommand
                SqlCommand cmd = new SqlCommand(sql, sqlCon);

                // B4. Thực thi truy vấn và lấy kết quả (trả về 1 giá trị)
                int soLuongSV = (int)cmd.ExecuteScalar();

                // B5. Hiển thị kết quả
                MessageBox.Show("Tổng số sinh viên: " + soLuongSV.ToString(), "Kết quả");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
            finally
            {
                // B6. Đóng kết nối
                if (sqlCon != null && sqlCon.State == ConnectionState.Open)
                    sqlCon.Close();
            }
        }
    }
}
