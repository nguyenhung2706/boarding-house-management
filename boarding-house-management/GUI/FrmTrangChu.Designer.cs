namespace QuanLyNhaTro.GUI
{
    partial class FrmTrangChu
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlMenu = new Panel();
            button6 = new Button();
            btnTrangChu = new Button();
            button5 = new Button();
            button2 = new Button();
            button4 = new Button();
            button3 = new Button();
            pnlNoiDung = new Panel();
            pnlDoanhThu = new Panel();
            label8 = new Label();
            label7 = new Label();
            pnlPhongTrong = new Panel();
            label4 = new Label();
            label3 = new Label();
            pnlPhongDaThue = new Panel();
            label6 = new Label();
            label5 = new Label();
            pnlTongPhong = new Panel();
            label2 = new Label();
            label1 = new Label();
            lblChaoMung = new Label();
            pnlMenu.SuspendLayout();
            pnlNoiDung.SuspendLayout();
            pnlDoanhThu.SuspendLayout();
            pnlPhongTrong.SuspendLayout();
            pnlPhongDaThue.SuspendLayout();
            pnlTongPhong.SuspendLayout();
            SuspendLayout();
            // 
            // pnlMenu
            // 
            pnlMenu.BackColor = SystemColors.ControlLightLight;
            pnlMenu.Controls.Add(button6);
            pnlMenu.Controls.Add(btnTrangChu);
            pnlMenu.Controls.Add(button5);
            pnlMenu.Controls.Add(button2);
            pnlMenu.Controls.Add(button4);
            pnlMenu.Controls.Add(button3);
            pnlMenu.Dock = DockStyle.Left;
            pnlMenu.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            pnlMenu.ForeColor = Color.Black;
            pnlMenu.Location = new Point(0, 0);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(200, 611);
            pnlMenu.TabIndex = 0;
            // 
            // button6
            // 
            button6.Location = new Point(23, 536);
            button6.Name = "button6";
            button6.Size = new Size(154, 34);
            button6.TabIndex = 5;
            button6.Text = "Thống Kê";
            button6.UseVisualStyleBackColor = true;
            // 
            // btnTrangChu
            // 
            btnTrangChu.Location = new Point(23, 37);
            btnTrangChu.Name = "btnTrangChu";
            btnTrangChu.Size = new Size(154, 32);
            btnTrangChu.TabIndex = 0;
            btnTrangChu.Text = "Trang Chủ ";
            btnTrangChu.UseVisualStyleBackColor = true;
            // 
            // button5
            // 
            button5.Location = new Point(23, 444);
            button5.Name = "button5";
            button5.Size = new Size(154, 35);
            button5.TabIndex = 4;
            button5.Text = "Hóa Đơn";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // button2
            // 
            button2.Location = new Point(23, 111);
            button2.Name = "button2";
            button2.Size = new Size(154, 33);
            button2.TabIndex = 1;
            button2.Text = "Nhà Trọ ";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click_1;
            // 
            // button4
            // 
            button4.Location = new Point(23, 356);
            button4.Name = "button4";
            button4.Size = new Size(154, 34);
            button4.TabIndex = 3;
            button4.Text = "Hợp Đồng";
            button4.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Location = new Point(23, 267);
            button3.Name = "button3";
            button3.Size = new Size(154, 33);
            button3.TabIndex = 2;
            button3.Text = "Khách Thuê";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // pnlNoiDung
            // 
            pnlNoiDung.BackColor = SystemColors.Menu;
            pnlNoiDung.Controls.Add(pnlDoanhThu);
            pnlNoiDung.Controls.Add(pnlPhongTrong);
            pnlNoiDung.Controls.Add(pnlPhongDaThue);
            pnlNoiDung.Controls.Add(pnlTongPhong);
            pnlNoiDung.Controls.Add(lblChaoMung);
            pnlNoiDung.Dock = DockStyle.Fill;
            pnlNoiDung.Location = new Point(200, 0);
            pnlNoiDung.Name = "pnlNoiDung";
            pnlNoiDung.Size = new Size(884, 611);
            pnlNoiDung.TabIndex = 1;
            // 
            // pnlDoanhThu
            // 
            pnlDoanhThu.BorderStyle = BorderStyle.FixedSingle;
            pnlDoanhThu.Controls.Add(label8);
            pnlDoanhThu.Controls.Add(label7);
            pnlDoanhThu.Location = new Point(541, 369);
            pnlDoanhThu.Name = "pnlDoanhThu";
            pnlDoanhThu.Size = new Size(180, 110);
            pnlDoanhThu.TabIndex = 4;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(29, 47);
            label8.Name = "label8";
            label8.Size = new Size(76, 45);
            label8.TabIndex = 1;
            label8.Text = "0 đ ";
            label8.Click += label8_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(20, 14);
            label7.Name = "label7";
            label7.Size = new Size(83, 20);
            label7.TabIndex = 0;
            label7.Text = "Doanh thu";
            // 
            // pnlPhongTrong
            // 
            pnlPhongTrong.BorderStyle = BorderStyle.FixedSingle;
            pnlPhongTrong.Controls.Add(label4);
            pnlPhongTrong.Controls.Add(label3);
            pnlPhongTrong.Location = new Point(541, 149);
            pnlPhongTrong.Name = "pnlPhongTrong";
            pnlPhongTrong.Size = new Size(180, 110);
            pnlPhongTrong.TabIndex = 3;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(29, 40);
            label4.Name = "label4";
            label4.Size = new Size(38, 45);
            label4.TabIndex = 1;
            label4.Text = "0";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(20, 6);
            label3.Name = "label3";
            label3.Size = new Size(97, 20);
            label3.TabIndex = 0;
            label3.Text = "Phòng trống";
            // 
            // pnlPhongDaThue
            // 
            pnlPhongDaThue.BorderStyle = BorderStyle.FixedSingle;
            pnlPhongDaThue.Controls.Add(label6);
            pnlPhongDaThue.Controls.Add(label5);
            pnlPhongDaThue.Location = new Point(94, 369);
            pnlPhongDaThue.Name = "pnlPhongDaThue";
            pnlPhongDaThue.Size = new Size(180, 110);
            pnlPhongDaThue.TabIndex = 2;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(20, 50);
            label6.Name = "label6";
            label6.Size = new Size(38, 45);
            label6.TabIndex = 1;
            label6.Text = "0";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(15, 17);
            label5.Name = "label5";
            label5.Size = new Size(111, 20);
            label5.TabIndex = 0;
            label5.Text = "Phòng đã thuê";
            // 
            // pnlTongPhong
            // 
            pnlTongPhong.BorderStyle = BorderStyle.FixedSingle;
            pnlTongPhong.Controls.Add(label2);
            pnlTongPhong.Controls.Add(label1);
            pnlTongPhong.Location = new Point(94, 149);
            pnlTongPhong.Name = "pnlTongPhong";
            pnlTongPhong.Size = new Size(180, 110);
            pnlTongPhong.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Lime;
            label2.Location = new Point(20, 46);
            label2.Name = "label2";
            label2.Size = new Size(38, 45);
            label2.TabIndex = 1;
            label2.Text = "0";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 11);
            label1.Name = "label1";
            label1.Size = new Size(114, 20);
            label1.TabIndex = 0;
            label1.Text = "Tổng số phòng";
            // 
            // lblChaoMung
            // 
            lblChaoMung.AutoSize = true;
            lblChaoMung.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblChaoMung.Location = new Point(6, 9);
            lblChaoMung.Name = "lblChaoMung";
            lblChaoMung.Size = new Size(632, 32);
            lblChaoMung.TabIndex = 0;
            lblChaoMung.Text = "CHÀO MỪNG ĐẾN VỚI HỆ THỐNG QUẢN LÝ NHÀ TRỌ";
            lblChaoMung.Click += label1_Click;
            // 
            // FrmTrangChu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1084, 611);
            Controls.Add(pnlNoiDung);
            Controls.Add(pnlMenu);
            Name = "FrmTrangChu";
            StartPosition = FormStartPosition.CenterParent;
            Text = "QUẢN LÝ NHÀ TRỌ";
            TopMost = false;
            pnlMenu.ResumeLayout(false);
            pnlNoiDung.ResumeLayout(false);
            pnlNoiDung.PerformLayout();
            pnlDoanhThu.ResumeLayout(false);
            pnlDoanhThu.PerformLayout();
            pnlPhongTrong.ResumeLayout(false);
            pnlPhongTrong.PerformLayout();
            pnlPhongDaThue.ResumeLayout(false);
            pnlPhongDaThue.PerformLayout();
            pnlTongPhong.ResumeLayout(false);
            pnlTongPhong.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlMenu;
        private Panel pnlNoiDung;
        private Button btnTrangChu;
        private Button button2;
        private Button button4;
        private Button button3;
        private Button button6;
        private Button button5;
        private Label lblChaoMung;
        private Panel pnlDoanhThu;
        private Panel pnlPhongTrong;
        private Panel pnlPhongDaThue;
        private Panel pnlTongPhong;
        private Label label1;
        private Label label8;
        private Label label7;
        private Label label4;
        private Label label3;
        private Label label6;
        private Label label5;
        private Label label2;
    }
}