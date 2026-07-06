using DOAN_CNNET.Model;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using Button = System.Windows.Forms.Button;

namespace DOAN_CNNET
{
    public partial class Login_Form : Form
    {
        DBConnect db = new DBConnect();
        public Login_Form()
        {
            InitializeComponent();
            txtPassWord.PasswordChar = '*';
            checkbox_showpassword.CheckedChanged += Checkbox_showpassword_CheckedChanged;
            btnlogin.Click += Btnlogin_Click;
            btnThoat.Click += BtnThoat_Click;
            this.FormClosing += Login_Form_FormClosing;
            tableLayoutPanel1.BackColor = Color.Transparent;
            
        }

        private void Login_Form_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                DialogResult result = MessageBox.Show("Bạn có chắc muốn thoát?", "Thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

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

        private void BtnThoat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc muốn thoát?", "Thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void Checkbox_showpassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassWord.PasswordChar = checkbox_showpassword.Checked ? '\0' : '*';
        }

        private void Btnlogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUserName.Text) || string.IsNullOrWhiteSpace(txtPassWord.Text))
            {
                MessageBox.Show("Không được để trống.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (txtUserName.Text.Contains(" ") || txtPassWord.Text.Contains(" "))
            {
                MessageBox.Show("Không được chứa khoảng trắng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string mk = HashPassword(txtPassWord.Text.Trim());
            DataTable dt = db.DangNhap(txtUserName.Text.Trim(), mk);

            if (dt != null && dt.Rows.Count > 0)
            {
                NHANVIEN nv = new NHANVIEN();
                nv.MaNV = Convert.ToInt32(dt.Rows[0]["MaNV"]);
                nv.HoTen = dt.Rows[0]["HoTen"].ToString();
                nv.ChucVu = dt.Rows[0]["ChucVu"].ToString();
                nv.TaiKhoan = dt.Rows[0]["TaiKhoan"].ToString();
                nv.PhanQuyen = dt.Rows[0]["PhanQuyen"].ToString(); 

                mainFrom frm = new mainFrom(nv);
                this.Hide();
                frm.Show();
            }
            else
                MessageBox.Show("Sai tài khoản hoặc mật khẩu.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        Color normalBorder = Color.Cyan;      
        Color hoverBorder = Color.LightCyan;        
        bool isHover = false;                

        private void btnThoat_Paint(object sender, PaintEventArgs e)
        {
            Button btn = (Button)sender;
            Color borderColor = isHover ? hoverBorder : normalBorder;
            int borderSize = 4;

            ControlPaint.DrawBorder(e.Graphics, btn.ClientRectangle,
                                    borderColor, borderSize, ButtonBorderStyle.Solid,
                                    borderColor, borderSize, ButtonBorderStyle.Solid,
                                    borderColor, borderSize, ButtonBorderStyle.Solid,
                                    borderColor, borderSize, ButtonBorderStyle.Solid);
        }

        private void btnThoat_MouseEnter(object sender, EventArgs e)
        {
            isHover = true;
            btnThoat.Invalidate();   
        }

        private void btnThoat_MouseLeave(object sender, EventArgs e)
        {
            isHover = false;
            btnThoat.Invalidate();   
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
