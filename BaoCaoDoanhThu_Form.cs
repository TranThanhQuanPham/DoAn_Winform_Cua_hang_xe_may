using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using DOAN_CNNET.QUANLYXETableAdapters;
using Excel = Microsoft.Office.Interop.Excel;

namespace DOAN_CNNET
{
    public partial class BaoCaoDoanhThu_Form : Form
    {
        private TableLayoutPanel tlpMain;
        private DataGridView dgvBaoCao;
        private DateTimePicker dtpTuNgay, dtpDenNgay;
        private ComboBox cboLoai;
        private Button btnXem, btnIn;
        private Label lblTongThu, lblTongChi, lblLoiNhuan;
        private Chart chartThuChi;

        TAICHINHTableAdapter tcAdapter = new TAICHINHTableAdapter();
        DataTable dtHienThi = new DataTable();

        public BaoCaoDoanhThu_Form()
        {
            InitializeComponent();
            KhoiTaoGiaoDien();
            this.Text = "Báo Cáo Tài Chính";
            this.WindowState = FormWindowState.Maximized;
        }

        private void BaoCaoDoanhThu_Form_Load(object sender, EventArgs e)
        {
            CauHinhLuoi();
            TaiDuLieu();
        }

        private void TaiDuLieu()
        {
            try
            {
                dtHienThi = tcAdapter.LayDuLieuTheoNgay(dtpTuNgay.Value, dtpDenNgay.Value);
                HienThiVaTinhToan();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lấy dữ liệu: " + ex.Message);
            }
        }

        private void HienThiVaTinhToan()
        {
            if (dtHienThi.Rows.Count == 0)
            {
                dgvBaoCao.DataSource = null;
                ResetLabel();
                VeBieuDo(0, 0);
                return;
            }

            DataView dv = new DataView(dtHienThi);
            string selected = cboLoai.SelectedItem.ToString();

            if (selected.Contains("Thu")) dv.RowFilter = "LoaiPhieu = 'Thu'";
            else if (selected.Contains("Chi")) dv.RowFilter = "LoaiPhieu = 'Chi'";
            else dv.RowFilter = "";

            dgvBaoCao.DataSource = dv;

            decimal tongThu = 0;
            decimal tongChi = 0;

            foreach (DataRow row in dtHienThi.Rows)
            {
                if (row["SoTien"] == DBNull.Value) continue;

                decimal tien = Convert.ToDecimal(row["SoTien"]);
                string loai = row["LoaiPhieu"].ToString();

                if (loai == "Thu") tongThu += tien;
                else if (loai == "Chi") tongChi += tien;
            }

            decimal loiNhuan = tongThu - tongChi;

            lblTongThu.Text = string.Format("Tổng thu: {0:N0} VNĐ", tongThu);
            lblTongChi.Text = string.Format("Tổng chi: {0:N0} VNĐ", tongChi);
            lblLoiNhuan.Text = string.Format("Lợi nhuận: {0:N0} VNĐ", loiNhuan);

            if (loiNhuan >= 0) lblLoiNhuan.ForeColor = Color.Green;
            else lblLoiNhuan.ForeColor = Color.Red;

            VeBieuDo(tongThu, tongChi);
        }

        private void VeBieuDo(decimal thu, decimal chi)
        {
            chartThuChi.Series["ThuChi"].Points.Clear();

            // Tiêu đề
            chartThuChi.Titles.Clear();
            chartThuChi.Titles.Add("BIỂU ĐỒ THU CHI");
            chartThuChi.Titles[0].Font = new Font("Arial", 14, FontStyle.Bold);
            chartThuChi.Titles[0].ForeColor = Color.DarkGreen;

            // Biểu đồ
            chartThuChi.Series["ThuChi"].Points.AddXY("Thu", thu);
            chartThuChi.Series["ThuChi"].Points.AddXY("Chi", chi);

            // Màu
            chartThuChi.Series["ThuChi"].Points[0].Color = Color.FromArgb(52, 152, 219);  
            chartThuChi.Series["ThuChi"].Points[1].Color = Color.FromArgb(231, 76, 60);

        }


        private void ResetLabel()
        {
            lblTongThu.Text = "Tổng thu: 0";
            lblTongChi.Text = "Tổng chi: 0";
            lblLoiNhuan.Text = "Lợi nhuận: 0";
        }

        private void CauHinhLuoi()
        {
            dgvBaoCao.AutoGenerateColumns = false;
            dgvBaoCao.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBaoCao.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            AddColumn("Ngày lập", "NgayLap", 120, DataGridViewContentAlignment.MiddleCenter);
            AddColumn("Loại phiếu", "LoaiPhieu", 100, DataGridViewContentAlignment.MiddleCenter);
            AddColumn("Nội dung", "NoiDung", 350, DataGridViewContentAlignment.MiddleLeft);

            DataGridViewTextBoxColumn colTien = new DataGridViewTextBoxColumn();
            colTien.HeaderText = "Số tiền (VNĐ)";
            colTien.DataPropertyName = "SoTien";
            colTien.DefaultCellStyle.Format = "N0";
            colTien.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvBaoCao.Columns.Add(colTien);
        }

