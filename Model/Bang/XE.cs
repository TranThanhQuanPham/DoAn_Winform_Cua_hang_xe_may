using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DOAN_CNNET.Model
{
    public class XE
    {
        int _MaXe;
        string _TenXe;
        string _LoaiXe;
        int _SoLuong;
        decimal _GiaBan;
        int _MaNCC;
        string _MauSac;

        public int MaXe { get => _MaXe; set => _MaXe = value; }
        public string TenXe { get => _TenXe; set => _TenXe = value; }
        public string LoaiXe { get => _LoaiXe; set => _LoaiXe = value; }
        public int SoLuong { get => _SoLuong; set => _SoLuong = value; }
        public decimal GiaBan { get => _GiaBan; set => _GiaBan = value; }
        public int MaNCC { get => _MaNCC; set => _MaNCC = value; }
        public string MauSac { get => _MauSac; set => _MauSac = value; }
    }
}
