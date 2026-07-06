using DOAN_CNNET.Model;
using DOAN_CNNET.Model.Bang;
using DOAN_CNNET.QUANLYXETableAdapters;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace DOAN_CNNET
{
    public partial class frmphieusuachua : Form
    {
        PhieuSuaChuaService service = new PhieuSuaChuaService();
        DBConnect db = new DBConnect();
        PHIEUSUA daPhieu = new PHIEUSUA();
        private int currentSTT = -1;

        public frmphieusuachua()
        {
            InitializeComponent();
            this.Load += PHIEUSUACHUA_Load;
            this.btn_Them.Click += Btn_Them_Click;
            this.btn_sua.Click += Btn_sua_Click;
            this.dgvPhieuSuaChua.CellDoubleClick += DgvPhieuSuaChua_CellDoubleClick;
            this.btn_Xoa.Click += Btn_Xoa_Click;
            this.btn_TaoPhieuMoi.Click += Btn_TaoPhieuMoi_Click;
            this.cboMaPhieu.SelectedIndexChanged += cboMaPhieu_SelectedIndexChanged;
            this.txtTienCong.TextChanged += txtTienCong_TextChanged;
            this.txt_SDT.KeyPress += Txt_SDT_KeyPress;
            this.txt_SDT.TextChanged += Txt_SDT_TextChanged;
        }

        private void PHIEUSUACHUA_Load(object sender, EventArgs e)
        {
            LoadDuLieu();
        }

        private void LoadDuLieu()
        {
            dgvPhieuSuaChua.DataSource = db.LoadPhieu_Loi_LK();
            dgvPhieuSuaChua.AutoGenerateColumns = false;
            if (dgvPhieuSuaChua.Columns["MaLK"] != null) dgvPhieuSuaChua.Columns["MaLK"].Visible = false;
            SetColumnDisplayOrder();
            TinhTongThanhTien();
            cboPhuTung.DataSource = service.GetDistinctLinhKien();
            cboPhuTung.DisplayMember = "TenLK";
            cboPhuTung.ValueMember = "MaLK";
            cboPhuTung.Enabled = false;
            txtSoLuong.Enabled = false;
            cbo_nhanvien.DataSource = db.LoadNhanVien();
            cbo_nhanvien.DisplayMember = "HoTen";
            cbo_nhanvien.ValueMember = "MaNV";
            cboMaPhieu.DataSource = db.LoadPhieuSua();
            cboMaPhieu.DisplayMember = "MaPhieu";
            cboMaPhieu.ValueMember = "MaPhieu";
            txtMaPhieu.Text = db.GetNextMaPhieu().ToString();
            txtMaPhieu.ReadOnly = true;
            txtMaPhieu.BackColor = Color.LightGray;
            txtNgayLap.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
        }

        private void Btn_TaoPhieuMoi_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_KhachHang.Text) || string.IsNullOrWhiteSpace(txtBienSo.Text) ||
                string.IsNullOrWhiteSpace(txt_SDT.Text) || string.IsNullOrWhiteSpace(txtLoi.Text) ||
                cbo_nhanvien.SelectedIndex < 0)
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin phiếu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int maPhieuMoi = int.Parse(txtMaPhieu.Text);
                PHIEUSUA phieu = new PHIEUSUA()
                {
                    MaPhieu = maPhieuMoi,
                    NgayLap = DateTime.Now,
                    TenKH = txt_KhachHang.Text.Trim(),
                    SDT = txt_SDT.Text.Trim(),
                    BienSo = txtBienSo.Text.Trim(),
                    MaNV = Convert.ToInt32(cbo_nhanvien.SelectedValue),
                    MoTa = txtLoi.Text.Trim()
                };

                if (db.ThemPhieuMoi(phieu))
                {
                    txtNgayLap.Text = phieu.NgayLap.ToString("dd/MM/yyyy HH:mm");
                    cboMaPhieu.DataSource = db.LoadPhieuSua();
                    cboMaPhieu.SelectedValue = maPhieuMoi;
                    cboPhuTung.Enabled = true;
                    txtSoLuong.Enabled = true;
                    txtTienCong.Enabled = true;
                    dgvPhieuSuaChua.DataSource = service.FilterPhieuDetails(maPhieuMoi);
                    txtMaPhieu.Text = db.GetNextMaPhieu().ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tạo phiếu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Btn_Them_Click(object sender, EventArgs e)
        {
            if (cboPhuTung.SelectedIndex < 0)
            {
                MessageBox.Show("Vui lòng chọn phụ tùng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string bienSo = txtBienSo.Text.Trim();
            string loiNguyen = txtLoi.Text.Trim();
            int soLuong = int.TryParse(txtSoLuong.Text.Trim(), out int sl) ? sl : 0;
            decimal tienCong = decimal.TryParse(txtTienCong.Text.Replace(",", ""), out decimal tc) ? tc : 0;
            int maLinhKien = Convert.ToInt32(cboPhuTung.SelectedValue);
            int maPhieu = int.Parse(txtMaPhieu.Text);
            decimal donGia = service.GetDonGia(maLinhKien);
            decimal chiPhi = donGia;
            PHIEU_SUA_LOI phieu = new PHIEU_SUA_LOI()
            {
                MaPhieu = maPhieu,
                BienSo = bienSo,
                Loi = loiNguyen,
                MaLK = maLinhKien,
                SoLuong = soLuong,
                ChiPhi = chiPhi,
                TienCong = tienCong
            };

            if (service.ThemPhieu(phieu))
            {
                dgvPhieuSuaChua.DataSource = service.FilterPhieuDetails(maPhieu);
                TinhTongThanhTien();
                txtSoLuong.Text = "";
                txtTienCong.Text = "";
                cboPhuTung.SelectedIndex = -1;
            }
        }

        private void Btn_sua_Click(object sender, EventArgs e)
        {
            if (currentSTT <= 0) return;
            int maLK = Convert.ToInt32(cboPhuTung.SelectedValue);
            int soLuong = int.Parse(txtSoLuong.Text);
            decimal tienCong = decimal.Parse(txtTienCong.Text);
            if (service.SuaPhieuSuaLoi(currentSTT, maLK, soLuong, tienCong))
            {
                int maPhieu = int.Parse(txtMaPhieu.Text);
                dgvPhieuSuaChua.DataSource = service.FilterPhieuDetails(maPhieu);
                currentSTT = -1;
            }
        }

        private void Btn_Xoa_Click(object sender, EventArgs e)
        {
            if (currentSTT <= 0) return;
            if (service.XoaPhieuSuaLoi(currentSTT))
            {
                int maPhieu = int.Parse(txtMaPhieu.Text);
                dgvPhieuSuaChua.DataSource = service.FilterPhieuDetails(maPhieu);
                currentSTT = -1;
            }
        }

        private void DgvPhieuSuaChua_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvPhieuSuaChua.Rows[e.RowIndex];
            if (row.Cells["STT"].Value != null) currentSTT = Convert.ToInt32(row.Cells["STT"].Value);
            txtBienSo.Text = row.Cells["BienSo"].Value?.ToString();
            txtLoi.Text = row.Cells["Loi"].Value?.ToString();
            txtSoLuong.Text = row.Cells["SoLuong"].Value?.ToString();
            txtTienCong.Text = row.Cells["TienCong"].Value?.ToString();
            txtNgayLap.Text = row.Cells["NgayLap"].Value?.ToString();
            txtMaPhieu.Text = row.Cells["MaPhieu"].Value?.ToString();
            txtLoi.ReadOnly = true;
            txtLoi.BackColor = Color.LightGray;
        }

        private void ResetControls()
        {
            txtLoi.ReadOnly = false;
            txtLoi.BackColor = Color.White;
            txtSoLuong.Text = "";
            txtTienCong.Text = "";
            cboPhuTung.Enabled = true;
            txtSoLuong.Enabled = true;
            txtTienCong.Enabled = true;
        }

        private void TinhTongThanhTien()
        {
            decimal tong = 0;
            foreach (DataGridViewRow row in dgvPhieuSuaChua.Rows)
            {
                if (row.Cells["ThanhTien"].Value != null && row.Cells["ThanhTien"].Value.ToString() != "")
                    tong += Convert.ToDecimal(row.Cells["ThanhTien"].Value);
            }
            txtThanhToan.Text = tong.ToString("N0");
        }

        private void SetColumnDisplayOrder()
        {
            if (dgvPhieuSuaChua.Columns["STT"] != null) dgvPhieuSuaChua.Columns["STT"].DisplayIndex = 0;
            if (dgvPhieuSuaChua.Columns["MaPhieu"] != null) dgvPhieuSuaChua.Columns["MaPhieu"].DisplayIndex = 1;
            if (dgvPhieuSuaChua.Columns["BienSo"] != null) dgvPhieuSuaChua.Columns["BienSo"].DisplayIndex = 2;
            if (dgvPhieuSuaChua.Columns["NgayLap"] != null) dgvPhieuSuaChua.Columns["NgayLap"].DisplayIndex = 3;
            if (dgvPhieuSuaChua.Columns["Loi"] != null) dgvPhieuSuaChua.Columns["Loi"].DisplayIndex = 4;
            if (dgvPhieuSuaChua.Columns["PhuTung"] != null) dgvPhieuSuaChua.Columns["PhuTung"].DisplayIndex = 5;
            if (dgvPhieuSuaChua.Columns["DonGia"] != null) dgvPhieuSuaChua.Columns["DonGia"].DisplayIndex = 6;
            if (dgvPhieuSuaChua.Columns["SoLuong"] != null) dgvPhieuSuaChua.Columns["SoLuong"].DisplayIndex = 7;
            if (dgvPhieuSuaChua.Columns["TienCong"] != null) dgvPhieuSuaChua.Columns["TienCong"].DisplayIndex = 8;
            if (dgvPhieuSuaChua.Columns["ThanhTien"] != null) dgvPhieuSuaChua.Columns["ThanhTien"].DisplayIndex = 9;
        }

        private void cboMaPhieu_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtLoi.ReadOnly = false;
            txtLoi.BackColor = Color.White;
        }

        private void txtTienCong_TextChanged(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtTienCong.Text.Replace(",", ""), out decimal value))
            {
                int selectionStart = txtTienCong.SelectionStart;
                int length = txtTienCong.SelectionLength;
                txtTienCong.Text = string.Format("{0:N0}", value);
                txtTienCong.SelectionStart = selectionStart + (txtTienCong.Text.Length - selectionStart - length);
            }
        }

        private void Txt_SDT_TextChanged(object sender, EventArgs e)
        {
            if (txt_SDT.Text.Length > 10)
            {
                txt_SDT.Text = txt_SDT.Text.Substring(0, 10);
                txt_SDT.SelectionStart = txt_SDT.Text.Length;
            }
        }

        private void Txt_SDT_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back) e.Handled = true;
        }

        private void dgvPhieuSuaChua_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            TinhTongThanhTien();
        }
    }
}
