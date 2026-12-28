namespace QuanLyNhaTro.GUI
{
    partial class FrmHopDong
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblMaHD = new Label();
            txtMaHD = new TextBox();
            lblPhong = new Label();
            cboPhong = new ComboBox();
            lblNguoiThue = new Label();
            cboNguoiThue = new ComboBox();
            lblNgayBD = new Label();
            dtpNgayBD = new DateTimePicker();
            lblNgayKT = new Label();
            dtpNgayKT = new DateTimePicker();
            lblTienCoc = new Label();
            txtTienCoc = new TextBox();
            lblTrangThai = new Label();
            cboTrangThai = new ComboBox();
            lblTimKiem = new Label();
            txtTimKiem = new TextBox();
            lblLocTrangThai = new Label();
            cboLocTrangThai = new ComboBox();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();
            dgvHopDong = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvHopDong).BeginInit();
            SuspendLayout();

            lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(20, 60, 120);
            lblTitle.Location = new Point(290, 12);
            lblTitle.Size = new Size(340, 32);
            lblTitle.Text = "QUẢN LÝ HỢP ĐỒNG THUÊ";

            lblMaHD.Location = new Point(25, 62);
            lblMaHD.Size = new Size(100, 23);
            lblMaHD.Text = "Mã hợp đồng:";
            txtMaHD.Location = new Point(130, 59);
            txtMaHD.Size = new Size(205, 23);

            lblPhong.Location = new Point(25, 98);
            lblPhong.Size = new Size(100, 23);
            lblPhong.Text = "Phòng trọ:";
            cboPhong.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPhong.Location = new Point(130, 95);
            cboPhong.Size = new Size(205, 23);

            lblNguoiThue.Location = new Point(25, 134);
            lblNguoiThue.Size = new Size(100, 23);
            lblNguoiThue.Text = "Người thuê:";
            cboNguoiThue.DropDownStyle = ComboBoxStyle.DropDownList;
            cboNguoiThue.Location = new Point(130, 131);
            cboNguoiThue.Size = new Size(205, 23);

            lblNgayBD.Location = new Point(370, 62);
            lblNgayBD.Size = new Size(100, 23);
            lblNgayBD.Text = "Ngày bắt đầu:";
            dtpNgayBD.Format = DateTimePickerFormat.Short;
            dtpNgayBD.Location = new Point(475, 59);
            dtpNgayBD.Size = new Size(175, 23);

            lblNgayKT.Location = new Point(370, 98);
            lblNgayKT.Size = new Size(100, 23);
            lblNgayKT.Text = "Ngày kết thúc:";
            dtpNgayKT.Format = DateTimePickerFormat.Short;
            dtpNgayKT.Location = new Point(475, 95);
            dtpNgayKT.Size = new Size(175, 23);

            lblTienCoc.Location = new Point(370, 134);
            lblTienCoc.Size = new Size(100, 23);
            lblTienCoc.Text = "Tiền cọc:";
            txtTienCoc.Location = new Point(475, 131);
            txtTienCoc.Size = new Size(175, 23);

            lblTrangThai.Location = new Point(25, 170);
            lblTrangThai.Size = new Size(100, 23);
            lblTrangThai.Text = "Trạng thái:";
            cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThai.Items.AddRange(new object[] { "Hiệu lực", "Đã thanh lý" });
            cboTrangThai.Location = new Point(130, 167);
            cboTrangThai.Size = new Size(205, 23);

            btnThem.Location = new Point(680, 58);
            btnThem.Size = new Size(175, 28);
            btnThem.Text = "Thêm hợp đồng";
            btnThem.Click += btnThem_Click;

            btnSua.Location = new Point(680, 93);
            btnSua.Size = new Size(175, 28);
            btnSua.Text = "Cập nhật hợp đồng";
            btnSua.Click += btnSua_Click;

            btnXoa.Location = new Point(680, 128);
            btnXoa.Size = new Size(175, 28);
            btnXoa.Text = "Xóa hợp đồng";
            btnXoa.Click += btnXoa_Click;

            btnLamMoi.Location = new Point(680, 163);
            btnLamMoi.Size = new Size(175, 28);
            btnLamMoi.Text = "Làm mới form";
            btnLamMoi.Click += btnLamMoi_Click;

            lblTimKiem.Location = new Point(25, 212);
            lblTimKiem.Size = new Size(70, 23);
            lblTimKiem.Text = "Tìm kiếm:";
            txtTimKiem.Location = new Point(95, 209);
            txtTimKiem.Size = new Size(280, 23);
            txtTimKiem.PlaceholderText = "Mã HĐ, phòng, người thuê...";
            txtTimKiem.TextChanged += BoLoc_Changed;

            lblLocTrangThai.Location = new Point(400, 212);
            lblLocTrangThai.Size = new Size(75, 23);
            lblLocTrangThai.Text = "Lọc trạng thái:";
            cboLocTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLocTrangThai.Items.AddRange(new object[] { "Tất cả", "Hiệu lực", "Đã thanh lý" });
            cboLocTrangThai.Location = new Point(480, 209);
            cboLocTrangThai.Size = new Size(170, 23);
            cboLocTrangThai.SelectedIndexChanged += BoLoc_Changed;

            dgvHopDong.AllowUserToAddRows = false;
            dgvHopDong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHopDong.Location = new Point(25, 244);
            dgvHopDong.MultiSelect = false;
            dgvHopDong.ReadOnly = true;
            dgvHopDong.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHopDong.Size = new Size(830, 285);
            dgvHopDong.CellClick += dgvHopDong_CellClick;

            ClientSize = new Size(880, 550);
            Controls.AddRange(new Control[]
            {
                lblTitle, lblMaHD, txtMaHD, lblPhong, cboPhong, lblNguoiThue, cboNguoiThue,
                lblNgayBD, dtpNgayBD, lblNgayKT, dtpNgayKT, lblTienCoc, txtTienCoc,
                lblTrangThai, cboTrangThai, lblTimKiem, txtTimKiem, lblLocTrangThai, cboLocTrangThai,
                btnThem, btnSua, btnXoa, btnLamMoi, dgvHopDong
            });
            Name = "FrmHopDong";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản Lý Hợp Đồng Thuê";
            Load += FrmHopDong_Load;
            ((System.ComponentModel.ISupportInitialize)dgvHopDong).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitle, lblMaHD, lblPhong, lblNguoiThue, lblNgayBD, lblNgayKT, lblTienCoc, lblTrangThai, lblTimKiem, lblLocTrangThai;
        private TextBox txtMaHD, txtTienCoc, txtTimKiem;
        private ComboBox cboPhong, cboNguoiThue, cboTrangThai, cboLocTrangThai;
        private DateTimePicker dtpNgayBD, dtpNgayKT;
        private Button btnThem, btnSua, btnXoa, btnLamMoi;
        private DataGridView dgvHopDong;
    }
}