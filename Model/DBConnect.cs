using DOAN_CNNET.Model.Bang;
using DOAN_CNNET.QUANLYXETableAdapters;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DOAN_CNNET.Model
{
    public class DBConnect
    {
        KHACHHANGTableAdapter daKhachHang;
        HOADONBANHANGTableAdapter daHoaDonBanHang;
        NHANVIENTableAdapter daNhanVien;
        TAICHINHTableAdapter daTaiChinh;
        CHITIETHOADONTableAdapter daChiTietHoaDon;
        XETableAdapter daXe;
        NHACUNGCAPTableAdapter daNhaCungCap;
        LINH_KIENTableAdapter daLinhKien;
        PHIEUSUATableAdapter daPhieuSua;
        PHIEU_LOI_LKTableAdapter daPhieu_Loi_Lk;

        public DBConnect()
        {
            daKhachHang = new KHACHHANGTableAdapter();
            daHoaDonBanHang = new HOADONBANHANGTableAdapter();
            daNhanVien = new NHANVIENTableAdapter();
            daTaiChinh = new TAICHINHTableAdapter();
            daChiTietHoaDon = new CHITIETHOADONTableAdapter();
            daXe = new XETableAdapter();
            daNhaCungCap = new NHACUNGCAPTableAdapter();
            daLinhKien = new LINH_KIENTableAdapter();
            daPhieuSua = new PHIEUSUATableAdapter();
            daPhieu_Loi_Lk= new PHIEU_LOI_LKTableAdapter();
        }

        // Load dữ liệu từ các bảng
        public DataTable LoadKhachHang()
        {
            return daKhachHang.GetData();
        }
        public DataTable LoadHoaDonBanHang()
        {
            return daHoaDonBanHang.GetData();
        }
        public DataTable LoadNhanVien()
        {
            return daNhanVien.GetData();
        }
        public DataTable LoadTaiChinh()
        {
            return daTaiChinh.GetData();
        }
        public DataTable LoadChiTietHoaDon()
        {
            return daChiTietHoaDon.GetData();
        }
        public DataTable LoadXe()
        {
            return daXe.GetData();
        }
        public DataTable LoadNhaCungCap()
        {
            return daNhaCungCap.GetData();
        }
        public DataTable LoadLinhKien()
        {
            return daLinhKien.GetData();
        }
        public DataTable LoadPhieuSua()
        {
            return daPhieuSua.GetData();
        }
        public DataTable LoadPhieu_Loi_LK()
        {
           return daPhieu_Loi_Lk.GetData();
        }
        // kiểm tra đăng nhập
        public DataTable DangNhap(string user, string pass)
        {
            try
            {
                return daNhanVien.DANGNHAP(user, pass);
            }
            catch
            {
                return null;
            }
        }


        //=======Xử lý bảng LINH KIỆN
        public bool ThemLK(LINH_KIEN lINH_KIEN)
        {
            try
            {
                daLinhKien.Insert(lINH_KIEN.TenLK, lINH_KIEN.XuatXu,lINH_KIEN.SoLuong, lINH_KIEN.GiaBan, lINH_KIEN.MaNCC);
                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool SuaLK(LINH_KIEN lINH_KIEN)
        {
            try
            {
                daLinhKien.UpdateQuery(lINH_KIEN.TenLK, lINH_KIEN.XuatXu, lINH_KIEN.SoLuong, lINH_KIEN.GiaBan, lINH_KIEN.MaNCC, lINH_KIEN.MaLK);
                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool XoaLK(int MaLK)
        {
            try
            {
                daLinhKien.DeleteQuery(MaLK);
                return true;
            }
            catch
            {
                return false;

            }
        }
        public DataTable TimLinhKien(int maLK, string tenLK, string xuatXu, int maNCC)
        {
            try
            {
                // Chuyển nullable sang giá trị hợp lệ
                int maLKParam = maLK;
                int maNCCParam = maNCC;
                string tenLKParam = string.IsNullOrEmpty(tenLK) ? "" : tenLK;
                string xuatXuParam = string.IsNullOrEmpty(xuatXu) ? "" : xuatXu;

                // Gọi TableAdapter và gán kết quả vào dt
                DataTable dt = daLinhKien.TimKiem(maLKParam, maNCCParam, tenLKParam, xuatXuParam);

                return dt;
            }
            catch
            {
                return new DataTable();
            }
        }
        
        //Tạo một phiếu mới
        public bool ThemPhieuMoi(PHIEUSUA phieuSua)
        {
            try
            {
                daPhieuSua.Insert(phieuSua.NgayLap, phieuSua.TenKH, phieuSua.SDT, phieuSua.MaNV, phieuSua.MoTa, phieuSua.BienSo);
                return true;
            }
            catch
            {
                return false;
            }
        }
 
        //== XỬ LÝ BẢNG SINH VIÊN
        public bool ThemNV(NHANVIEN nv)
        {
            try
            {
                daNhanVien.Insert(
                    nv.HoTen,
                    nv.ChucVu,
                    nv.TaiKhoan,
                    nv.MatKhau,
                    nv.PhanQuyen,
                    nv.Luong,
                    nv.TrangThai
                );
                return true;
            }
            catch
            {
                return false;
            }
        }

        // Sửa nhân viên
        public bool SuaNV(NHANVIEN nv)
        {
            try
            {
                daNhanVien.UpdateQuery(
                    nv.HoTen,
                    nv.ChucVu,
                    nv.TaiKhoan,
                    nv.MatKhau,
                    nv.PhanQuyen,
                    nv.Luong,
                    nv.TrangThai,
                    nv.MaNV 
                );
                return true;
            }
            catch
            {
                return false;
            }
        }

        // Xóa nhân viên
        public bool XoaNV(NHANVIEN nv)
        {
            try
            {
                daNhanVien.DeleteQuery(nv.MaNV);
                return true;
            }
            catch
            {
                return false;
            }
        }

        //========================= XE =========================//
        //Thêm xe
        public bool ThemXe(XE pXe)
        {
            try
            {
                daXe.Insert(pXe.TenXe, pXe.LoaiXe, pXe.SoLuong, pXe.GiaBan, pXe.MaNCC, pXe.MauSac);
                return true;
            }
            catch
            {
                return false;
            }
        }

        //Xóa xe
        public bool XoaXe(XE pXe)
        {
            try
            {
                daXe.DeleteXe(pXe.MaXe);
                return true;
            }
            catch
            {
                return false;
            }
        }

        //Sửa xe
        public bool SuaXe(XE pXe)
        {
            try
            {
                daXe.UpdateXe(pXe.TenXe, pXe.LoaiXe, pXe.SoLuong, pXe.GiaBan, pXe.MaNCC, pXe.MauSac, pXe.MaXe);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public int CountChiTietByMaXe(int maXe)
        {
            try
            {
                DataTable dt = daChiTietHoaDon.GetDataByMaXe(maXe);
                return dt.Rows.Count;
            }
            catch
            {
                return 0;
            }
        }

        public int GetNextMaXe()
        {
            DataTable dt = daXe.GetData();
            if (dt.Rows.Count == 0)
                return 1;
            else
                return dt.AsEnumerable()
                         .Max(r => r.Field<int>("MaXe")) + 1;
        }

        public void CapNhatThongTinNV(int maNV, string hoTen, string taiKhoan, string matKhau)
        {
            daNhanVien.UpdateThongTinNV(hoTen, taiKhoan, matKhau, maNV);
        }

        public int GetNextMaPhieu()
        {
            DataTable dt = daPhieuSua.GetData();
            if (dt.Rows.Count == 0)
                return 1;
            else
                return dt.AsEnumerable()
                         .Max(r => r.Field<int>("MaPhieu")) + 1;
        }
    }
}