        private void AddColumn(string header, string prop, int width, DataGridViewContentAlignment align)
        {
            DataGridViewTextBoxColumn col = new DataGridViewTextBoxColumn();
            col.HeaderText = header;
            col.DataPropertyName = prop;
            col.Width = width;
            col.DefaultCellStyle.Alignment = align;
            dgvBaoCao.Columns.Add(col);
        }

        private void XuatRaExcel(DataGridView dgv, string tenTap, string tenSheet)
        {
            try
            {
                if (dgv.Rows.Count == 0)
                {
                    MessageBox.Show("Không có dữ liệu để xuất!", "Thông báo");
                    return;
                }

                Excel.Application app = new Excel.Application();
                Excel.Workbook workbook = app.Workbooks.Add(Type.Missing);
                Excel.Worksheet worksheet = (Excel.Worksheet)workbook.ActiveSheet;
                app.Visible = true;
                worksheet.Name = tenSheet;

                for (int i = 1; i < dgv.Columns.Count + 1; i++)
                {
                    worksheet.Cells[1, i] = dgv.Columns[i - 1].HeaderText;
                    Excel.Range cell = worksheet.Cells[1, i];
                    cell.Font.Bold = true;
                    cell.Interior.Color = ColorTranslator.ToOle(Color.LightGray);
                    cell.Borders.LineStyle = Excel.XlLineStyle.xlContinuous;
                }

                for (int i = 0; i < dgv.Rows.Count; i++)
                {
                    for (int j = 0; j < dgv.Columns.Count; j++)
                    {
                        if (dgv.Rows[i].Cells[j].Value != null)
                        {
                            Excel.Range cell = (Excel.Range)worksheet.Cells[i + 2, j + 1];

                            if (dgv.Columns[j].DataPropertyName == "NgayLap")
                            {
                                cell.Value2 = Convert.ToDateTime(dgv.Rows[i].Cells[j].Value);
                                cell.NumberFormat = "dd/MM/yyyy";
                                cell.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
                            }
                            else if (dgv.Columns[j].DataPropertyName == "NoiDung")
                            {
                                cell.Value2 = dgv.Rows[i].Cells[j].Value.ToString();
                                cell.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
                            }
                            else
                            {
                                cell.Value2 = dgv.Rows[i].Cells[j].Value.ToString();
                            }
                        }
                    }
                }

                int rowFooter = dgv.Rows.Count + 3;
                worksheet.Cells[rowFooter, 1] = "TỔNG KẾ:";
                worksheet.Cells[rowFooter + 1, 1] = lblTongThu.Text;
                worksheet.Cells[rowFooter + 2, 1] = lblTongChi.Text;
                worksheet.Cells[rowFooter + 3, 1] = lblLoiNhuan.Text;

                worksheet.Columns.AutoFit();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xuất Excel: " + ex.Message);
            }
        }

        private void btnIn_Click(object sender, EventArgs e)
        {
            if (dgvBaoCao.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để in!");
                return;
            }

            try
            {
                QUANLYXE ds = new QUANLYXE();
                DataView dv = (DataView)dgvBaoCao.DataSource;

                foreach (DataRowView rowView in dv)
                {
                    var rowMoi = ds.TAICHINH.NewTAICHINHRow();

                    rowMoi.NgayLap = Convert.ToDateTime(rowView["NgayLap"]);
                    rowMoi.LoaiPhieu = rowView["LoaiPhieu"].ToString();
                    rowMoi.NoiDung = rowView["NoiDung"].ToString();

                    if (rowView["SoTien"] != DBNull.Value)
                        rowMoi.SoTien = Convert.ToDecimal(rowView["SoTien"]);
                    else
                        rowMoi.SoTien = 0;

                    ds.TAICHINH.AddTAICHINHRow(rowMoi);
                }

                rptTaiChinh rpt = new rptTaiChinh();
                rpt.SetDataSource(ds);

                frmReportViewer f = new frmReportViewer();
                f.crystalReportViewer1.ReportSource = rpt;
                f.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tạo báo cáo: " + ex.Message);
            }
        }

