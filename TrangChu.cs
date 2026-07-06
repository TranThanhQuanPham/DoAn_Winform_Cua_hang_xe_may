using DOAN_CNNET.Model;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace DOAN_CNNET
{
    public partial class TrangChu : Form
    {
        DBConnect db = new DBConnect();
        private NHANVIEN nv;
        private DataTable currentTable;

        public TrangChu(NHANVIEN nvLogin)
        {
            InitializeComponent();
            nv = nvLogin;
            AddEvents();
        }

        private void AddEvents()
        {
            btn_dsXe.Click += Btn_dsXe_Click;
            btn_PhunTung1.Click += Btn_PhunTung1_Click;
            btnDangXuat.Click += BtnDangXuat_Click;
            Load += TrangChu_Load;
            btn_dsNCC.Click += Btn_dsNCC_Click;
            FormClosing += TrangChu_FormClosing;
            btndsNV.Click += BtndsNV_Click;
            btndsKH.Click += BtndsKH_Click;
            btn_TimKiem.Click += Btn_TimKiem_Click;
            btnThongTin.Click += BtnThongTin_Click;
        }

        private void BtnThongTin_Click(object sender, EventArgs e)
        {
            frmTaiKhoan frm = new frmTaiKhoan(nv);
            frm.Show();
        }

        private void Btn_TimKiem_Click(object sender, EventArgs e)
        {
            if (currentTable == null || currentTable.Rows.Count == 0)
                return;

            string keyword = txt_TimKiem.Text.Trim();
            if (keyword == "")
            {
                dataGridView1.DataSource = currentTable;
                return;
            }

            string filter = "";
            foreach (DataColumn col in currentTable.Columns)
            {
                if (col.DataType == typeof(string))
                    filter += $"[{col.ColumnName}] LIKE '%{keyword}%' OR ";
            }

            if (filter.EndsWith(" OR "))
                filter = filter.Substring(0, filter.Length - 4);

            DataView dv = new DataView(currentTable);
            dv.RowFilter = filter;
            dataGridView1.DataSource = dv;
        }

        private void BtndsKH_Click(object sender, EventArgs e)
        {
            ShowDataGridView();
            currentTable = db.LoadKhachHang();
            dataGridView1.DataSource = currentTable;
        }

        private void BtndsNV_Click(object sender, EventArgs e)
        {
            ShowDataGridView();
            currentTable = db.LoadNhanVien();
            dataGridView1.DataSource = currentTable;
        }

        private void Btn_dskhachhang_Click(object sender, EventArgs e)
        {
            LoadFormToContainer(new KhachHang_Form());
        }

        private void TrangChu_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                DialogResult result = MessageBox.Show("Bạn có chắc muốn thoát?", "Thoát Ứng Dụng", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    Application.Exit();
                }
                else
                {
                    e.Cancel = true;
                }
            }
        }

        private void Btn_dsNCC_Click(object sender, EventArgs e)
        {
            ShowDataGridView();
            currentTable = db.LoadNhaCungCap();
            dataGridView1.DataSource = currentTable;
        }
        
        private void TrangChu_Load(object sender, EventArgs e)
        {
            lblHoTen.Text = nv.HoTen;
            lblChucVu.Text = nv.ChucVu;

            if (nv.PhanQuyen == "User")
            {
                btndsNV.Visible = false;
                btn_dsNCC.Visible = false;
            }
            else if (nv.PhanQuyen == "KeToan")
            {
                btndsNV.Visible = false;
            }

            StyleDataGridView(dataGridView1);
        }

        private void BtnDangXuat_Click(object sender, EventArgs e)
        {
            Hide();
            Login_Form login = new Login_Form();
            login.Show();
        }

        private void Btn_PhunTung1_Click(object sender, EventArgs e)
        {
            ShowDataGridView();
            currentTable = db.LoadLinhKien();
            dataGridView1.DataSource = currentTable;
        }

        private void Btn_dsXe_Click(object sender, EventArgs e)
        {
            ShowDataGridView();
            currentTable = db.LoadXe();
            dataGridView1.DataSource = currentTable;
        }

        private void LoadFormToContainer(Form frm)
        {
            tableLayoutPanel1.Controls.Clear();
            frm.TopLevel = false;
            frm.FormBorderStyle = FormBorderStyle.None;
            frm.Dock = DockStyle.Fill;
            tableLayoutPanel1.Controls.Add(frm);
            frm.Show();

            dataGridView1.Visible = false;
            txt_TimKiem.Visible = false;
            btn_TimKiem.Visible = false;
        }
        private void LoadFormToContainer1(Form frm)
        {
            tableLayoutPanel1.Controls.Clear();

            frm.TopLevel = false;
            frm.FormBorderStyle = FormBorderStyle.None;
            frm.Dock = DockStyle.Fill;

            tableLayoutPanel1.Controls.Add(frm);
            frm.Show();
            frm.BringToFront();

            HideGridAndSearch();
        }
        private void HideGridAndSearch()
        {
            dataGridView1.Visible = false;
            txt_TimKiem.Visible = false;
            btn_TimKiem.Visible = false;
            label1.Visible = false;
        }

        private void ShowDataGridView()
        {
            tableLayoutPanel1.Controls.Clear();

            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Visible = true;

            tableLayoutPanel1.Controls.Add(dataGridView1);
            tableLayoutPanel1.Controls.Add(txt_TimKiem);
            tableLayoutPanel1.Controls.Add(btn_TimKiem);
            tableLayoutPanel1.Controls.Add(label1);

            dataGridView1.BringToFront();  
            txt_TimKiem.Visible = true;
            btn_TimKiem.Visible = true;
            label1.Visible = true;
        }

        private void StyleDataGridView(DataGridView dgv)
        {
            dgv.AllowUserToAddRows = false;

            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;

            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 120, 215);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(5);

            dgv.RowsDefaultCellStyle.BackColor = Color.White;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 248, 255);

            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(155, 208, 255);
            dgv.DefaultCellStyle.SelectionForeColor = Color.Black;

            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgv.RowTemplate.Height = 30;
            dgv.AllowUserToResizeRows = false;
        }

        private void panelContainer_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
