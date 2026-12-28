using QuanLyNhaTro.BLL;
using QuanLyNhaTro.DTO;

namespace QuanLyNhaTro.GUI
{
    public partial class FrmHopDong : Form
    {
        private readonly HopDongBLL _bll = new HopDongBLL();
        private string _maPhongDangChon = string.Empty;
        private bool _dangNapCombo = false;

        public FrmHopDong()
        {
            InitializeComponent();
        }

        private void FrmHopDong_Load(object sender, EventArgs e)
        {
            cboTrangThai.SelectedIndex = 0;
            cboLocTrangThai.SelectedIndex = 0;
            dtpNgayBD.Value = DateTime.Today;
            dtpNgayKT.Value = DateTime.Today.AddMonths(6);
            NapComboBox();
            NapDanhSachHopDong();
        }

        private void NapComboBox(string baoGomMaPhong = "")
        {
            _dangNapCombo = true;
            try
            {
                cboPhong.DataSource = _bll.LayPhongTrong(baoGomMaPhong);
                cboPhong.DisplayMember = "TenPhong";
                cboPhong.ValueMember = "MaPhong";

                cboNguoiThue.DataSource = _bll.LayNguoiThue();
                cboNguoiThue.DisplayMember = "HoTen";
                cboNguoiThue.ValueMember = "MaKhachThue";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải được danh sách phòng/người thuê: " + ex.Message, "Thông báo");
            }
            finally
            {
                _dangNapCombo = false;
            }
        }

        private void NapDanhSachHopDong()
        {
            try
            {
                string tuKhoa = txtTimKiem.Text.Trim();
                string locTrangThai = cboLocTrangThai.Text;
                dgvHopDong.DataSource = _bll.LayDanhSachHopDong(tuKhoa, locTrangThai);

                if (dgvHopDong.Columns["MaHD"] is DataGridViewColumn colMaHD)
                    colMaHD.HeaderText = "Mã HĐ";
                if (dgvHopDong.Columns["MaPhong"] is DataGridViewColumn colMaPhong)
                    colMaPhong.HeaderText = "Mã phòng";
                if (dgvHopDong.Columns["TenPhong"] is DataGridViewColumn colTenPhong)
                    colTenPhong.HeaderText = "Tên phòng";
               if (dgvHopDong.Columns["MaNguoiThue"] is DataGridViewColumn colMaNT)
                    colMaNT.HeaderText = "Mã khách";
                if (dgvHopDong.Columns["TenNguoiThue"] is DataGridViewColumn colTenNT)
                    colTenNT.HeaderText = "Người thuê";
                if (dgvHopDong.Columns["NgayBatDau"] is DataGridViewColumn colNgayBD)
                {
                    colNgayBD.HeaderText = "Ngày bắt đầu";
                     colNgayBD.DefaultCellStyle.Format = "dd/MM/yyyy";
                }
                if (dgvHopDong.Columns["NgayKetThuc"] is DataGridViewColumn colNgayKT)
                {
                    colNgayKT.HeaderText = "Ngày kết thúc";
                    colNgayKT.DefaultCellStyle.Format = "dd/MM/yyyy";
                }
                if (dgvHopDong.Columns["TienCoc"] is DataGridViewColumn colTienCoc)
                {
                   colTienCoc.HeaderText = "Tiền cọc";
                   colTienCoc.DefaultCellStyle.Format = "N0";
                }
                if (dgvHopDong.Columns["TrangThai"] is DataGridViewColumn colTrangThai)
                    colTrangThai.HeaderText = "Trạng thái";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách hợp đồng: " + ex.Message, "Lỗi");
            }
        }

        private void BoLoc_Changed(object? sender, EventArgs e)
        {
            if (_dangNapCombo) return;
            NapDanhSachHopDong();
        }

