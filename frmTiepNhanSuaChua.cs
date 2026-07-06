using DOAN_CNNET.Model;
using DOAN_CNNET.Model.Bang;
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
    public partial class frmTiepNhanSuaChua : Form
    {
        DBConnect db= new DBConnect();
        PHIEUSUA daPhieu= new PHIEUSUA();
        public frmTiepNhanSuaChua()
        {
            InitializeComponent();
            this.Load += FrmTiepNhanSuaChua_Load;
            this.btn_TaoPhieuMoi.Click += Btn_TaoPhieuMoi_Click;
            this.txt_SDT.KeyPress += Txt_SDT_KeyPress;
            this.txt_SDT.TextChanged += Txt_SDT_TextChanged;
        }

        private void Txt_SDT_TextChanged(object sender, EventArgs e)
        {
            //if (txt_SDT.Text.Length > 10)
            //{
            //    txt_SDT.Text = txt_SDT.Text.Substring(0, 10);
            //    txt_SDT.SelectionStart = txt_SDT.Text.Length; 
            //}
        }

        private void Txt_SDT_KeyPress(object sender, KeyPressEventArgs e)
        {
            //if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            //{
            //    e.Handled = true; 
            //}
        }

        private void Btn_TaoPhieuMoi_Click(object sender, EventArgs e)
        {
            //try
            //{
            //    PHIEUSUA phieu = new PHIEUSUA()
            //    {
            //        NgayLap = DateTime.Now,
            //        TenKH = txt_KhachHang.Text.Trim(),
            //        SDT = txt_SDT.Text.Trim(),
            //        BienSo = txt_bienSoXe.Text.Trim(),
            //        MaNV = Convert.ToInt32(cbo_nhanvien.SelectedValue),
            //        MoTa = txt_tinhTran.Text.Trim()
            //    };

            //    if (db.ThemPhieuMoi(phieu))
            //    {
            //        MessageBox.Show("Tạo phiếu sửa chữa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    }
            //    else
            //    {
            //        MessageBox.Show("Tạo phiếu sửa chữa thất bại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    }


            //    txt_KhachHang.Clear();
            //    txt_SDT.Clear();
            //    txt_bienSoXe.Clear();
            //    txt_tinhTran.Clear();
            //    cbo_nhanvien.SelectedIndex = -1;
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show("Lỗi khi tạo phiếu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //}
        }

        private void FrmTiepNhanSuaChua_Load(object sender, EventArgs e)
        {
            //cbo_nhanvien.DataSource = db.LoadNhanVien();
            //cbo_nhanvien.DisplayMember = "HoTen";
            //cbo_nhanvien.ValueMember = "MaNV";
        }

    }
}
