using DOAN_CNNET.Model;
using System;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Windows.Forms;

namespace DOAN_CNNET
{
    public partial class frmLichSuMuaBan : Form
    {
        private LichSuMuaBanXe bus;
        DBConnect db = new DBConnect();

        public frmLichSuMuaBan()
        {
            InitializeComponent();
            this.Load += FrmLichSuMuaBan_Load;
            this.btnLoc.Click += BtnLoc_Click;
            this.btnLamMoi.Click += BtnLamMoi_Click;
        }

        private void FrmLichSuMuaBan_Load(object sender, EventArgs e)
        {
            bus = new LichSuMuaBanXe();

            cmbKhachHang.DataSource = db.LoadKhachHang();
            cmbKhachHang.DisplayMember = "TenKH";
            cmbKhachHang.ValueMember = "MaKH";

            dgvHoaDon.DataSource = null;
            dgvChiTiet.DataSource = null;
        }

        private void BtnLoc_Click(object sender, EventArgs e)
        {
            string maKH = cmbKhachHang.SelectedValue?.ToString();
            DateTime? ngay = dtpNgay.Checked ? dtpNgay.Value.Date : (DateTime?)null;

            DataView dvHoaDon = bus.LocHoaDon(maKH, ngay);
            dgvHoaDon.DataSource = dvHoaDon;

            dgvChiTiet.DataSource = bus.LayChiTietHoaDon(dvHoaDon);
        }

        private void BtnLamMoi_Click(object sender, EventArgs e)
        {
            dgvHoaDon.DataSource = null;
            dgvChiTiet.DataSource = null;
            cmbKhachHang.SelectedIndex = -1;
            dtpNgay.Value = DateTime.Now;
            dtpNgay.Checked = false;
        }
    }
}
