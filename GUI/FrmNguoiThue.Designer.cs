namespace QuanLyNhaTro.GUI
{
    partial class FrmNguoiThue
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblMaNguoiThue;
        private Label lblHoTen;
        private Label lblCCCD;
        private Label lblSoDienThoai;
        private Label lblQueQuan;
        private Label lblNgaySinh;
        private Label lblMaPhong;

        private TextBox txtMaNguoiThue;
        private TextBox txtHoTen;
        private TextBox txtCCCD;
        private TextBox txtSoDienThoai;
        private TextBox txtQueQuan;
        private TextBox txtNgaySinh;
        private TextBox txtMaPhong;

        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoi;

        private Label lblTimKiem;
        private TextBox txtTimKiem;
        private Button btnTimKiem;

        private DataGridView dgvNguoiThue;

        private DataGridViewTextBoxColumn colMaNguoiThue;
        private DataGridViewTextBoxColumn colHoTen;
        private DataGridViewTextBoxColumn colCCCD;
        private DataGridViewTextBoxColumn colSoDienThoai;
        private DataGridViewTextBoxColumn colQueQuan;
        private DataGridViewTextBoxColumn colNgaySinh;
        private DataGridViewTextBoxColumn colMaPhong;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblMaNguoiThue = new Label();
            lblHoTen = new Label();
            lblCCCD = new Label();
            lblSoDienThoai = new Label();
            lblQueQuan = new Label();
            lblNgaySinh = new Label();
            lblMaPhong = new Label();

            txtMaNguoiThue = new TextBox();
            txtHoTen = new TextBox();
            txtCCCD = new TextBox();
            txtSoDienThoai = new TextBox();
            txtQueQuan = new TextBox();
            txtNgaySinh = new TextBox();
            txtMaPhong = new TextBox();

            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();

            lblTimKiem = new Label();
            txtTimKiem = new TextBox();
            btnTimKiem = new Button();

            dgvNguoiThue = new DataGridView();

            colMaNguoiThue = new DataGridViewTextBoxColumn();
            colHoTen = new DataGridViewTextBoxColumn();
            colCCCD = new DataGridViewTextBoxColumn();
            colSoDienThoai = new DataGridViewTextBoxColumn();
            colQueQuan = new DataGridViewTextBoxColumn();
            colNgaySinh = new DataGridViewTextBoxColumn();
            colMaPhong = new DataGridViewTextBoxColumn();

            ((System.ComponentModel.ISupportInitialize)dgvNguoiThue).BeginInit();
            SuspendLayout();

            // ==============================
            // FORM
            // ==============================

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;

            ClientSize = new Size(1100, 650);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý người thuê";

            // ==============================
            // LABEL MÃ NGƯỜI THUÊ
            // ==============================

            lblMaNguoiThue.AutoSize = true;
            lblMaNguoiThue.Location = new Point(30, 30);
            lblMaNguoiThue.Name = "lblMaNguoiThue";
            lblMaNguoiThue.Size = new Size(87, 15);
            lblMaNguoiThue.Text = "Mã người thuê:";

            // ==============================
            // TEXTBOX MÃ NGƯỜI THUÊ
            // ==============================

            txtMaNguoiThue.Location = new Point(140, 26);
            txtMaNguoiThue.Name = "txtMaNguoiThue";
            txtMaNguoiThue.Size = new Size(220, 23);

            // ==============================
            // LABEL HỌ TÊN
            // ==============================

            lblHoTen.AutoSize = true;
            lblHoTen.Location = new Point(30, 70);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Size = new Size(43, 15);
            lblHoTen.Text = "Họ tên:";

            // ==============================
            // TEXTBOX HỌ TÊN
            // ==============================

            txtHoTen.Location = new Point(140, 66);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(220, 23);

            // ==============================
            // LABEL CCCD
            // ==============================

            lblCCCD.AutoSize = true;
            lblCCCD.Location = new Point(30, 110);
            lblCCCD.Name = "lblCCCD";
            lblCCCD.Size = new Size(37, 15);
            lblCCCD.Text = "CCCD:";

            // ==============================
            // TEXTBOX CCCD
            // ==============================

            txtCCCD.Location = new Point(140, 106);
            txtCCCD.Name = "txtCCCD";
            txtCCCD.Size = new Size(220, 23);

            // ==============================
            // LABEL SỐ ĐIỆN THOẠI
            // ==============================

            lblSoDienThoai.AutoSize = true;
            lblSoDienThoai.Location = new Point(410, 30);
            lblSoDienThoai.Name = "lblSoDienThoai";
            lblSoDienThoai.Size = new Size(78, 15);
            lblSoDienThoai.Text = "Số điện thoại:";

            // ==============================
            // TEXTBOX SỐ ĐIỆN THOẠI
            // ==============================

            txtSoDienThoai.Location = new Point(510, 26);
            txtSoDienThoai.Name = "txtSoDienThoai";
            txtSoDienThoai.Size = new Size(220, 23);

            // ==============================
            // LABEL QUÊ QUÁN
            // ==============================

            lblQueQuan.AutoSize = true;
            lblQueQuan.Location = new Point(410, 70);
            lblQueQuan.Name = "lblQueQuan";
            lblQueQuan.Size = new Size(58, 15);
            lblQueQuan.Text = "Quê quán:";

            // ==============================
            // TEXTBOX QUÊ QUÁN
            // ==============================

            txtQueQuan.Location = new Point(510, 66);
            txtQueQuan.Name = "txtQueQuan";
            txtQueQuan.Size = new Size(220, 23);

            // ==============================
            // LABEL NGÀY SINH
            // ==============================

            lblNgaySinh.AutoSize = true;
            lblNgaySinh.Location = new Point(410, 110);
            lblNgaySinh.Name = "lblNgaySinh";
            lblNgaySinh.Size = new Size(63, 15);
            lblNgaySinh.Text = "Ngày sinh:";

            // ==============================
            // TEXTBOX NGÀY SINH
            // ==============================

            txtNgaySinh.Location = new Point(510, 106);
            txtNgaySinh.Name = "txtNgaySinh";
            txtNgaySinh.Size = new Size(220, 23);

            // ==============================
            // LABEL MÃ PHÒNG
            // ==============================

            lblMaPhong.AutoSize = true;
            lblMaPhong.Location = new Point(780, 30);
            lblMaPhong.Name = "lblMaPhong";
            lblMaPhong.Size = new Size(59, 15);
            lblMaPhong.Text = "Mã phòng:";

            // ==============================
            // TEXTBOX MÃ PHÒNG
            // ==============================

            txtMaPhong.Location = new Point(860, 26);
            txtMaPhong.Name = "txtMaPhong";
            txtMaPhong.Size = new Size(190, 23);

            // ==============================
            // NÚT THÊM
            // ==============================

            btnThem.Location = new Point(30, 155);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(100, 35);
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;

            // ==============================
            // NÚT SỬA
            // ==============================

            btnSua.Location = new Point(150, 155);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(100, 35);
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;

            // ==============================
            // NÚT XÓA
            // ==============================

            btnXoa.Location = new Point(270, 155);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(100, 35);
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;

            // ==============================
            // NÚT LÀM MỚI
            // ==============================

            btnLamMoi.Location = new Point(390, 155);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(100, 35);
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            btnLamMoi.Click += btnLamMoi_Click;

            // ==============================
            // TÌM KIẾM
            // ==============================

            lblTimKiem.AutoSize = true;
            lblTimKiem.Location = new Point(30, 215);
            lblTimKiem.Name = "lblTimKiem";
            lblTimKiem.Size = new Size(57, 15);
            lblTimKiem.Text = "Tìm kiếm:";

            txtTimKiem.Location = new Point(100, 211);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(350, 23);

            btnTimKiem.Location = new Point(465, 208);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(100, 35);
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = true;
            btnTimKiem.Click += btnTimKiem_Click;

            // ==============================
            // DATAGRIDVIEW
            // ==============================

            dgvNguoiThue.AllowUserToAddRows = false;
            dgvNguoiThue.AllowUserToDeleteRows = false;
            dgvNguoiThue.AutoGenerateColumns = false;
            dgvNguoiThue.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvNguoiThue.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.AutoSize;

            dgvNguoiThue.Columns.AddRange(new DataGridViewColumn[]
            {
                colMaNguoiThue,
                colHoTen,
                colCCCD,
                colSoDienThoai,
                colQueQuan,
                colNgaySinh,
                colMaPhong
            });

            dgvNguoiThue.Location = new Point(30, 270);
            dgvNguoiThue.MultiSelect = false;
            dgvNguoiThue.Name = "dgvNguoiThue";
            dgvNguoiThue.ReadOnly = true;
            dgvNguoiThue.RowHeadersVisible = false;
            dgvNguoiThue.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvNguoiThue.Size = new Size(1020, 330);

            dgvNguoiThue.CellClick += dgvNguoiThue_CellClick;

            // ==============================
            // CỘT MÃ NGƯỜI THUÊ
            // ==============================

            colMaNguoiThue.DataPropertyName = "MaNguoiThue";
            colMaNguoiThue.HeaderText = "Mã người thuê";
            colMaNguoiThue.Name = "colMaNguoiThue";

            // ==============================
            // CỘT HỌ TÊN
            // ==============================

            colHoTen.DataPropertyName = "HoTen";
            colHoTen.HeaderText = "Họ tên";
            colHoTen.Name = "colHoTen";

            // ==============================
            // CỘT CCCD
            // ==============================

            colCCCD.DataPropertyName = "CCCD";
            colCCCD.HeaderText = "CCCD";
            colCCCD.Name = "colCCCD";

            // ==============================
            // CỘT SỐ ĐIỆN THOẠI
            // ==============================

            colSoDienThoai.DataPropertyName = "SoDienThoai";
            colSoDienThoai.HeaderText = "Số điện thoại";
            colSoDienThoai.Name = "colSoDienThoai";

            // ==============================
            // CỘT QUÊ QUÁN
            // ==============================

            colQueQuan.DataPropertyName = "QueQuan";
            colQueQuan.HeaderText = "Quê quán";
            colQueQuan.Name = "colQueQuan";

            // ==============================
            // CỘT NGÀY SINH
            // ==============================

            colNgaySinh.DataPropertyName = "NgaySinh";
            colNgaySinh.HeaderText = "Ngày sinh";
            colNgaySinh.Name = "colNgaySinh";

            // ==============================
            // CỘT MÃ PHÒNG
            // ==============================

            colMaPhong.DataPropertyName = "MaPhong";
            colMaPhong.HeaderText = "Mã phòng";
            colMaPhong.Name = "colMaPhong";

            // ==============================
            // ADD CONTROLS
            // ==============================

            Controls.Add(lblMaNguoiThue);
            Controls.Add(txtMaNguoiThue);

            Controls.Add(lblHoTen);
            Controls.Add(txtHoTen);

            Controls.Add(lblCCCD);
            Controls.Add(txtCCCD);

            Controls.Add(lblSoDienThoai);
            Controls.Add(txtSoDienThoai);

            Controls.Add(lblQueQuan);
            Controls.Add(txtQueQuan);

            Controls.Add(lblNgaySinh);
            Controls.Add(txtNgaySinh);

            Controls.Add(lblMaPhong);
            Controls.Add(txtMaPhong);

            Controls.Add(btnThem);
            Controls.Add(btnSua);
            Controls.Add(btnXoa);
            Controls.Add(btnLamMoi);

            Controls.Add(lblTimKiem);
            Controls.Add(txtTimKiem);
            Controls.Add(btnTimKiem);

            Controls.Add(dgvNguoiThue);

            ((System.ComponentModel.ISupportInitialize)dgvNguoiThue).EndInit();

            ResumeLayout(false);
            PerformLayout();
        }
    }
}