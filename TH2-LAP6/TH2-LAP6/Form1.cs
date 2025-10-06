using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace lab4_TH2
{
    public partial class Form1 : Form
    {
        private string strCon = @"Data Source=ASSUS\TRUONGTHINH;Initial Catalog=QuanlySinhVien;Integrated Security=True;TrustServerCertificate=True";
        private SqlConnection sqlCon = null;

        public Form1()
        {
            InitializeComponent();
            LoadDanhSachLop(); // tự động tải danh sách lớp khi khởi động
        }

        // 🧩 1. Tải danh sách lớp vào ListBox
        private void LoadDanhSachLop()
        {
            try
            {
                if (sqlCon == null)
                    sqlCon = new SqlConnection(strCon);
                if (sqlCon.State == System.Data.ConnectionState.Closed)
                    sqlCon.Open();

                string sql = "SELECT MaLop, TenLop FROM Lop";
                SqlCommand cmd = new SqlCommand(sql, sqlCon);
                SqlDataReader reader = cmd.ExecuteReader();

                lsbDSLop.Items.Clear();

                while (reader.Read())
                {
                    string maLop = reader["MaLop"].ToString();
                    string tenLop = reader["TenLop"].ToString();
                    lsbDSLop.Items.Add($"{maLop} - {tenLop}");
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách lớp: " + ex.Message);
            }
            finally
            {
                if (sqlCon.State == System.Data.ConnectionState.Open)
                    sqlCon.Close();
            }
        }

        // 🧩 2. Khi chọn lớp, hiển thị danh sách sinh viên thuộc lớp đó
        private void lsbDSLop_SelectedIndexChanged(object sender, _
