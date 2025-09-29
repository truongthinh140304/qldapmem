namespace _1150080157nguyentruongthinh_lap2
{
    partial class apdung2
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
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btn1 = new System.Windows.Forms.Button();
            this.btn2 = new System.Windows.Forms.Button();
            this.btn3 = new System.Windows.Forms.Button();
            this.btn4 = new System.Windows.Forms.Button();
            this.btn5 = new System.Windows.Forms.Button();
            this.btn6 = new System.Windows.Forms.Button();
            this.btn7 = new System.Windows.Forms.Button();
            this.btn8 = new System.Windows.Forms.Button();
            this.btn9 = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnEnter = new System.Windows.Forms.Button();
            this.btnRing = new System.Windows.Forms.Button();
            this.dgvLog = new System.Windows.Forms.DataGridView();
            this.colTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGroup = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colResult = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLog)).BeginInit();
            this.SuspendLayout();
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Location = new System.Drawing.Point(20, 20);
            this.lblPassword.Text = "Password:";
            // 
            // txtPassword
            // 
            this.txtPassword.Location = new System.Drawing.Point(100, 17);
            this.txtPassword.Size = new System.Drawing.Size(250, 22);
            this.txtPassword.ReadOnly = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btn1);
            this.groupBox1.Controls.Add(this.btn2);
            this.groupBox1.Controls.Add(this.btn3);
            this.groupBox1.Controls.Add(this.btn4);
            this.groupBox1.Controls.Add(this.btn5);
            this.groupBox1.Controls.Add(this.btn6);
            this.groupBox1.Controls.Add(this.btn7);
            this.groupBox1.Controls.Add(this.btn8);
            this.groupBox1.Controls.Add(this.btn9);
            this.groupBox1.Controls.Add(this.btnClear);
            this.groupBox1.Controls.Add(this.btnEnter);
            this.groupBox1.Controls.Add(this.btnRing);
            this.groupBox1.Location = new System.Drawing.Point(20, 50);
            this.groupBox1.Size = new System.Drawing.Size(350, 150);
            this.groupBox1.Text = "Keyboard:";
            // 
            // Numeric buttons
            // 
            this.btn1.Location = new System.Drawing.Point(20, 25); this.btn1.Size = new System.Drawing.Size(50, 30); this.btn1.Text = "1";
            this.btn2.Location = new System.Drawing.Point(80, 25); this.btn2.Size = new System.Drawing.Size(50, 30); this.btn2.Text = "2";
            this.btn3.Location = new System.Drawing.Point(140, 25); this.btn3.Size = new System.Drawing.Size(50, 30); this.btn3.Text = "3";

            this.btn4.Location = new System.Drawing.Point(20, 65); this.btn4.Size = new System.Drawing.Size(50, 30); this.btn4.Text = "4";
            this.btn5.Location = new System.Drawing.Point(80, 65); this.btn5.Size = new System.Drawing.Size(50, 30); this.btn5.Text = "5";
            this.btn6.Location = new System.Drawing.Point(140, 65); this.btn6.Size = new System.Drawing.Size(50, 30); this.btn6.Text = "6";

            this.btn7.Location = new System.Drawing.Point(20, 105); this.btn7.Size = new System.Drawing.Size(50, 30); this.btn7.Text = "7";
            this.btn8.Location = new System.Drawing.Point(80, 105); this.btn8.Size = new System.Drawing.Size(50, 30); this.btn8.Text = "8";
            this.btn9.Location = new System.Drawing.Point(140, 105); this.btn9.Size = new System.Drawing.Size(50, 30); this.btn9.Text = "9";
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.Yellow;
            this.btnClear.Location = new System.Drawing.Point(220, 25);
            this.btnClear.Size = new System.Drawing.Size(100, 30);
            this.btnClear.Text = "Clear";
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnEnter
            // 
            this.btnEnter.BackColor = System.Drawing.Color.LimeGreen;
            this.btnEnter.Location = new System.Drawing.Point(220, 65);
            this.btnEnter.Size = new System.Drawing.Size(100, 30);
            this.btnEnter.Text = "Enter";
            this.btnEnter.Click += new System.EventHandler(this.btnEnter_Click);
            // 
            // btnRing
            // 
            this.btnRing.BackColor = System.Drawing.Color.Red;
            this.btnRing.Location = new System.Drawing.Point(220, 105);
            this.btnRing.Size = new System.Drawing.Size(100, 30);
            this.btnRing.Text = "RING";
            this.btnRing.Click += new System.EventHandler(this.btnRing_Click);
            // 
            // dgvLog
            // 
            this.dgvLog.Location = new System.Drawing.Point(20, 210);
            this.dgvLog.Size = new System.Drawing.Size(400, 200);
            this.dgvLog.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colTime, this.colGroup, this.colResult});
            // 
            // colTime
            // 
            this.colTime.HeaderText = "Ngày giờ";
            this.colTime.Width = 130;
            // 
            // colGroup
            // 
            this.colGroup.HeaderText = "Nhóm";
            this.colGroup.Width = 120;
            // 
            // colResult
            // 
            this.colResult.HeaderText = "Kết quả";
            this.colResult.Width = 120;
            // 
            // apdung2
            // 
            this.ClientSize = new System.Drawing.Size(460, 430);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.dgvLog);
            this.Text = "Áp dụng 2 - Security Panel";
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLog)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btn1;
        private System.Windows.Forms.Button btn2;
        private System.Windows.Forms.Button btn3;
        private System.Windows.Forms.Button btn4;
        private System.Windows.Forms.Button btn5;
        private System.Windows.Forms.Button btn6;
        private System.Windows.Forms.Button btn7;
        private System.Windows.Forms.Button btn8;
        private System.Windows.Forms.Button btn9;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnEnter;
        private System.Windows.Forms.Button btnRing;
        private System.Windows.Forms.DataGridView dgvLog;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGroup;
        private System.Windows.Forms.DataGridViewTextBoxColumn colResult;
    }
}
