using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using DOAN_CNNET.QUANLYXETableAdapters;
using CrystalDecisions.CrystalReports.Engine;

namespace DOAN_CNNET
{
    public partial class HoaDonBanHang_Form : Form
    {
        KHACHHANGTableAdapter khAdapter = new KHACHHANGTableAdapter();
        XETableAdapter xeAdapter = new XETableAdapter();
        LINH_KIENTableAdapter lkAdapter = new LINH_KIENTableAdapter();

        private ComboBox cboKhachHang, cboSanPham;
        private RadioButton radXe, radLinhKien;
        private DateTimePicker dpkNgay;
        private NumericUpDown numSoLuong;
        private Button btnThem, btnThanhToan, btnIn;
        private DataGridView dataGridView1;
        private TextBox txtTongTien, txtGiamGia, txtThanhTien;

        public HoaDonBanHang_Form()
        {
            InitializeComponent();
        }

        private void HoaDonBanHang_Form_Load(object sender, EventArgs e)
        {
            this.Controls.Clear();
            this.IsMdiContainer = false; 

            KhoiTaoGiaoDien();

            TaiDuLieu();
        }

        private void KhoiTaoGiaoDien()
        {
            this.Text = "HÓA ĐƠN BÁN HÀNG";
            this.Size = new Size(1300, 800);
            this.WindowState = FormWindowState.Maximized; 

            TableLayoutPanel tlpMain = new TableLayoutPanel();
            tlpMain.Dock = DockStyle.Fill;
            tlpMain.ColumnCount = 2;
            tlpMain.RowCount = 1;
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 400F));
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.Controls.Add(tlpMain);

            Panel pnlLeft = new Panel();
            pnlLeft.Dock = DockStyle.Fill;
            pnlLeft.Padding = new Padding(10);
            tlpMain.Controls.Add(pnlLeft, 0, 0);

            GroupBox grpInfo = new GroupBox();
            grpInfo.Text = " THÔNG TIN MUA HÀNG ";
            grpInfo.Dock = DockStyle.Top;
            grpInfo.Height = 400;
            grpInfo.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            pnlLeft.Controls.Add(grpInfo);

            FlowLayoutPanel flowInput = new FlowLayoutPanel();
            flowInput.Dock = DockStyle.Fill;
            flowInput.FlowDirection = FlowDirection.TopDown;
            flowInput.Padding = new Padding(10);
            grpInfo.Controls.Add(flowInput);

            void AddControl(string label, Control ctrl)
            {
                Label lbl = new Label { Text = label, AutoSize = true, Font = new Font("Segoe UI", 9) };
                ctrl.Width = 340; 
                ctrl.Font = new Font("Segoe UI", 10);

                ctrl.Margin = new Padding(0, 0, 0, 15);
                lbl.Margin = new Padding(0, 5, 0, 0);

                flowInput.Controls.Add(lbl);
                flowInput.Controls.Add(ctrl);
            }
            FlowLayoutPanel flowRad = new FlowLayoutPanel { AutoSize = true, Height = 30 };
            radXe = new RadioButton { Text = "Xe máy", AutoSize = true, Checked = true };
            radLinhKien = new RadioButton { Text = "Linh kiện", AutoSize = true };
            radXe.CheckedChanged += (s, e) => LoadSanPham(radXe.Checked ? "Xe" : "LinhKien");
            flowRad.Controls.Add(radXe);
            flowRad.Controls.Add(radLinhKien);
            AddControl("Loại hàng hóa:", flowRad);

            cboKhachHang = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            AddControl("Khách hàng:", cboKhachHang);

            dpkNgay = new DateTimePicker { Format = DateTimePickerFormat.Short };
            AddControl("Ngày lập:", dpkNgay);

            cboSanPham = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            AddControl("Sản phẩm:", cboSanPham);

            numSoLuong = new NumericUpDown { Minimum = 1, Maximum = 1000, Value = 1 };
            AddControl("Số lượng:", numSoLuong);

