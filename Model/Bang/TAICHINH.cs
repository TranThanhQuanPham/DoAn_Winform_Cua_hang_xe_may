using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DOAN_CNNET.Model
{
    public class TAICHINH
    {
        int _MaPhieu;
        DateTime _NgayLap;
        string _LoaiPhieu;
        string _NoiDung;
        decimal _SoTien;
        int _MaNV;

        public int MaPhieu { get => _MaPhieu; set => _MaPhieu = value; }
        public DateTime NgayLap { get => _NgayLap; set => _NgayLap = value; }
        public string LoaiPhieu { get => _LoaiPhieu; set => _LoaiPhieu = value; }
        public string NoiDung { get => _NoiDung; set => _NoiDung = value; }
        public decimal SoTien { get => _SoTien; set => _SoTien = value; }
        public int MaNV { get => _MaNV; set => _MaNV = value; }
    }
}
