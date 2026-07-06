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
    public partial class QLYXE : Form
    {
        DBConnect db = new DBConnect();
        XE xe = new XE();
        public QLYXE()
        {
            InitializeComponent();
            this.Load += QLYXE_Load;
            this.btnClear.Click += BtnClear_Click;
            this.btnXoa.Click += BtnXoa_Click;
            this.btnLuu.Click += BtnLuu_Click;
            this.btnSua.Click += BtnSua_Click;
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaXe.Text))
            {
                MessageBox.Show("Vui lòng chọn xe cần sửa!");
                return;
            }

            try
            {
                if (string.IsNullOrWhiteSpace(txtTenXe.Text) ||
                    cboMaNCC.SelectedIndex == -1 ||
                    cboLoaiXe.SelectedIndex == -1)
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin xe!");
                    return;
                }

                if (!int.TryParse(txtSoLuong.Text.Trim(), out int soLuong) ||
                    !decimal.TryParse(txtGiaBan.Text.Replace(",", ""), out decimal giaBan))
                {
                    MessageBox.Show("Số lượng và giá bán phải là số hợp lệ!");
                    return;
                }

                XE xe = new XE();
                xe.MaXe = int.Parse(txtMaXe.Text);
                xe.TenXe = txtTenXe.Text.Trim();
                xe.LoaiXe = cboLoaiXe.Text.Trim();
                xe.SoLuong = soLuong;
                xe.GiaBan = giaBan;
                xe.MaNCC = int.Parse(cboMaNCC.SelectedValue.ToString());
                xe.MauSac = txtMauXe.Text.Trim();

                if (db.SuaXe(xe))
                {
                    MessageBox.Show("Cập nhật xe thành công!");
                    LoadDuLieu();
                    BtnClear_Click(sender, e);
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

        private void BtnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtTenXe.Text) ||
                    cboMaNCC.SelectedIndex == -1 ||
                    cboLoaiXe.SelectedIndex == -1)
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin xe!");
                    return;
                }

                if (!int.TryParse(txtSoLuong.Text.Trim(), out int soLuong) ||
                    !decimal.TryParse(txtGiaBan.Text.Replace(",", ""), out decimal giaBan))
                {
                    MessageBox.Show("Số lượng và giá bán phải là số hợp lệ!");
                    return;
                }

                string tenXe = txtTenXe.Text.Trim();
                string loaiXe = cboLoaiXe.Text.Trim();
                string mauSac = txtMauXe.Text.Trim();
                int maNCC = int.Parse(cboMaNCC.SelectedValue.ToString());

                DataTable dt = db.LoadXe();
                DataRow[] rows = dt.Select(
                    "TenXe = '" + tenXe.Replace("'", "''") + "'" +
                    " AND LoaiXe = '" + loaiXe.Replace("'", "''") + "'" +
                    " AND MauSac = '" + mauSac.Replace("'", "''") + "'" +
                    " AND GiaBan = " + giaBan +
                    " AND MaNCC = " + maNCC
                );

                if (rows.Length > 0)
                {
                    int maXeTonTai = Convert.ToInt32(rows[0]["MaXe"]);
                    int soLuongCu = Convert.ToInt32(rows[0]["SoLuong"]);

                    XE xeUpdate = new XE();
                    xeUpdate.MaXe = maXeTonTai;
                    xeUpdate.TenXe = tenXe;
                    xeUpdate.LoaiXe = loaiXe;
                    xeUpdate.MauSac = mauSac;
                    xeUpdate.GiaBan = giaBan;
                    xeUpdate.MaNCC = maNCC;
                    xeUpdate.SoLuong = soLuongCu + soLuong;


                    if (db.SuaXe(xeUpdate))
                    {
                        MessageBox.Show("Xe đã tồn tại → Đã cộng dồn số lượng!");
                        LoadDuLieu();
                        BtnClear_Click(sender, e);
                    }
                    else
                    {
                        MessageBox.Show("Cập nhật thất bại!");
                    }

                    return;
                }

                XE xe = new XE();
                xe.MaXe = int.Parse(txtMaXe.Text);
                xe.TenXe = tenXe;
                xe.LoaiXe = loaiXe;
                xe.MauSac = mauSac;
                xe.GiaBan = giaBan;
                xe.MaNCC = maNCC;
                xe.SoLuong = soLuong;

                if (db.ThemXe(xe))
                {
                    MessageBox.Show("Thêm xe mới thành công!");
                    LoadDuLieu();
                    BtnClear_Click(sender, e);
                    btnThem.Enabled = true;
                    btnLuu.Enabled = false;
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

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaXe.Text))
            {
                MessageBox.Show("Vui lòng chọn xe cần xóa!");
                return;
            }

            int maXe = int.Parse(txtMaXe.Text);

            // Kiểm tra xe đã có chi tiết hóa đơn chưa
            int soHoaDon = db.CountChiTietByMaXe(maXe);
            if (soHoaDon > 0)
            {
                MessageBox.Show("Xe này đã có hóa đơn liên quan. Không thể xóa");
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa xe này?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                XE xe = new XE();
                xe.MaXe = maXe;

                if (db.XoaXe(xe))
                {
                    MessageBox.Show("Xóa xe thành công!");
                    LoadDuLieu();
                    BtnClear_Click(sender, e);
                }
                else
                {
                    MessageBox.Show("Xóa thất bại!");
                }
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            txtMaXe.Clear();
            txtTenXe.Clear();
            txtMauXe.Clear();
            txtSoLuong.Value = txtSoLuong.Minimum;
            txtGiaBan.Clear();

            cboLoaiXe.SelectedIndex = -1;
            cboMaNCC.SelectedIndex = -1;

            txtTenXe.Focus();
        }

        private void QLYXE_Load(object sender, EventArgs e)
        {
            LoadDuLieu();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            BtnClear_Click(sender, e);

            int nextMaXe = db.GetNextMaXe();
            txtMaXe.Text = nextMaXe.ToString();
            txtMaXe.Enabled = false;

            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            btnLuu.Enabled = true;
            btnThem.Enabled = false;
        }

        private void LoadDuLieu()
        {
            dvgdsxe.DataSource = db.LoadXe();

            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            btnLuu.Enabled = false;

            DataTable dt = db.LoadXe();
            DataTable dtNCC = db.LoadNhaCungCap();

            //Load MaNCC lên Combobox
            var distinctNCC = dtNCC.AsEnumerable()
                                .GroupBy(r => r.Field<string>("TenNCC"))
                                .Select(g => g.First())
                                .CopyToDataTable();

            cboMaNCC.DataSource = distinctNCC;
            cboMaNCC.DisplayMember = "TenNCC";
            cboMaNCC.ValueMember = "MaNCC";

            //Load LoaiXe lên Combobox
            var distinctLoaiXe = dt.AsEnumerable()
                               .GroupBy(r => r.Field<string>("LoaiXe"))
                               .Select(g => g.First())
                               .CopyToDataTable();

            cboLoaiXe.DataSource = distinctLoaiXe;
            cboLoaiXe.DisplayMember = "LoaiXe";
            cboLoaiXe.ValueMember = "LoaiXe";
        }

        private void dvgdsxe_SelectionChanged(object sender, EventArgs e)
        {
            if (dvgdsxe.CurrentRow == null) return;

            txtMaXe.Text = dvgdsxe.CurrentRow.Cells["MaXe"].Value.ToString();
            txtTenXe.Text = dvgdsxe.CurrentRow.Cells["TenXe"].Value.ToString();
            cboLoaiXe.Text = dvgdsxe.CurrentRow.Cells["LoaiXe"].Value.ToString();
            txtMauXe.Text = dvgdsxe.CurrentRow.Cells["MauXe"].Value.ToString();
            txtSoLuong.Text = dvgdsxe.CurrentRow.Cells["SoLuong"].Value.ToString();

            if (decimal.TryParse(dvgdsxe.CurrentRow.Cells["GiaBan"].Value.ToString(), out decimal giaBan))
            {
                txtGiaBan.Text = string.Format("{0:N0}", giaBan);
            }
            else
            {
                txtGiaBan.Text = "0";
            }

            cboMaNCC.SelectedValue = dvgdsxe.CurrentRow.Cells["MaNCC"].Value;

            btnSua.Enabled = true;
            btnXoa.Enabled = true;
        }

        private void txtGiaBan_TextChanged(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtGiaBan.Text.Replace(",", ""), out decimal value))
            {
                int selectionStart = txtGiaBan.SelectionStart;
                int length = txtGiaBan.SelectionLength;

                txtGiaBan.Text = string.Format("{0:N0}", value);
                txtGiaBan.SelectionStart = selectionStart + (txtGiaBan.Text.Length - selectionStart - length);
            }
        }

    }
}
