using System.Windows.Forms;

namespace _1150080157_LAP3
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.ComboBox cboBan;
        private System.Windows.Forms.Button btnOrder;
        private System.Windows.Forms.DataGridView dgvMonAn;
        private System.Windows.Forms.Button[] btnMon;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lblTitle = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnXoa = new System.Windows.Forms.Button();
            this.cboBan = new System.Windows.Forms.ComboBox();
            this.btnOrder = new System.Windows.Forms.Button();
            this.dgvMonAn = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMonAn)).BeginInit();
            this.SuspendLayout();

            this.pictureBox1.Location = new System.Drawing.Point(12, 10);
            this.pictureBox1.Size = new System.Drawing.Size(100, 80);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.BackColor = System.Drawing.Color.Green;
            this.pictureBox1.TabStop = false;

            this.lblTitle.BackColor = System.Drawing.Color.Green;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Size = new System.Drawing.Size(600, 100);
            this.lblTitle.Text = "Quán ăn nhanh Hùng Thịnh";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.groupBox1.Text = "Danh sách món ăn:";
            this.groupBox1.Location = new System.Drawing.Point(12, 105);
            this.groupBox1.Size = new System.Drawing.Size(568, 210);

            string[] tenMon = {
                "Cơm chiên trứng", "Bánh mỳ ốp la", "Coca", "Lipton",
                "Ốc rang muối", "Khoai tây chiên", "7 up", "Cam",
                "Mỳ xào hải sản", "Cá viên chiên", "Pepsi", "Cafe",
                "Buger bò nướng", "Đùi gà rán", "Bún bò Huế"
            };

            this.btnMon = new System.Windows.Forms.Button[tenMon.Length];
            int x = 15, y = 30;
            for (int i = 0; i < tenMon.Length; i++)
            {
                Button b = new Button();
                b.Text = tenMon[i];
                b.Size = new System.Drawing.Size(120, 30);
                b.Location = new System.Drawing.Point(x, y);
                b.Click += new System.EventHandler(this.btnMon_Click);
                this.groupBox1.Controls.Add(b);
                this.btnMon[i] = b;

                x += 135;
                if ((i + 1) % 4 == 0)
                {
                    x = 15;
                    y += 40;
                }
            }

            this.btnXoa.Text = "Xóa";
            this.btnXoa.Location = new System.Drawing.Point(12, 325);
            this.btnXoa.Size = new System.Drawing.Size(80, 30);
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);

            this.cboBan.Location = new System.Drawing.Point(120, 330);
            this.cboBan.Size = new System.Drawing.Size(150, 24);
            this.cboBan.Items.AddRange(new object[] { "Bàn 1", "Bàn 2", "Bàn 3", "Bàn 4" });
            this.cboBan.SelectedIndex = 0;

            this.btnOrder.Text = "Order";
            this.btnOrder.Location = new System.Drawing.Point(290, 325);
            this.btnOrder.Size = new System.Drawing.Size(100, 30);
            this.btnOrder.Click += new System.EventHandler(this.btnOrder_Click);

            this.dgvMonAn.Location = new System.Drawing.Point(12, 360);
            this.dgvMonAn.Size = new System.Drawing.Size(568, 180);
            this.dgvMonAn.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMonAn.AllowUserToAddRows = false;
            this.dgvMonAn.RowHeadersVisible = false;
            this.dgvMonAn.ReadOnly = true;

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(592, 560);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.cboBan);
            this.Controls.Add(this.btnOrder);
            this.Controls.Add(this.dgvMonAn);
            this.Name = "Form1";
            this.Text = "Order món ăn nhanh";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMonAn)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
