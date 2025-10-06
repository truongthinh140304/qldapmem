namespace thuchanh2
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox grbThongTin;
        private System.Windows.Forms.GroupBox grbChucNang;
        private System.Windows.Forms.GroupBox grbDanhSach;
        private System.Windows.Forms.Label lblHoTen;
        private System.Windows.Forms.Label lblNgaySinh;
        private System.Windows.Forms.Label lblLop;
        private System.Windows.Forms.Label lblDiaChi;
        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.TextBox txtLop;
        private System.Windows.Forms.TextBox txtDiaChi;
        private System.Windows.Forms.DateTimePicker dtpNgaySinh;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnThoat;
        private System.Windows.Forms.ListView lvSinhVien;
        private System.Windows.Forms.ColumnHeader colHoTen;
        private System.Windows.Forms.ColumnHeader colNgaySinh;
        private System.Windows.Forms.ColumnHeader colLop;
        private System.Windows.Forms.ColumnHeader colDiaChi;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.grbThongTin = new System.Windows.Forms.GroupBox();
            this.lblHoTen = new System.Windows.Forms.Label();
            this.txtHoTen = new System.Windows.Forms.TextBox();
            this.lblLop = new System.Windows.Forms.Label();
            this.txtLop = new System.Windows.Forms.TextBox();
            this.lblNgaySinh = new System.Windows.Forms.Label();
            this.dtpNgaySinh = new System.Windows.Forms.DateTimePicker();
            this.lblDiaChi = new System.Windows.Forms.Label();
            this.txtDiaChi = new System.Windows.Forms.TextBox();
            this.grbChucNang = new System.Windows.Forms.GroupBox();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnThoat = new System.Windows.Forms.Button();
            this.grbDanhSach = new System.Windows.Forms.GroupBox();
            this.lvSinhVien = new System.Windows.Forms.ListView();
            this.colHoTen = new System.Windows.Forms.ColumnHeader();
            this.colNgaySinh = new System.Windows.Forms.ColumnHeader();
            this.colLop = new System.Windows.Forms.ColumnHeader();
            this.colDiaChi = new System.Windows.Forms.ColumnHeader();

            this.grbThongTin.SuspendLayout();
            this.grbChucNang.SuspendLayout();
            this.grbDanhSach.SuspendLayout();
            this.SuspendLayout();

            // === FORM CHÍNH ===
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.ClientSize = new System.Drawing.Size(584, 480);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Danh sách sinh viên";

            // === TIÊU ĐỀ ===
            this.lblTitle.Text = "DANH MỤC SINH VIÊN";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.DodgerBlue;
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTitle.Location = new System.Drawing.Point(12, 9);
            this.lblTitle.Size = new System.Drawing.Size(560, 40);

            // === NHÓM THÔNG TIN ===
            this.grbThongTin.Text = "Thông tin sinh viên:";
            this.grbThongTin.Location = new System.Drawing.Point(12, 55);
            this.grbThongTin.Size = new System.Drawing.Size(560, 115);

            this.lblHoTen.Text = "Họ tên:";
            this.lblHoTen.Location = new System.Drawing.Point(25, 30);
            this.txtHoTen.Location = new System.Drawing.Point(80, 27);
            this.txtHoTen.Size = new System.Drawing.Size(160, 25);

            this.lblLop.Text = "Lớp:";
            this.lblLop.Location = new System.Drawing.Point(280, 30);
            this.txtLop.Location = new System.Drawing.Point(330, 27);
            this.txtLop.Size = new System.Drawing.Size(200, 25);

            this.lblNgaySinh.Text = "Ngày sinh:";
            this.lblNgaySinh.Location = new System.Drawing.Point(25, 70);
            this.dtpNgaySinh.Location = new System.Drawing.Point(80, 67);
            this.dtpNgaySinh.Size = new System.Drawing.Size(160, 25);

            this.lblDiaChi.Text = "Địa chỉ:";
            this.lblDiaChi.Location = new System.Drawing.Point(280, 70);
            this.txtDiaChi.Location = new System.Drawing.Point(330, 67);
            this.txtDiaChi.Size = new System.Drawing.Size(200, 25);

            this.grbThongTin.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                this.lblHoTen, this.txtHoTen,
                this.lblLop, this.txtLop,
                this.lblNgaySinh, this.dtpNgaySinh,
                this.lblDiaChi, this.txtDiaChi
            });

            // === NHÓM CHỨC NĂNG ===
            this.grbChucNang.Text = "Chức năng:";
            this.grbChucNang.Location = new System.Drawing.Point(12, 180);
            this.grbChucNang.Size = new System.Drawing.Size(560, 60);

            this.btnThem.Text = "Thêm";
            this.btnThem.Location = new System.Drawing.Point(60, 22);
            this.btnThem.Size = new System.Drawing.Size(90, 30);
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);

            this.btnSua.Text = "Sửa";
            this.btnSua.Location = new System.Drawing.Point(180, 22);
            this.btnSua.Size = new System.Drawing.Size(90, 30);
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);

            this.btnXoa.Text = "Xóa";
            this.btnXoa.Location = new System.Drawing.Point(300, 22);
            this.btnXoa.Size = new System.Drawing.Size(90, 30);
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);

            this.btnThoat.Text = "Thoát";
            this.btnThoat.Location = new System.Drawing.Point(420, 22);
            this.btnThoat.Size = new System.Drawing.Size(90, 30);
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);

            this.grbChucNang.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                this.btnThem, this.btnSua, this.btnXoa, this.btnThoat
            });

            // === NHÓM DANH SÁCH ===
            this.grbDanhSach.Text = "Thông tin chung sinh viên:";
            this.grbDanhSach.Location = new System.Drawing.Point(12, 250);
            this.grbDanhSach.Size = new System.Drawing.Size(560, 210);

            this.lvSinhVien.Location = new System.Drawing.Point(10, 25);
            this.lvSinhVien.Size = new System.Drawing.Size(540, 170);
            this.lvSinhVien.View = System.Windows.Forms.View.Details;
            this.lvSinhVien.FullRowSelect = true;
            this.lvSinhVien.GridLines = true;
            this.lvSinhVien.SelectedIndexChanged += new System.EventHandler(this.lvSinhVien_SelectedIndexChanged);

            this.colHoTen.Text = "Họ tên";
            this.colHoTen.Width = 150;
            this.colNgaySinh.Text = "Ngày sinh";
            this.colNgaySinh.Width = 120;
            this.colLop.Text = "Lớp";
            this.colLop.Width = 100;
            this.colDiaChi.Text = "Địa chỉ";
            this.colDiaChi.Width = 160;

            this.lvSinhVien.Columns.AddRange(new System.Windows.Forms.ColumnHeader[]
            {
                this.colHoTen, this.colNgaySinh, this.colLop, this.colDiaChi
            });

            this.grbDanhSach.Controls.Add(this.lvSinhVien);

            // === THÊM TẤT CẢ CONTROL VÀO FORM ===
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.grbThongTin);
            this.Controls.Add(this.grbChucNang);
            this.Controls.Add(this.grbDanhSach);

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
