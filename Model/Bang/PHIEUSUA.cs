using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DOAN_CNNET.Model.Bang
{
    public class PHIEUSUA
    {
        int _MaPhieu;
        DateTime _NgayLap;
        string _TenKH;
        string _SDT;
        int _MaNV;
        string _MoTa;
        string _BienSo;
        public int MaPhieu { get => _MaPhieu; set => _MaPhieu = value; }
        public DateTime NgayLap { get => _NgayLap; set => _NgayLap = value; }
        public string TenKH { get => _TenKH; set => _TenKH = value; }
        public string SDT { get => _SDT; set => _SDT = value; }
        public int MaNV { get => _MaNV; set => _MaNV = value; }
        public string MoTa { get => _MoTa; set => _MoTa = value; }
        public string BienSo { get => _BienSo; set => _BienSo = value; }
    }
}
