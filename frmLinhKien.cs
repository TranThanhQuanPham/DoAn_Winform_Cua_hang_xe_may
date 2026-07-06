using DOAN_CNNET.Model;
using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace DOAN_CNNET
{
    public partial class frmLinhKien : Form
    {
        DBConnect db = new DBConnect();

        DataTable dt;

        public frmLinhKien()
        {
            InitializeComponent();
            this.Load += FrmLinhKien_Load;
            this.btn_Them.Click += Btn_Them_Click;
            this.btn_Luu.Click += Btn_Luu_Click;
            this.btn_Sua.Click += Btn_Sua_Click;
            this.btn_Xoa.Click += Btn_Xoa_Click;
            this.btn_Tim.Click += Btn_Tim_Click;
        }

        private void Btn_Tim_Click(object sender, EventArgs e)
        {
            string keyword = txt_TimKiem.Text.Trim();

            if (string.IsNullOrEmpty(keyword))
            {
                dataGridView1.DataSource = dt;
                LockOldRows();

                if (dataGridView1.Columns["MaLK"] != null)
                    dataGridView1.Columns["MaLK"].ReadOnly = true;
                return;
            }

            int maLK = int.TryParse(keyword, out int tmpMaLK) ? tmpMaLK : -1;
            int maNCC = int.TryParse(keyword, out int tmpMaNCC) ? tmpMaNCC: - 1;
            string tenLK = keyword;
            string xuatXu = keyword;

            DataTable dtFiltered = db.TimLinhKien(maLK, tenLK, xuatXu, maNCC);

            if (dtFiltered.Rows.Count > 0)
            {
                dataGridView1.DataSource = dtFiltered;

                DinhDangLuoi();
            }
            else
            {
                dataGridView1.DataSource = null;
                MessageBox.Show("Không tìm thấy linh kiện nào phù hợp!");
            }

            LockOldRows();
            if (dataGridView1.Columns["MaLK"] != null)
                dataGridView1.Columns["MaLK"].ReadOnly = true;
        }

        private void Btn_Xoa_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn dòng muốn xóa!");
                return;
            }

            DataGridViewRow dgvRow = dataGridView1.CurrentRow;
            DataRow row = ((DataRowView)dgvRow.DataBoundItem).Row;

            if (row["MaLK"] == DBNull.Value || Convert.ToInt32(row["MaLK"]) == 0)
            {
                dt.Rows.Remove(row);
                LockOldRows();
                return;
            }

            string tenLK = row["TenLK"]?.ToString() ?? "";
            DialogResult result = MessageBox.Show(
                $"Bạn có chắc muốn xóa linh kiện '{tenLK}' không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result == DialogResult.Yes)
            {
                int maLK = Convert.ToInt32(row["MaLK"]);
                bool ok = db.XoaLK(maLK);
                if (ok)
                {
                    MessageBox.Show("Xóa thành công!");
                    dt = db.LoadLinhKien();
                    dataGridView1.DataSource = dt;
                    LockOldRows();

                    DinhDangLuoi();
                    dataGridView1.Columns["MaLK"].ReadOnly = true;
                }
                else
                {
                    MessageBox.Show("Xóa thất bại!");
                }
            }
        }

        private void Btn_Them_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count > 0)
            {
                DataRow lastRow = ((DataRowView)dataGridView1.Rows[dataGridView1.Rows.Count - 1].DataBoundItem).Row;
                bool isEmpty = lastRow.ItemArray.Skip(1) 
                                      .All(x => x == DBNull.Value || string.IsNullOrWhiteSpace(x.ToString()));
                if (isEmpty)
                {
                    MessageBox.Show("Vui lòng nhập dữ liệu cho dòng mới trước khi thêm dòng khác!");
                    dataGridView1.CurrentCell = dataGridView1.Rows[dataGridView1.Rows.Count - 1].Cells[1];
                    dataGridView1.BeginEdit(true);
                    return;
                }
            }

            DataRow newRow = dt.NewRow();

            int maxId = 0;
            if (dt.Rows.Count > 0)
            {
                var validIds = dt.AsEnumerable()
                                 .Where(r => r["MaLK"] != DBNull.Value)
                                 .Select(r => r.Field<int>("MaLK"));
                if (validIds.Any())
                    maxId = validIds.Max();
            }
            newRow["MaLK"] = maxId + 1;

            dt.Rows.Add(newRow);
            dataGridView1.DataSource = dt;

            LockOldRows();

            int lastRowIndex = dataGridView1.Rows.Count - 1;
            dataGridView1.CurrentCell = dataGridView1.Rows[lastRowIndex].Cells[1];
            dataGridView1.BeginEdit(true);
        }

        private void Btn_Luu_Click(object sender, EventArgs e)
        {
            foreach (DataRow row in dt.Rows)
            {
                if (row["TenLK"] == DBNull.Value || string.IsNullOrWhiteSpace(row["TenLK"].ToString()))
                {
                    MessageBox.Show("Tên linh kiện không được để trống!");
                    continue;
                }

                if (row["MaLK"] == DBNull.Value || Convert.ToInt32(row["MaLK"]) == 0)
                {
                    bool ok = db.ThemLK(new LINH_KIEN
                    {
                        TenLK = row["TenLK"].ToString(),
                        XuatXu = row["XuatXu"]?.ToString(),
                        SoLuong = row["SoLuong"] == DBNull.Value ? 0 : Convert.ToInt32(row["SoLuong"]),
                        GiaBan = row["GiaBan"] == DBNull.Value ? 0 : Convert.ToDecimal(row["GiaBan"]),
                        MaNCC = row["MaNCC"] == DBNull.Value ? 0 : Convert.ToInt32(row["MaNCC"])
                    });

                    if (!ok)
                        MessageBox.Show("Thêm thất bại với dòng: " + row["TenLK"]);
                }

                else
                {
                    bool ok = db.SuaLK(new LINH_KIEN
                    {
                        MaLK = Convert.ToInt32(row["MaLK"]),
                        TenLK = row["TenLK"].ToString(),
                        XuatXu = row["XuatXu"]?.ToString(),
                        SoLuong = row["SoLuong"] == DBNull.Value ? 0 : Convert.ToInt32(row["SoLuong"]),
                        GiaBan = row["GiaBan"] == DBNull.Value ? 0 : Convert.ToDecimal(row["GiaBan"]),
                        MaNCC = row["MaNCC"] == DBNull.Value ? 0 : Convert.ToInt32(row["MaNCC"])
                    });

                    if (!ok)
                        MessageBox.Show("Cập nhật thất bại với dòng: " + row["TenLK"]);
                }
            }

            dt = db.LoadLinhKien();
            dataGridView1.DataSource = dt;

            LockOldRows();

            DinhDangLuoi();

            dataGridView1.Columns["MaLK"].ReadOnly = true;

            MessageBox.Show("Lưu dữ liệu thành công!");
        }

        private void Btn_Sua_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn dòng muốn sửa!");
                return;
            }

            DataGridViewRow dgvRow = dataGridView1.CurrentRow;

            foreach (DataGridViewCell cell in dgvRow.Cells)
            {
                cell.ReadOnly = dataGridView1.Columns[cell.ColumnIndex].Name == "MaLK";
            }

            dgvRow.Selected = true;

            MessageBox.Show("Bạn có thể chỉnh sửa tất cả các ô trong dòng hiện tại (trừ MaLK). Sau khi sửa xong, nhấn nút Lưu để cập nhật xuống database.");
        }

        private void LockOldRows()
        {
            if (dataGridView1.Rows.Count == 0) return; 

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.ReadOnly = row.Index != dataGridView1.Rows.Count - 1;
            }
        }

        private void FrmLinhKien_Load(object sender, EventArgs e)
        {
            dt = db.LoadLinhKien();
            dataGridView1.DataSource = dt;

            foreach (DataColumn col in dt.Columns)
            {
                col.AllowDBNull = true;
            }

            LockOldRows();

            dataGridView1.Columns["MaLK"].ReadOnly = true;

            DinhDangLuoi();
        }

        private void DinhDangLuoi()
        {
            // Tắt dòng rỗng cuối cùng
            dataGridView1.AllowUserToAddRows = false;

            if (dataGridView1.Columns.Count > 0)
            {
                // Kiểm tra tên cột để tránh lỗi nếu cột không tồn tại
                if (dataGridView1.Columns.Contains("MaLK")) dataGridView1.Columns["MaLK"].HeaderText = "Mã Linh Kiện";
                if (dataGridView1.Columns.Contains("TenLK")) dataGridView1.Columns["TenLK"].HeaderText = "Tên Linh Kiện";
                if (dataGridView1.Columns.Contains("XuatXu")) dataGridView1.Columns["XuatXu"].HeaderText = "Xuất Xứ";
                if (dataGridView1.Columns.Contains("SoLuong")) dataGridView1.Columns["SoLuong"].HeaderText = "Số Lượng";
                if (dataGridView1.Columns.Contains("GiaBan")) dataGridView1.Columns["GiaBan"].HeaderText = "Giá Bán";
                if (dataGridView1.Columns.Contains("MaNCC")) dataGridView1.Columns["MaNCC"].HeaderText = "Mã NCC";

                // Định dạng cột Giá Bán (tiền tệ)
                if (dataGridView1.Columns.Contains("GiaBan"))
                {
                    dataGridView1.Columns["GiaBan"].DefaultCellStyle.Format = "N0";
                    dataGridView1.Columns["GiaBan"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }

                // Tự động giãn cột Tên linh kiện cho đẹp
                if (dataGridView1.Columns.Contains("TenLK"))
                    dataGridView1.Columns["TenLK"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

                // Khóa cột Mã LK (không cho sửa mã)
                if (dataGridView1.Columns.Contains("MaLK"))
                    dataGridView1.Columns["MaLK"].ReadOnly = true;
            }
        }
    }
}
