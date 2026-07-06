using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using DOAN_CNNET.QUANLYXETableAdapters;

namespace DOAN_CNNET
{
    public partial class KhachHang_Form : Form
    {
        // 1. Adapter & Data
        KHACHHANGTableAdapter adapter = new KHACHHANGTableAdapter();
        QUANLYXE.KHACHHANGDataTable dtKhachHang;

        // 2. Controls (Khai báo lại để tự quản lý)
        private TextBox txtMaKH, txtTenKH, txtSDT, txtDiaChi, txtEmail, txtTimKiem;
        private DateTimePicker dateTimePicker1;
        private Button btnThem, btnSua, btnXoa, btnClear, btnTim;
        private DataGridView dgvKhachHang;

        // 3. Control Layout
        private SplitContainer mainSplit;
        private SplitContainer leftSplit;

        public KhachHang_Form()
        {
            InitializeComponent();
        }

        private void KhachHang_Form_Load(object sender, EventArgs e)
        {
            // Xóa sạch giao diện cũ Designer
            this.Controls.Clear();
            this.IsMdiContainer = false;

            // Xây dựng giao diện chuẩn Quản Lý
            CauHinhGiaoDien_HienDai();

            // Nạp dữ liệu
            LoadDuLieu();
        }

        // =========================================================================
        // PHẦN 1: CẤU HÌNH GIAO DIỆN (COPY STYLE TỪ FRM QUẢN LÝ)
        // =========================================================================
        private void CauHinhGiaoDien_HienDai()
        {
            // 1. Setup Form
            this.Size = new Size(1350, 800);
            this.WindowState = FormWindowState.Maximized;
            this.Text = "QUẢN LÝ KHÁCH HÀNG";
            this.StartPosition = FormStartPosition.CenterScreen;

            MenuStrip menu = null;
            foreach (Control c in this.Controls) if (c is MenuStrip) menu = (MenuStrip)c;
            if (menu != null) this.Controls.Add(menu);

            // 2. Main Split (Chia Trái - Phải)
            mainSplit = new SplitContainer();
            mainSplit.Dock = DockStyle.Fill;
            mainSplit.FixedPanel = FixedPanel.Panel1; // Cố định khung trái
            mainSplit.BackColor = Color.WhiteSmoke;
            mainSplit.SplitterWidth = 5;

            // =================================================================
            // A. KHUNG TRÁI (NHẬP LIỆU & NÚT) - DÙNG NESTED SPLIT
            // =================================================================
            leftSplit = new SplitContainer();
            leftSplit.Dock = DockStyle.Fill;
            leftSplit.Orientation = Orientation.Horizontal; // Cắt ngang
            leftSplit.FixedPanel = FixedPanel.Panel2; // Cố định phần dưới (Nút bấm)
            leftSplit.Panel2MinSize = 80;
            leftSplit.SplitterWidth = 1;
            leftSplit.IsSplitterFixed = true;

            // --- 1. Phần Trên: GroupBox Thông tin ---
            GroupBox grpInfo = new GroupBox();
            grpInfo.Text = " THÔNG TIN KHÁCH HÀNG ";
            grpInfo.Dock = DockStyle.Fill;
            grpInfo.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            grpInfo.ForeColor = Color.DarkSlateGray;
            grpInfo.Padding = new Padding(10);

            FlowLayoutPanel inputPanel = new FlowLayoutPanel();
            inputPanel.Dock = DockStyle.Fill;
            inputPanel.FlowDirection = FlowDirection.TopDown;
            inputPanel.AutoScroll = true;
            inputPanel.WrapContents = false;

            // Hàm tạo field (Giống frmQuanly)
            void AddField(string labelText, Control ctrl)
            {
                if (ctrl == null) return;
                Panel p = new Panel { Size = new Size(380, 65) };
                Label lbl = new Label { Text = labelText, Parent = p, Dock = DockStyle.Top, Height = 20, ForeColor = Color.Black, Font = new Font("Segoe UI", 9, FontStyle.Regular) };

                if (ctrl.Parent != null) ctrl.Parent.Controls.Remove(ctrl);
                ctrl.Parent = p;
                ctrl.Dock = DockStyle.Bottom;
                ctrl.Height = 30;
                ctrl.Font = new Font("Segoe UI", 11);

                if (ctrl is TextBox) { ((TextBox)ctrl).BorderStyle = BorderStyle.FixedSingle; ctrl.BackColor = Color.AliceBlue; }
                inputPanel.Controls.Add(p);
            }

            // Init Controls
            txtMaKH = new TextBox { ReadOnly = true, Text = "0", BackColor = Color.LightGray };
            txtTenKH = new TextBox();
            txtSDT = new TextBox();
            txtDiaChi = new TextBox();
            txtEmail = new TextBox();
            dateTimePicker1 = new DateTimePicker { Format = DateTimePickerFormat.Short };

            AddField("Mã Khách Hàng:", txtMaKH);
            AddField("Họ và Tên:", txtTenKH);
            AddField("Số Điện Thoại:", txtSDT);
            AddField("Ngày Sinh:", dateTimePicker1);
            AddField("Địa Chỉ:", txtDiaChi);
            AddField("Email:", txtEmail);

            grpInfo.Controls.Add(inputPanel);
            leftSplit.Panel1.Controls.Add(grpInfo);
            leftSplit.Panel1.Padding = new Padding(10);

            // --- 2. Phần Dưới: Nút Bấm (Style frmQuanly) ---
            FlowLayoutPanel btnPanel = new FlowLayoutPanel();
            btnPanel.Dock = DockStyle.Fill;
            btnPanel.BackColor = Color.White;
            btnPanel.FlowDirection = FlowDirection.LeftToRight;
            btnPanel.Padding = new Padding(10, 15, 0, 0);

            void StyleButton(ref Button btn, string text, Color color)
            {
                btn = new Button();
                btn.Text = text;
                btn.Parent = btnPanel;
                btn.Size = new Size(90, 45);
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.BackColor = color;
                btn.ForeColor = Color.White;
                btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                btn.Margin = new Padding(5);
                btn.Cursor = Cursors.Hand;
            }

            StyleButton(ref btnThem, "Thêm", Color.SeaGreen); btnThem.Click += btnThem_Click;
            StyleButton(ref btnSua, "Sửa", Color.Orange); btnSua.Click += btnSua_Click;
            StyleButton(ref btnClear, "Clear", Color.SteelBlue); btnClear.Click += btnClear_Click;
            StyleButton(ref btnXoa, "Xóa", Color.IndianRed); btnXoa.Click += btnXoa_Click;

            leftSplit.Panel2.Controls.Add(btnPanel);
            mainSplit.Panel1.Controls.Add(leftSplit);

            // =================================================================
            // B. CẤU HÌNH BÊN PHẢI (GRID & TÌM KIẾM)
            // =================================================================

            // 1. Header Tìm kiếm
            Panel headerPanel = new Panel();
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Height = 60;
            headerPanel.BackColor = Color.White;
            headerPanel.Padding = new Padding(10);
            headerPanel.Paint += (s, ev) => { ev.Graphics.DrawLine(Pens.Silver, 0, headerPanel.Height - 1, headerPanel.Width, headerPanel.Height - 1); };

            Label lblTim = new Label { Text = "Tìm kiếm:", AutoSize = true, Location = new Point(10, 22), Font = new Font("Segoe UI", 10) };
            txtTimKiem = new TextBox { Parent = headerPanel, Location = new Point(80, 20), Size = new Size(300, 25), Font = new Font("Segoe UI", 10), BorderStyle = BorderStyle.FixedSingle };
            // btnTim = new Button { Text = "Tìm", Parent = headerPanel, Location = new Point(400, 18), Size = new Size(80, 30), BackColor = Color.FromArgb(0, 122, 204), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            // btnTim.FlatAppearance.BorderSize = 0; btnTim.Click += btnTim_Click;
            // Gán sự kiện tìm kiếm tự động khi gõ
            txtTimKiem.TextChanged += btnTim_Click;

            headerPanel.Controls.Add(lblTim);
            // headerPanel.Controls.Add(btnTim);

            // 2. Grid View (Style Xanh Đậm chuẩn frmQuanly)
            Panel bodyPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 5, 0, 0), BackColor = Color.WhiteSmoke };
            dgvKhachHang = new DataGridView();
            dgvKhachHang.Parent = bodyPanel;
            dgvKhachHang.Dock = DockStyle.Fill;
            dgvKhachHang.BorderStyle = BorderStyle.None;
            dgvKhachHang.BackgroundColor = Color.White;
            dgvKhachHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKhachHang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKhachHang.ReadOnly = true;
            dgvKhachHang.RowHeadersVisible = false;
            dgvKhachHang.CellClick += dgvKhachHang_CellClick;

