using DOAN_CNNET.Model;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace DOAN_CNNET
{
    public partial class mainFrom : Form
    {
        DBConnect db = new DBConnect();
        private NHANVIEN nv;
        private DataTable currentTable;

        public mainFrom(NHANVIEN nvLogin)
        {
            InitializeComponent();
            nv = nvLogin;
            AddEvents();
        }

        public mainFrom()
        {
            InitializeComponent();
            AddEvents();
        }

        private void AddEvents()
        {
            this.btn_xe.Click += Btn_xe_Click;
            this.FormClosing += MainFrom_FormClosing;
            this.btn_dskhachhang.Click += Btn_dskhachhang_Click;
            this.btn_hosonhanvien.Click += Btn_hosonhanvien_Click;
            this.btn_phutung.Click += Btn_phutung_Click;
            this.btn_lichsumuahang.Click += Btn_lichsumuahang_Click;
            this.btn_lapphieusuachua.Click += Btn_lapphieusuachua_Click;
            this.btn_DoanhThu.Click += Btn_DoanhThu_Click;
            this.btn_laphoadon.Click += Btn_laphoadon_Click;
            this.btnTrangChu.Click += BtnTrangChu_Click;
            this.Load += MainFrom_Load;
        }

        private void MainFrom_Load(object sender, EventArgs e)
        {
            LoadFormToPanel(new TrangChu(nv));
        }

        private void BtnTrangChu_Click(object sender, EventArgs e)
        {
            LoadFormToPanel(new TrangChu(nv));
        }

        private void Btn_laphoadon_Click(object sender, EventArgs e)
        {
            LoadFormToPanel(new HoaDonBanHang_Form());
        }

        private void Btn_DoanhThu_Click(object sender, EventArgs e)
        {
            LoadFormToPanel(new BaoCaoDoanhThu_Form());
        }

        private void Btn_lapphieusuachua_Click(object sender, EventArgs e)
        {
            LoadFormToPanel(new frmphieusuachua());
        }

        private void Btn_lichsumuahang_Click(object sender, EventArgs e)
        {
            LoadFormToPanel(new frmLichSuMuaBan());
        }

        private void Btn_phutung_Click(object sender, EventArgs e)
        {
            LoadFormToPanel(new frmLinhKien());
        }

        private void Btn_hosonhanvien_Click(object sender, EventArgs e)
        {
            LoadFormToPanel(new frmQuanly());
        }

        private void Btn_dskhachhang_Click(object sender, EventArgs e)
        {
            LoadFormToPanel(new KhachHang_Form());
        }

        private void MainFrom_FormClosing(object sender, FormClosingEventArgs e)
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

        private void Btn_xe_Click(object sender, EventArgs e)
        {
            LoadFormToPanel(new QLYXE());
        }

        private void BtnDangXuat_Click(object sender, EventArgs e)
        {
            this.Hide();
            Login_Form login = new Login_Form();
            login.Show();
        }

        private void LoadFormToPanel(Form frm)
        {
            tableLayoutPanel1.Controls.Clear();
            frm.TopLevel = false;
            frm.FormBorderStyle = FormBorderStyle.None;
            frm.Dock = DockStyle.Fill;
            tableLayoutPanel1.Controls.Add(frm);
            frm.Show();
        }

        private void ShowDataGridView()
        {
            tableLayoutPanel1.Controls.Clear();
        }

        private void toolStripMenuItem22_Click(object sender, EventArgs e)
        {

        }
    }
}
