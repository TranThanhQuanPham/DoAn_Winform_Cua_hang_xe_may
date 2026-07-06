using DOAN_CNNET.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DOAN_CNNET
{
    public partial class frmQuanly : Form
    {
        DBConnect db= new DBConnect();

        BindingSource bindingSource = new BindingSource(); 
        TextBox txtTimKiem = new TextBox(); 
        ComboBox cboLocPhanQuyen = new ComboBox(); 
        public frmQuanly()
        {
            InitializeComponent();
            this.Load += FrmQuanly_Load;
            this.btn_Them.Click += Btn_Them_Click;
            this.btn_Sua.Click += Btn_Sua_Click;
            this.btn_close.Click += Btn_close_Click;
            this.btn_Clear.Click += Btn_Clear_Click;
        }

        private void Btn_Clear_Click(object sender, EventArgs e)
        {
            txtHoTen.Clear();
            txtTaiKhoan.Clear();
            txtMatKhau.Clear();
            txtLuong.Clear();
            txtChucVu.Clear();

            cboPhanQuyen.SelectedIndex = -1;
            cboTrangThai.SelectedIndex = -1;
        }

        private void Btn_close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Btn_Sua_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvNhanVien.CurrentRow == null)
                {
                    MessageBox.Show("Vui lòng chọn nhân viên cần sửa!");
                    return;
                }

                var value = dgvNhanVien.CurrentRow.Cells["MaNV"].Value;
                if (value == null || value == DBNull.Value)
                {
                    MessageBox.Show("Mã NV không hợp lệ!");
                    return;
                }

                int maNV = int.Parse(value.ToString());

                if (!decimal.TryParse(txtLuong.Text.Replace(",", ""), out decimal luong))
                {
                    MessageBox.Show("Lương không hợp lệ!");
                    return;
                }

                NHANVIEN nv = new NHANVIEN()
                {
                    MaNV = maNV,
                    HoTen = txtHoTen.Text.Trim(),
                    ChucVu = txtChucVu.Text.Trim(),
                    TaiKhoan = txtTaiKhoan.Text.Trim(),
                    MatKhau = HashPassword(txtMatKhau.Text.Trim()),
                    PhanQuyen = cboPhanQuyen.Text.Trim(),
                    Luong = luong,
                    TrangThai = cboTrangThai.Text.Trim()
                };

                if (db.SuaNV(nv))
                {
                    MessageBox.Show("Cập nhật thành công!");
                    LoadDuLieu();
                    Btn_Clear_Click(sender, e);
                }
                else
                {
                    MessageBox.Show("Cập nhật thất bại!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void Btn_Them_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtHoTen.Text) ||
                    string.IsNullOrWhiteSpace(txtTaiKhoan.Text) ||
                    string.IsNullOrWhiteSpace(txtMatKhau.Text) ||
                    cboPhanQuyen.SelectedIndex == -1 ||
                    cboTrangThai.SelectedIndex == -1)
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                    return;
                }

                if (!decimal.TryParse(txtLuong.Text.Replace(",", ""), out decimal luong))
                {
                    MessageBox.Show("Lương không hợp lệ!");
                    return;
                }

                NHANVIEN nv = new NHANVIEN()
                {
                    HoTen = txtHoTen.Text.Trim(),
                    ChucVu = txtChucVu.Text.Trim(),
                    TaiKhoan = txtTaiKhoan.Text.Trim(),
                    MatKhau = HashPassword(txtMatKhau.Text.Trim()),
                    PhanQuyen = cboPhanQuyen.Text.Trim(),
                    Luong = luong,
                    TrangThai = cboTrangThai.Text.Trim()
                };

                if (db.ThemNV(nv))
                {
                    MessageBox.Show("Thêm nhân viên thành công!");
                    LoadDuLieu();
                    Btn_Clear_Click(sender, e);
                }
                else
                {
                    MessageBox.Show("Thêm thất bại!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void FrmQuanly_Load(object sender, EventArgs e)
        {
            CauHinhGiaoDien_HienDai();
            LoadDuLieu();
        }

        private void LoadDuLieu()
        {
            DataTable dt = db.LoadNhanVien();

            bindingSource.DataSource = dt;

            this.dgvNhanVien.DataSource = bindingSource;

            if (dgvNhanVien.Columns.Count > 0)
            {
                dgvNhanVien.Columns["MaNV"].HeaderText = "Mã NV";
                dgvNhanVien.Columns["HoTen"].HeaderText = "Họ Và Tên";
                dgvNhanVien.Columns["ChucVu"].HeaderText = "Chức Vụ";
                dgvNhanVien.Columns["TaiKhoan"].HeaderText = "Tài Khoản";
                dgvNhanVien.Columns["MatKhau"].HeaderText = "Mật Khẩu";
                dgvNhanVien.Columns["PhanQuyen"].HeaderText = "Phân Quyền";
                dgvNhanVien.Columns["Luong"].HeaderText = "Lương";
                dgvNhanVien.Columns["TrangThai"].HeaderText = "Trạng Thái";

                dgvNhanVien.Columns["Luong"].DefaultCellStyle.Format = "N0";
                dgvNhanVien.Columns["Luong"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvNhanVien.Columns["HoTen"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }

            if (dt.Rows.Count > 0)
            {
                var distinctPQ = dt.AsEnumerable()
                                   .GroupBy(r => r.Field<string>("PhanQuyen"))
                                   .Select(g => g.First())
                                   .CopyToDataTable();

                cboPhanQuyen.DataSource = distinctPQ;
                cboPhanQuyen.DisplayMember = "PhanQuyen";
                cboPhanQuyen.ValueMember = "PhanQuyen";

                var distinctTT = dt.AsEnumerable()
                                   .GroupBy(r => r.Field<string>("TrangThai"))
                                   .Select(g => g.First())
                                   .CopyToDataTable();

                cboTrangThai.DataSource = distinctTT;
                cboTrangThai.DisplayMember = "TrangThai";
                cboTrangThai.ValueMember = "TrangThai";

                DataTable dtLoc = distinctPQ.Copy();
                DataRow dr = dtLoc.NewRow();
                dr["PhanQuyen"] = "Tất cả";
                dtLoc.Rows.InsertAt(dr, 0);

                cboLocPhanQuyen.DataSource = dtLoc;
                cboLocPhanQuyen.DisplayMember = "PhanQuyen";
                cboLocPhanQuyen.ValueMember = "PhanQuyen";
                cboLocPhanQuyen.SelectedIndex = 0; 
            }

            foreach (DataGridViewRow row in dgvNhanVien.Rows)
            {
                if (row.Cells["TrangThai"].Value != null && row.Cells["TrangThai"].Value.ToString().Trim().ToLower() == "nghỉ làm")
                {
                    row.DefaultCellStyle.BackColor = Color.LightCoral;
                    row.DefaultCellStyle.ForeColor = Color.White;
                }
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void dgvNhanVien_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvNhanVien.CurrentRow == null) return;

            txtHoTen.Text = dgvNhanVien.CurrentRow.Cells["HoTen"].Value.ToString();
            txtChucVu.Text = dgvNhanVien.CurrentRow.Cells["ChucVu"].Value.ToString();
            txtTaiKhoan.Text = dgvNhanVien.CurrentRow.Cells["TaiKhoan"].Value.ToString();
            txtMatKhau.Text = dgvNhanVien.CurrentRow.Cells["MatKhau"].Value.ToString();
            cboPhanQuyen.Text = dgvNhanVien.CurrentRow.Cells["PhanQuyen"].Value.ToString();
            cboTrangThai.Text = dgvNhanVien.CurrentRow.Cells["TrangThai"].Value.ToString();

            if (decimal.TryParse(dgvNhanVien.CurrentRow.Cells["Luong"].Value.ToString(), out decimal giaBan))
            {
                txtLuong.Text = string.Format("{0:N0}", giaBan);
            }
            else
            {
                txtLuong.Text = "0";
            }

        }

        private void CauHinhGiaoDien_HienDai()
        {
            this.Size = new Size(1350, 800);
            this.StartPosition = FormStartPosition.CenterScreen;

            MenuStrip menuGoc = null;
            foreach (Control c in this.Controls) if (c is MenuStrip) menuGoc = (MenuStrip)c;

            this.Controls.Clear();
            if (menuGoc != null) this.Controls.Add(menuGoc);

            SplitContainer mainSplit = new SplitContainer();
            mainSplit.Dock = DockStyle.Fill;
            mainSplit.FixedPanel = FixedPanel.Panel1;
            mainSplit.BackColor = Color.WhiteSmoke;
            mainSplit.SplitterWidth = 5;

            SplitContainer leftSplit = new SplitContainer();
            leftSplit.Dock = DockStyle.Fill;
            leftSplit.Orientation = Orientation.Horizontal; 
            leftSplit.FixedPanel = FixedPanel.Panel2; 
            leftSplit.Panel2MinSize = 100;
            leftSplit.SplitterWidth = 1;
            leftSplit.IsSplitterFixed = true;

            GroupBox grpInfo = new GroupBox();
            grpInfo.Text = " THÔNG TIN NHÂN VIÊN ";
            grpInfo.Dock = DockStyle.Fill;
            grpInfo.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            grpInfo.ForeColor = Color.DarkSlateGray;
            grpInfo.Padding = new Padding(10);

            FlowLayoutPanel inputPanel = new FlowLayoutPanel();
            inputPanel.Dock = DockStyle.Fill;
            inputPanel.FlowDirection = FlowDirection.TopDown;
            inputPanel.AutoScroll = true;
            inputPanel.WrapContents = false;

            void AddField(string labelText, Control ctrl)
            {
                if (ctrl == null) return;
                Panel p = new Panel();
                p.Size = new Size(380, 65);
                Label lbl = new Label();
                lbl.Text = labelText;
                lbl.Font = new Font("Segoe UI", 9, FontStyle.Regular);
                lbl.ForeColor = Color.Black;
                lbl.Parent = p;
                lbl.Dock = DockStyle.Top;
                lbl.Height = 20;

                if (ctrl.Parent != null) ctrl.Parent.Controls.Remove(ctrl);
                ctrl.Parent = p;
                ctrl.Dock = DockStyle.Bottom;
                ctrl.Font = new Font("Segoe UI", 11, FontStyle.Regular);
                ctrl.Visible = true;
                ctrl.Width = 360;
                ctrl.Height = 30;
                if (ctrl is TextBox txt) { txt.BorderStyle = BorderStyle.FixedSingle; txt.BackColor = Color.AliceBlue; }
                inputPanel.Controls.Add(p);
            }

            AddField("Họ và Tên:", txtHoTen);
            AddField("Chức vụ:", txtChucVu);
            AddField("Tài khoản:", txtTaiKhoan);
            AddField("Mật khẩu:", txtMatKhau);
            AddField("Lương cơ bản:", txtLuong);
            AddField("Phân quyền:", cboPhanQuyen);
            AddField("Trạng thái:", cboTrangThai);

            grpInfo.Controls.Add(inputPanel);
            leftSplit.Panel1.Controls.Add(grpInfo);
            leftSplit.Panel1.Padding = new Padding(10);

            FlowLayoutPanel btnPanel = new FlowLayoutPanel();
            btnPanel.Dock = DockStyle.Fill;
            btnPanel.BackColor = Color.White;
            btnPanel.FlowDirection = FlowDirection.LeftToRight;
            btnPanel.Padding = new Padding(10, 15, 0, 0);

            void StyleButton(Button btn, Color color)
            {
                if (btn == null) return;
                if (btn.Parent != null) btn.Parent.Controls.Remove(btn);
                btn.Parent = btnPanel;
                btn.Size = new Size(100, 45);
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.BackColor = color;
                btn.ForeColor = Color.White;
                btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                btn.Margin = new Padding(5);
                btn.Visible = true;
                btn.Anchor = AnchorStyles.None;
            }

            if (btn_Them != null) StyleButton(btn_Them, Color.SeaGreen);
            if (btn_Sua != null) StyleButton(btn_Sua, Color.Orange);
            if (btn_Clear != null) StyleButton(btn_Clear, Color.SteelBlue);
            if (btn_close != null) StyleButton(btn_close, Color.IndianRed);

            leftSplit.Panel2.Controls.Add(btnPanel);
            mainSplit.Panel1.Controls.Add(leftSplit);

            Panel headerPanel = new Panel();
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Height = 60;
            headerPanel.BackColor = Color.White;
            headerPanel.Padding = new Padding(10);
            headerPanel.Paint += (s, e) => { e.Graphics.DrawLine(Pens.Silver, 0, headerPanel.Height - 1, headerPanel.Width, headerPanel.Height - 1); };

            Label lblTim = new Label { Text = "Tìm kiếm:", AutoSize = true, Location = new Point(10, 22), Font = new Font("Segoe UI", 10) };
            if (txtTimKiem == null) txtTimKiem = new TextBox();
            txtTimKiem.Parent = headerPanel;
            txtTimKiem.Location = new Point(80, 20);
            txtTimKiem.Size = new Size(220, 25);
            txtTimKiem.Font = new Font("Segoe UI", 10);
            txtTimKiem.TextChanged -= TxtTimKiem_TextChanged;
            txtTimKiem.TextChanged += TxtTimKiem_TextChanged;

            Label lblLoc = new Label { Text = "Lọc Quyền:", AutoSize = true, Location = new Point(320, 22), Font = new Font("Segoe UI", 10) };
            if (cboLocPhanQuyen == null) cboLocPhanQuyen = new ComboBox();
            cboLocPhanQuyen.Parent = headerPanel;
            cboLocPhanQuyen.Location = new Point(400, 20);
            cboLocPhanQuyen.Size = new Size(150, 25);
            cboLocPhanQuyen.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLocPhanQuyen.Font = new Font("Segoe UI", 10);
            cboLocPhanQuyen.SelectedIndexChanged -= CboLocPhanQuyen_SelectedIndexChanged;
            cboLocPhanQuyen.SelectedIndexChanged += CboLocPhanQuyen_SelectedIndexChanged;

            headerPanel.Controls.Add(lblTim);
            headerPanel.Controls.Add(lblLoc);

            Panel bodyPanel = new Panel();
            bodyPanel.Dock = DockStyle.Fill;
            bodyPanel.Padding = new Padding(0, 5, 0, 0);
            bodyPanel.BackColor = Color.WhiteSmoke;

            if (dgvNhanVien != null)
            {
                if (dgvNhanVien.Parent != null) dgvNhanVien.Parent.Controls.Remove(dgvNhanVien);
                dgvNhanVien.Parent = bodyPanel;
                dgvNhanVien.Dock = DockStyle.Fill;
                dgvNhanVien.BorderStyle = BorderStyle.None;
                dgvNhanVien.BackgroundColor = Color.White;
                dgvNhanVien.EnableHeadersVisualStyles = false;
                dgvNhanVien.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
                dgvNhanVien.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(20, 25, 72);
                dgvNhanVien.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                dgvNhanVien.ColumnHeadersHeight = 40;
                dgvNhanVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
                dgvNhanVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvNhanVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            }

            mainSplit.Panel2.Controls.Add(bodyPanel);
            mainSplit.Panel2.Controls.Add(headerPanel);
            headerPanel.SendToBack();
            bodyPanel.BringToFront();
            this.Controls.Add(mainSplit);
            if (menuGoc != null) mainSplit.BringToFront();

            try
            {
                mainSplit.SplitterDistance = 450;
                mainSplit.Panel1MinSize = 450;

                int height = leftSplit.Height;
                if (height > 150)
                {
                    leftSplit.SplitterDistance = height - 120;
                }
            }
            catch
            {
            }
        }

        private void XuLyLocDuLieu()
        {
            try
            {
                if (bindingSource.DataSource == null) return;

                string filter = "1=1"; 

                string tuKhoa = txtTimKiem.Text.Trim();
                if (!string.IsNullOrEmpty(tuKhoa))
                {
                    filter += string.Format(" AND (HoTen LIKE '%{0}%' OR TaiKhoan LIKE '%{0}%')", tuKhoa);
                }

                if (cboLocPhanQuyen.SelectedIndex > 0) 
                {
                    string quyen = cboLocPhanQuyen.SelectedValue.ToString();
                    filter += string.Format(" AND PhanQuyen = '{0}'", quyen);
                }

                bindingSource.Filter = filter;
            }
            catch (Exception ex)
            {
            }
        }

        private void TxtTimKiem_TextChanged(object sender, EventArgs e)
        {
            XuLyLocDuLieu();
        }

        private void CboLocPhanQuyen_SelectedIndexChanged(object sender, EventArgs e)
        {
            XuLyLocDuLieu();
        }
        private string HashPassword(string password)
        {
            using (var sha = System.Security.Cryptography.SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(password);
                byte[] hash = sha.ComputeHash(bytes);
                return BitConverter.ToString(hash).Replace("-", "").ToLower();
            }
        }


    }
}