        private void btnThem_Click(object? sender, EventArgs e)
        {
            if (!decimal.TryParse(txtTienCoc.Text.Trim(), out decimal tienCoc))
            {
                MessageBox.Show("Tiền cọc phải là số hợp lệ.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var hd = new HopDongDTO
            {
                MaHD = txtMaHD.Text.Trim(),
                MaPhong = cboPhong.SelectedValue?.ToString() ?? string.Empty,
                MaNguoiThue = cboNguoiThue.SelectedValue?.ToString() ?? string.Empty,
                NgayBatDau = dtpNgayBD.Value.Date,
                NgayKetThuc = dtpNgayKT.Value.Date,
                TienCoc = tienCoc,
                TrangThai = cboTrangThai.Text
            };

            string kq = _bll.ThemHopDong(hd);
            if (kq == "OK")
            {
                MessageBox.Show("Thêm hợp đồng thành công.", "Thông báo");
                LamMoiForm();
            }
            else
            {
                MessageBox.Show(kq, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSua_Click(object? sender, EventArgs e)
        {
            if (!decimal.TryParse(txtTienCoc.Text.Trim(), out decimal tienCoc))
            {
                MessageBox.Show("Tiền cọc phải là số hợp lệ.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var hd = new HopDongDTO
            {
                MaHD = txtMaHD.Text.Trim(),
                MaPhong = cboPhong.SelectedValue?.ToString() ?? _maPhongDangChon,
                MaNguoiThue = cboNguoiThue.SelectedValue?.ToString() ?? string.Empty,
                NgayBatDau = dtpNgayBD.Value.Date,
                NgayKetThuc = dtpNgayKT.Value.Date,
                TienCoc = tienCoc,
                TrangThai = cboTrangThai.Text
            };

            string kq = _bll.SuaHopDong(hd, _maPhongDangChon);
            if (kq == "OK")
            {
                MessageBox.Show("Cập nhật hợp đồng thành công.", "Thông báo");
                LamMoiForm();
            }
            else
            {
                MessageBox.Show(kq, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnXoa_Click(object? sender, EventArgs e)
        {
            string maHD = txtMaHD.Text.Trim();
            if (string.IsNullOrWhiteSpace(maHD))
            {
                MessageBox.Show("Chọn một hợp đồng trên bảng để xóa.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show($"Xóa hợp đồng '{maHD}'?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                string kq = _bll.XoaHopDong(maHD, _maPhongDangChon);
                if (kq == "OK")
                {
                    MessageBox.Show("Đã xóa hợp đồng.", "Thông báo");
                    LamMoiForm();
                }
                else
                {
                    MessageBox.Show(kq, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dgvHopDong_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvHopDong.Rows[e.RowIndex];
            string maHD = row.Cells["MaHD"].Value?.ToString() ?? string.Empty;
            string maPhong = row.Cells["MaPhong"].Value?.ToString() ?? string.Empty;
            string maNguoiThue = row.Cells["MaNguoiThue"].Value?.ToString() ?? string.Empty;

            NapComboBox(maPhong);

            txtMaHD.Text = maHD;
            txtMaHD.Enabled = false;
            _maPhongDangChon = maPhong;

            if (!string.IsNullOrEmpty(maPhong)) cboPhong.SelectedValue = maPhong;
            if (!string.IsNullOrEmpty(maNguoiThue)) cboNguoiThue.SelectedValue = maNguoiThue;

            if (row.Cells["NgayBatDau"].Value != null)
                dtpNgayBD.Value = Convert.ToDateTime(row.Cells["NgayBatDau"].Value);
            if (row.Cells["NgayKetThuc"].Value != null)
                dtpNgayKT.Value = Convert.ToDateTime(row.Cells["NgayKetThuc"].Value);

            txtTienCoc.Text = row.Cells["TienCoc"].Value?.ToString() ?? "0";
            cboTrangThai.Text = row.Cells["TrangThai"].Value?.ToString() ?? "Hiệu lực";
        }

        private void btnLamMoi_Click(object? sender, EventArgs e) => LamMoiForm();

        private void LamMoiForm()
        {
            txtMaHD.Clear();
            txtMaHD.Enabled = true;
            _maPhongDangChon = string.Empty;
            txtTienCoc.Clear();
            dtpNgayBD.Value = DateTime.Today;
            dtpNgayKT.Value = DateTime.Today.AddMonths(6);
            cboTrangThai.SelectedIndex = 0;

            NapComboBox();
            NapDanhSachHopDong();
        }
    }
}