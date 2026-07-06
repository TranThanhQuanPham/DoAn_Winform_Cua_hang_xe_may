using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DOAN_CNNET.Model
{
    public class CHITIETHOADON
    {
        int _ID_ChiTiet;
        int _MaHD;
        int _MaXe;
        int _MaLK;
        int _SoLuong;
        decimal _DonGiaBan;
        decimal _ThanhTien;

        public int ID_ChiTiet { get => _ID_ChiTiet; set => _ID_ChiTiet = value; }
        public int MaHD { get => _MaHD; set => _MaHD = value; }
        public int MaXe { get => _MaXe; set => _MaXe = value; }
        public int MaLK { get => _MaLK; set => _MaLK = value; }
        public int SoLuong { get => _SoLuong; set => _SoLuong = value; }
        public decimal DonGiaBan { get => _DonGiaBan; set => _DonGiaBan = value; }
        public decimal ThanhTien { get => _ThanhTien; set => _ThanhTien = value; }
    }
}
