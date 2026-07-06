using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DOAN_CNNET.Model
{
    public class HOADONBANHANG
    {
        int _MaHD;
        DateTime _NgayLap;
        int _MaKH;
        int _MaNV;
        decimal _TongTien;
        decimal _GiamGia;
        decimal _ThanhToan;

        public int MaHD { get => _MaHD; set => _MaHD = value; }
        public DateTime NgayLap { get => _NgayLap; set => _NgayLap = value; }
        public int MaKH { get => _MaKH; set => _MaKH = value; }
        public int MaNV { get => _MaNV; set => _MaNV = value; }
        public decimal TongTien { get => _TongTien; set => _TongTien = value; }
        public decimal GiamGia { get => _GiamGia; set => _GiamGia = value; }
        public decimal ThanhToan { get => _ThanhToan; set => _ThanhToan = value; }
    }
}
