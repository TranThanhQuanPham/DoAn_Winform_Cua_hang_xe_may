using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DOAN_CNNET.Model
{
    public class NHANVIEN
    {
        int _MaNV;
        string _HoTen;
        string _ChucVu;
        string _TaiKhoan;
        string _MatKhau;
        string _PhanQuyen;
        decimal _Luong;
        string _TrangThai;

        public int MaNV { get => _MaNV; set => _MaNV = value; }
        public string HoTen { get => _HoTen; set => _HoTen = value; }
        public string ChucVu { get => _ChucVu; set => _ChucVu = value; }
        public string TaiKhoan { get => _TaiKhoan; set => _TaiKhoan = value; }
        public string MatKhau { get => _MatKhau; set => _MatKhau = value; }
        public string PhanQuyen { get => _PhanQuyen; set => _PhanQuyen = value; }
        public decimal Luong { get => _Luong; set => _Luong = value; }
        public string TrangThai { get => _TrangThai; set => _TrangThai = value; }
    }
}
