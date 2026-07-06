using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DOAN_CNNET.Model
{
    public class LINH_KIEN
    {
        int _MaLK;
        string _TenLK;
        string _XuatXu;
        int _SoLuong;
        decimal _GiaBan;
        int _MaNCC;

        public int MaLK { get => _MaLK; set => _MaLK = value; }
        public string TenLK { get => _TenLK; set => _TenLK = value; }
        public string XuatXu { get => _XuatXu; set => _XuatXu = value; }
        public int SoLuong { get => _SoLuong; set => _SoLuong = value; }
        public decimal GiaBan { get => _GiaBan; set => _GiaBan = value; }
        public int MaNCC { get => _MaNCC; set => _MaNCC = value; }
    }
}
