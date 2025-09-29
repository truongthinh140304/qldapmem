namespace _1150080157nguyentruongthinh_lap2
{
    partial class apdung1 
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtA = new System.Windows.Forms.TextBox();
            this.txtB = new System.Windows.Forms.TextBox();

            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.rdoUSCLN = new System.Windows.Forms.RadioButton();
            this.rdoBSCNN = new System.Windows.Forms.RadioButton();

            this.label3 = new System.Windows.Forms.Label();
            this.txtKetQua = new System.Windows.Forms.TextBox();
            this.btnTim = new System.Windows.Forms.Button();
            this.btnThoat = new System.Windows.Forms.Button();

            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();

            // groupBox1
            this.groupBox1.BackColor = System.Drawing.Color.LightGreen;
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.txtA);
            this.groupBox1.Controls.Add(this.txtB);
            this.groupBox1.Controls.Add(this.groupBox2);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Size = new System.Drawing.Size(500, 100);
            this.groupBox1.Text = "Nhập dữ liệu:";

            // label1
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(20, 30);
            this.label1.Text = "Số nguyên a:";

            // label2
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(20, 60);
            this.label2.Text = "Số nguyên b:";

            // txtA
            this.txtA.Location = new System.Drawing.Point(120, 27);
            this.txtA.Size = new System.Drawing.Size(120, 22);

            // txtB
            this.txtB.Location = new System.Drawing.Point(120, 57);
            this.txtB.Size = new System.Drawing.Size(120, 22);

            // groupBox2
            this.groupBox2.BackColor = System.Drawing.Color.LightGray;
            this.groupBox2.Controls.Add(this.rdoUSCLN);
            this.groupBox2.Controls.Add(this.rdoBSCNN);
            this.groupBox2.Location = new System.Drawing.Point(280, 20);
            this.groupBox2.Size = new System.Drawing.Size(200, 60);
            this.groupBox2.Text = "Tùy chọn:";

            // rdoUSCLN
            this.rdoUSCLN.AutoSize = true;
            this.rdoUSCLN.Location = new System.Drawing.Point(20, 20);
            this.rdoUSCLN.Text = "USCLN";

            // rdoBSCNN
            this.rdoBSCNN.AutoSize = true;
            this.rdoBSCNN.Location = new System.Drawing.Point(100, 20);
            this.rdoBSCNN.Text = "BSCNN";

            // label3
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(20, 130);
            this.label3.Text = "Kết quả:";

            // txtKetQua
            this.txtKetQua.Location = new System.Drawing.Point(100, 127);
            this.txtKetQua.Size = new System.Drawing.Size(200, 22);

            // btnTim
            this.btnTim.Location = new System.Drawing.Point(320, 125);
            this.btnTim.Size = new System.Drawing.Size(80, 25);
            this.btnTim.Text = "Tìm";
            this.btnTim.Click += new System.EventHandler(this.btnTim_Click);

            // btnThoat
            this.btnThoat.Location = new System.Drawing.Point(410, 125);
            this.btnThoat.Size = new System.Drawing.Size(80, 25);
            this.btnThoat.Text = "Thoát";
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);

            // Form1
            this.ClientSize = new System.Drawing.Size(530, 180);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtKetQua);
            this.Controls.Add(this.btnTim);
            this.Controls.Add(this.btnThoat);
            this.Text = "Tìm USCLN và BSCNN của số nguyên a và b";

            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtA;
        private System.Windows.Forms.TextBox txtB;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RadioButton rdoUSCLN;
        private System.Windows.Forms.RadioButton rdoBSCNN;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtKetQua;
        private System.Windows.Forms.Button btnTim;
        private System.Windows.Forms.Button btnThoat;
    }
}
