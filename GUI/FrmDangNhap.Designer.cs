
namespace QuanLyNhaTro.GUI
{
    partial class FrmDangNhap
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
            btnDangNhap = new Button();
            btnThoat = new Button();
            lblTaiKhoan = new Label();
            lblMatKhau = new Label();
            txtTaiKhoan = new TextBox();
            txtMatKhau = new TextBox();

            SuspendLayout();

            // btnDangNhap
            btnDangNhap.Location = new Point(29, 23);
            btnDangNhap.Name = "btnDangNhap";
            btnDangNhap.Size = new Size(148, 23);
            btnDangNhap.TabIndex = 0;
            btnDangNhap.Text = "Đăng nhập";
            btnDangNhap.UseVisualStyleBackColor = true;

            // btnThoat
            btnThoat.Location = new Point(221, 23);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(157, 23);
            btnThoat.TabIndex = 1;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;

            // lblTaiKhoan
            lblTaiKhoan.AutoSize = true;
            lblTaiKhoan.Location = new Point(66, 88);
            lblTaiKhoan.Name = "lblTaiKhoan";
            lblTaiKhoan.Size = new Size(86, 15);
            lblTaiKhoan.TabIndex = 2;
            lblTaiKhoan.Text = "Tên đăng nhập";

            // lblMatKhau
            lblMatKhau.AutoSize = true;
            lblMatKhau.Location = new Point(66, 160);
            lblMatKhau.Name = "lblMatKhau";
            lblMatKhau.Size = new Size(57, 15);
            lblMatKhau.TabIndex = 3;
            lblMatKhau.Text = "Mật khẩu";

            // txtTaiKhoan
            txtTaiKhoan.Location = new Point(221, 80);
            txtTaiKhoan.Name = "txtTaiKhoan";
            txtTaiKhoan.Size = new Size(157, 23);
            txtTaiKhoan.TabIndex = 4;

            // txtMatKhau
            txtMatKhau.Location = new Point(221, 152);
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.PasswordChar = '*';
            txtMatKhau.Size = new Size(159, 23);
            txtMatKhau.TabIndex = 5;

            // FrmDangNhap
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(857, 349);

            Controls.Add(txtMatKhau);
            Controls.Add(txtTaiKhoan);
            Controls.Add(lblMatKhau);
            Controls.Add(lblTaiKhoan);
            Controls.Add(btnThoat);
            Controls.Add(btnDangNhap);

            Name = "FrmDangNhap";
            Text = "Đăng nhập hệ thống";

            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnDangNhap;
        private Button btnThoat;
        private Label lblTaiKhoan;
        private Label lblMatKhau;
        private TextBox txtTaiKhoan;
        private TextBox txtMatKhau;
    }
}