            btnThem = new Button
            {
                Text = "THÊM",
                Height = 50,
                Dock = DockStyle.Bottom,
                BackColor = Color.Orange,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnThem.Click += btnThem_Click;
            pnlLeft.Controls.Add(btnThem);

            Panel pnlRight = new Panel();
            pnlRight.Dock = DockStyle.Fill;
            pnlRight.Padding = new Padding(10);
            tlpMain.Controls.Add(pnlRight, 1, 0);

            Label lblHeader = new Label
            {
                Text = "CHI TIẾT HÓA ĐƠN",
                Dock = DockStyle.Top,
                Height = 40,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.DarkBlue
            };
            pnlRight.Controls.Add(lblHeader);

            Panel pnlFooter = new Panel { Dock = DockStyle.Bottom, Height = 160, BorderStyle = BorderStyle.FixedSingle };

            TableLayoutPanel tblTotal = new TableLayoutPanel { Dock = DockStyle.Top, Height = 100, ColumnCount = 2 };
            tblTotal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
            tblTotal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));

            void AddTotalRow(string text, ref TextBox txtBox, bool readOnly = true)
            {
                Label lbl = new Label { Text = text, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleRight, Font = new Font("Arial", 10, FontStyle.Bold) };
                txtBox = new TextBox { Dock = DockStyle.Fill, TextAlign = HorizontalAlignment.Right, Font = new Font("Arial", 11, FontStyle.Bold), ReadOnly = readOnly, Text = "0" };
                tblTotal.Controls.Add(lbl);
                tblTotal.Controls.Add(txtBox);
            }

            txtTongTien = new TextBox();
            txtGiamGia = new TextBox();
            txtThanhTien = new TextBox();

            AddTotalRow("Tổng tiền hàng:", ref txtTongTien);
            AddTotalRow("Giảm giá:", ref txtGiamGia, false); 
            txtGiamGia.TextChanged += (s, e) => CapNhatTongTien();
            AddTotalRow("THÀNH TIỀN:", ref txtThanhTien);
            txtThanhTien.ForeColor = Color.Red;

            pnlFooter.Controls.Add(tblTotal);

            FlowLayoutPanel flowAction = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 50, FlowDirection = FlowDirection.RightToLeft };

            btnThanhToan = new Button { Text = "THANH TOÁN", Width = 150, Height = 40, BackColor = Color.Green, ForeColor = Color.White, Font = new Font("Arial", 10, FontStyle.Bold) };
            btnThanhToan.Click += btnThanhToan_Click;

            btnIn = new Button { Text = "IN HÓA ĐƠN", Width = 150, Height = 40, BackColor = Color.SteelBlue, ForeColor = Color.White, Font = new Font("Arial", 10, FontStyle.Bold) };
            btnIn.Click += btnIn_Click;

            flowAction.Controls.Add(btnThanhToan);
            flowAction.Controls.Add(btnIn);
            pnlFooter.Controls.Add(flowAction);

            pnlRight.Controls.Add(pnlFooter); 

            dataGridView1 = new DataGridView();
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.BackgroundColor = Color.WhiteSmoke;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.ColumnHeadersHeight = 35;

            dataGridView1.Columns.Add("MaSP", "Mã SP");
            dataGridView1.Columns.Add("TenSP", "Tên sản phẩm");
            dataGridView1.Columns.Add("Loai", "Loại");
            dataGridView1.Columns.Add("SoLuong", "Số lượng");
            dataGridView1.Columns.Add("DonGia", "Đơn giá");
            dataGridView1.Columns.Add("ThanhTien", "Thành tiền");

            dataGridView1.Columns["DonGia"].DefaultCellStyle.Format = "N0";
            dataGridView1.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";
            dataGridView1.Columns["MaSP"].Visible = false; 

            pnlRight.Controls.Add(dataGridView1); 
            dataGridView1.BringToFront(); 
        }

        private void TaiDuLieu()
        {
            try
            {
                cboKhachHang.DataSource = khAdapter.GetData();
                cboKhachHang.DisplayMember = "TenKH";
                cboKhachHang.ValueMember = "MaKH";
                cboKhachHang.SelectedIndex = -1;

                radXe.Checked = true;
                LoadSanPham("Xe");
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message); }
        }

        private void LoadSanPham(string loai)
        {
            try
            {
                if (loai == "Xe")
                {
                    cboSanPham.DataSource = xeAdapter.GetData();
                    cboSanPham.DisplayMember = "TenXe";
                    cboSanPham.ValueMember = "MaXe";
                }
                else
                {
                    cboSanPham.DataSource = lkAdapter.GetData();
                    cboSanPham.DisplayMember = "TenLK";
                    cboSanPham.ValueMember = "MaLK";
                }
                cboSanPham.SelectedIndex = -1;
            }
            catch { }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (cboSanPham.SelectedIndex == -1) { MessageBox.Show("Vui lòng chọn sản phẩm!"); return; }
            if (numSoLuong.Value <= 0) { MessageBox.Show("Số lượng phải lớn hơn 0"); return; }

            string ma = cboSanPham.SelectedValue.ToString();
            string ten = cboSanPham.Text;
            string loai = radXe.Checked ? "Xe máy" : "Linh kiện";
            int sl = (int)numSoLuong.Value;
            decimal gia = radXe.Checked ? 35000000 : 500000; 

            bool exists = false;
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells["TenSP"].Value.ToString() == ten)
                {
                    int slCu = int.Parse(row.Cells["SoLuong"].Value.ToString());
                    row.Cells["SoLuong"].Value = slCu + sl;
                    row.Cells["ThanhTien"].Value = (slCu + sl) * gia;
                    exists = true; break;
                }
            }

            if (!exists) dataGridView1.Rows.Add(ma, ten, loai, sl, gia, sl * gia);
            CapNhatTongTien();

            cboSanPham.SelectedIndex = -1;
            numSoLuong.Value = numSoLuong.Minimum;
        }

        private void CapNhatTongTien()
        {
            decimal tong = 0;
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells["ThanhTien"].Value != null)
                {
                    decimal tt;
                    if (decimal.TryParse(row.Cells["ThanhTien"].Value.ToString(), out tt))
                        tong += tt;
                }
            }

            txtTongTien.Text = tong.ToString("N0");

            decimal giam = 0;
            decimal.TryParse(txtGiamGia.Text.Replace(",", "").Replace(".", ""), out giam);

            if (giam > tong) giam = tong;

            txtThanhTien.Text = (tong - giam).ToString("N0");
        }

        private void btnIn_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0) return;
            try
            {
                QUANLYXE ds = new QUANLYXE();
                foreach (DataGridViewRow r in dataGridView1.Rows)
                {
                    var row = ds.dtInHoaDon.NewdtInHoaDonRow();
                    row.TenSP = r.Cells["TenSP"].Value.ToString();
                    row.SoLuong = r.Cells["SoLuong"].Value.ToString();
                    row.DonGia = r.Cells["DonGia"].Value.ToString();
                    row.ThanhTien = r.Cells["ThanhTien"].Value.ToString();
                    row.DonViTinh = r.Cells["Loai"].Value.ToString().Contains("Xe") ? "Chiếc" : "Cái";
                    ds.dtInHoaDon.AdddtInHoaDonRow(row);
                }

                rptHoaDon rpt = new rptHoaDon();
                rpt.SetDataSource(ds);
                rpt.SetParameterValue("pTenKhachHang", cboKhachHang.Text);
                rpt.SetParameterValue("pNgayLap", dpkNgay.Value.ToString("dd/MM/yyyy"));
                rpt.SetParameterValue("pTongTien", txtTongTien.Text);

                frmReportViewer f = new frmReportViewer();
                f.crystalReportViewer1.ReportSource = rpt;
                f.ShowDialog();
            }
            catch (Exception ex) { MessageBox.Show("Lỗi in: " + ex.Message); }
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0) return;
            try
            {
                HOADONBANHANGTableAdapter hdAdapter = new HOADONBANHANGTableAdapter();
                CHITIETHOADONTableAdapter ctAdapter = new CHITIETHOADONTableAdapter();

                decimal tong = decimal.Parse(txtTongTien.Text);
                decimal thanhToan = decimal.Parse(txtThanhTien.Text);
                decimal giam = 0; decimal.TryParse(txtGiamGia.Text, out giam);
                int maNV = 1;

                object kq = hdAdapter.InsertVaLayID(dpkNgay.Value, (int)cboKhachHang.SelectedValue, maNV, tong, giam, thanhToan);
                int maHD = Convert.ToInt32(kq);

                foreach (DataGridViewRow r in dataGridView1.Rows)
                {
                    string loai = r.Cells["Loai"].Value.ToString();
                    int sl = int.Parse(r.Cells["SoLuong"].Value.ToString());
                    decimal gia = decimal.Parse(r.Cells["DonGia"].Value.ToString());
                    decimal tt = decimal.Parse(r.Cells["ThanhTien"].Value.ToString());
                    int maSP = int.Parse(r.Cells["MaSP"].Value.ToString());

                    if (loai.Contains("Xe"))
                    {
                        ctAdapter.Insert(maHD, maSP, null, sl, gia, tt);
                        xeAdapter.GiamTonKho(sl, maSP);
                    }
                    else
                    {
                        ctAdapter.Insert(maHD, null, maSP, sl, gia, tt);
                        lkAdapter.GiamTonKho(sl, maSP);
                    }
                }
                MessageBox.Show("Thanh toán thành công! Mã HĐ: " + maHD);
                dataGridView1.Rows.Clear(); CapNhatTongTien();
            }
            catch (Exception ex) { MessageBox.Show("Lỗi thanh toán: " + ex.Message); }
        }
    }
}