        private void KhoiTaoGiaoDien()
        {
            tlpMain = new TableLayoutPanel();
            tlpMain.Dock = DockStyle.Fill;
            tlpMain.RowCount = 5;
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 60F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 40F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            this.Controls.Add(tlpMain);

            FlowLayoutPanel flowFilter = new FlowLayoutPanel();
            flowFilter.Dock = DockStyle.Fill;
            flowFilter.AutoSize = true;
            flowFilter.Padding = new Padding(10, 15, 0, 0);

            dtpTuNgay = new DateTimePicker { Format = DateTimePickerFormat.Short, Width = 110, Font = new Font("Arial", 10) };
            dtpDenNgay = new DateTimePicker { Format = DateTimePickerFormat.Short, Width = 110, Font = new Font("Arial", 10) };
            cboLoai = new ComboBox { Width = 140, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Arial", 10) };
            cboLoai.Items.AddRange(new string[] { "Tất cả", "Thu", "Chi" });
            cboLoai.SelectedIndex = 0;
            cboLoai.SelectedIndexChanged += (s, ev) => HienThiVaTinhToan();

            btnXem = new Button { Text = "Xem Dữ Liệu", Width = 110, BackColor = Color.LightBlue, Height = 28 };
            btnXem.Click += (s, ev) => TaiDuLieu();

            flowFilter.Controls.Add(new Label { Text = "Từ ngày:", AutoSize = true, Padding = new Padding(0, 5, 0, 0) });
            flowFilter.Controls.Add(dtpTuNgay);
            flowFilter.Controls.Add(new Label { Text = "   Đến ngày:", AutoSize = true, Padding = new Padding(0, 5, 0, 0) });
            flowFilter.Controls.Add(dtpDenNgay);
            flowFilter.Controls.Add(new Label { Text = "   Loại:", AutoSize = true, Padding = new Padding(0, 5, 0, 0) });
            flowFilter.Controls.Add(cboLoai);
            flowFilter.Controls.Add(btnXem);
            tlpMain.Controls.Add(flowFilter, 0, 0);

            dgvBaoCao = new DataGridView();
            dgvBaoCao.Dock = DockStyle.Fill;
            dgvBaoCao.BackgroundColor = Color.WhiteSmoke;
            dgvBaoCao.AllowUserToAddRows = false;
            dgvBaoCao.ReadOnly = true;
            dgvBaoCao.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tlpMain.Controls.Add(dgvBaoCao, 0, 1);

            chartThuChi = new Chart();
            chartThuChi.Dock = DockStyle.Fill;
            chartThuChi.ChartAreas.Add(new ChartArea("area"));
            chartThuChi.Series.Add("ThuChi");
            chartThuChi.Series["ThuChi"].ChartType = SeriesChartType.Pie;
            chartThuChi.Series["ThuChi"].IsValueShownAsLabel = true;
            tlpMain.Controls.Add(chartThuChi, 0, 2);

            FlowLayoutPanel flowSummary = new FlowLayoutPanel();
            flowSummary.Dock = DockStyle.Fill;
            flowSummary.Padding = new Padding(20, 10, 0, 0);

            lblTongThu = new Label { AutoSize = true, Font = new Font("Arial", 11, FontStyle.Bold), ForeColor = Color.Blue, Text = "Tổng thu: 0" };
            lblTongChi = new Label { AutoSize = true, Font = new Font("Arial", 11, FontStyle.Bold), ForeColor = Color.Red, Text = "Tổng chi: 0" };
            lblLoiNhuan = new Label { AutoSize = true, Font = new Font("Arial", 13, FontStyle.Bold), ForeColor = Color.Green, Text = "Lợi nhuận: 0" };

            flowSummary.Controls.Add(lblTongThu);
            flowSummary.Controls.Add(new Label { Text = "    |    ", AutoSize = true });
            flowSummary.Controls.Add(lblTongChi);
            flowSummary.Controls.Add(new Label { Text = "    |    ", AutoSize = true });
            flowSummary.Controls.Add(lblLoiNhuan);
            tlpMain.Controls.Add(flowSummary, 0, 3);

            FlowLayoutPanel flowAction = new FlowLayoutPanel();
            flowAction.Dock = DockStyle.Fill;
            flowAction.FlowDirection = FlowDirection.RightToLeft;
            flowAction.Padding = new Padding(0, 10, 20, 0);

            btnIn = new Button { Text = "IN REPORT", Width = 130, Height = 35, BackColor = Color.Gold, Font = new Font("Arial", 10, FontStyle.Bold) };
            btnIn.Click += btnIn_Click;

            Button btnExcel = new Button { Text = "XUẤT EXCEL", Width = 130, Height = 35, BackColor = Color.ForestGreen, ForeColor = Color.White, Font = new Font("Arial", 10, FontStyle.Bold) };
            btnExcel.Click += (s, ev) => XuatRaExcel(dgvBaoCao, "BaoCaoTaiChinh", "Tài Chính");

            flowAction.Controls.Add(btnIn);
            flowAction.Controls.Add(btnExcel);
            tlpMain.Controls.Add(flowAction, 0, 4);
        }
    }
}
