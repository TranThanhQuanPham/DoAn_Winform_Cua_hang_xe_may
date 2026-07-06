using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DOAN_CNNET.Model.Bang
{
    public class PHIEU_SUA_LOI
    {
        int _STT;
        int _MaPhieu;
        string _BienSo;
        string _Loi;
        int _MaLK;
        int _SoLuong;
        decimal _ChiPhi;
        decimal _TienCong;

        public int STT { get => _STT; set => _STT = value; }
        public int MaPhieu { get => _MaPhieu; set => _MaPhieu = value; }
        public string BienSo { get => _BienSo; set => _BienSo = value; }
        public string Loi { get => _Loi; set => _Loi = value; }
        public int MaLK { get => _MaLK; set => _MaLK = value; }
        public int SoLuong { get => _SoLuong; set => _SoLuong = value; }
        public decimal ChiPhi { get => _ChiPhi; set => _ChiPhi = value; }
        public decimal TienCong { get => _TienCong; set => _TienCong = value; }
    }
}
