using DOAN_CNNET.Model;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace DOAN_CNNET
{
    public partial class frmTaiKhoan : Form
    {
        private NHANVIEN nv;
        DBConnect db = new DBConnect();

        public frmTaiKhoan(NHANVIEN nvLogin)
        {
            InitializeComponent();
            nv = nvLogin;
            LoadThongTinNV();
            PaintUI();
        }

        private void PaintUI()
        {
            this.BackColor = Color.White;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;

            btnCapNhat.Text = "Cập nhật tài khoản";
            btnCapNhat.Size = new Size(160, 35);
            btnCapNhat.BackColor = Color.FromArgb(52, 152, 219);
            btnCapNhat.ForeColor = Color.White;
            btnCapNhat.FlatStyle = FlatStyle.Flat;
            btnCapNhat.FlatAppearance.BorderSize = 0;
            btnCapNhat.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        }

        private void LoadThongTinNV()
        {
            txtMaNV.Text = nv.MaNV.ToString();
            txtHoTen.Text = nv.HoTen;
            txtChucVu.Text = nv.ChucVu;
            txtTaiKhoan.Text = nv.TaiKhoan;
            txtPhanQuyen.Text = nv.PhanQuyen;

            txtMatKhau.UseSystemPasswordChar = true;
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            string hoTen = txtHoTen.Text.Trim();
            string taiKhoan = txtTaiKhoan.Text.Trim();
            string mkMoi = txtMatKhau.Text.Trim();

            if (string.IsNullOrEmpty(hoTen) || string.IsNullOrEmpty(taiKhoan)|| string.IsNullOrEmpty(mkMoi))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            string mkHash = nv.MatKhau;

            if (!string.IsNullOrEmpty(mkMoi))
                mkHash = HashPassword(mkMoi);

            db.CapNhatThongTinNV(nv.MaNV, hoTen, taiKhoan, mkHash);

            nv.HoTen = hoTen;
            nv.TaiKhoan = taiKhoan;
            nv.MatKhau = mkHash;

            MessageBox.Show("Cập nhật thành công!");
        }

        private string HashPassword(string password)
        {
            using (var sha = System.Security.Cryptography.SHA256.Create())
            {
                byte[] bytes = System.Text.Encoding.UTF8.GetBytes(password);
                byte[] hash = sha.ComputeHash(bytes);
                return BitConverter.ToString(hash).Replace("-", "").ToLower();
            }
        }
    }
}