            // Style Header Xanh Đậm
            dgvKhachHang.EnableHeadersVisualStyles = false;
            dgvKhachHang.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvKhachHang.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(20, 25, 72); // Xanh Đậm
            dgvKhachHang.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvKhachHang.ColumnHeadersHeight = 40;
            dgvKhachHang.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvKhachHang.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // Style Rows
            dgvKhachHang.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
            dgvKhachHang.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgvKhachHang.RowTemplate.Height = 30;

            mainSplit.Panel2.Controls.Add(bodyPanel);
            mainSplit.Panel2.Controls.Add(headerPanel);
            headerPanel.SendToBack();
            bodyPanel.BringToFront();

            // --- HOÀN TẤT ---
            this.Controls.Add(mainSplit);
            if (menu != null) mainSplit.BringToFront();

            // Fix kích thước an toàn
            try
            {
                mainSplit.SplitterDistance = 450;
                mainSplit.Panel1MinSize = 450;
                int h = this.ClientSize.Height;
                if (h > 150) leftSplit.SplitterDistance = h - 120;
            }
            catch { }
        }

        // =========================================================================
        // PHẦN 2: LOGIC XỬ LÝ (GIỮ NGUYÊN)
        // =========================================================================

        private void LoadDuLieu()
        {
            try
            {
                dtKhachHang = adapter.GetData();
                dgvKhachHang.DataSource = dtKhachHang;

                // Đặt tên cột (Nếu cần thiết)
                if (dgvKhachHang.Columns.Count >= 6)
                {
                    dgvKhachHang.Columns[0].HeaderText = "Mã KH";
                    dgvKhachHang.Columns[1].HeaderText = "Họ và Tên";
                    dgvKhachHang.Columns[2].HeaderText = "SĐT";
                    dgvKhachHang.Columns[3].HeaderText = "Địa Chỉ";
                    dgvKhachHang.Columns[4].HeaderText = "Ngày Sinh";
                    dgvKhachHang.Columns[5].HeaderText = "Email";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }

        private void dgvKhachHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvKhachHang.Rows[e.RowIndex];
                if (row.Cells[0].Value != null) txtMaKH.Text = row.Cells[0].Value.ToString();
                if (row.Cells[1].Value != null) txtTenKH.Text = row.Cells[1].Value.ToString();
                if (row.Cells[2].Value != null) txtSDT.Text = row.Cells[2].Value.ToString();
                if (row.Cells[3].Value != null) txtDiaChi.Text = row.Cells[3].Value.ToString();
                if (row.Cells[4].Value != null && row.Cells[4].Value.ToString() != "")
                    dateTimePicker1.Value = Convert.ToDateTime(row.Cells[4].Value);
                if (row.Cells[5].Value != null) txtEmail.Text = row.Cells[5].Value.ToString();
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                adapter.Insert(txtTenKH.Text, txtSDT.Text, txtDiaChi.Text, dateTimePicker1.Value, txtEmail.Text);
                MessageBox.Show("Thêm thành công!");
                LoadDuLieu(); ClearText();
            }
            catch (Exception ex) { MessageBox.Show("Lỗi thêm: " + ex.Message); }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtMaKH.Text)) return;
                int maKH = int.Parse(txtMaKH.Text);
                var row = dtKhachHang.FindByMaKH(maKH);
                if (row != null)
                {
                    row.TenKH = txtTenKH.Text; row.SDT = txtSDT.Text; row.DiaChi = txtDiaChi.Text;
                    row.NgaySinh = dateTimePicker1.Value; row.Email = txtEmail.Text;
                    adapter.Update(dtKhachHang);
                    MessageBox.Show("Sửa thành công!"); ClearText();
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi sửa: " + ex.Message); }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaKH.Text)) return;
            if (MessageBox.Show("Bạn muốn xóa?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    int maKH = int.Parse(txtMaKH.Text);
                    var row = dtKhachHang.FindByMaKH(maKH);
                    if (row != null) { row.Delete(); adapter.Update(dtKhachHang); MessageBox.Show("Xóa thành công!"); ClearText(); }
                }
                catch (Exception ex) { MessageBox.Show("Lỗi xóa: " + ex.Message); }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearText(); LoadDuLieu();
        }

        private void ClearText()
        {
            txtMaKH.Clear(); txtTenKH.Clear(); txtSDT.Clear(); txtDiaChi.Clear(); txtEmail.Clear();
            dateTimePicker1.Value = DateTime.Now;
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            dtKhachHang.DefaultView.RowFilter = string.Format("TenKH LIKE '%{0}%'", txtTimKiem.Text);
        }
    }
}