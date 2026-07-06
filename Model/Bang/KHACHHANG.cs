using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DOAN_CNNET.Model
{
    public class KHACHHANG
    {
        int _MaKH;
        string _TenKH;
        string _SDT;
        string _DiaChi;
        DateTime _NgaySinh;
        string _Email;

        public int MaKH { get => _MaKH; set => _MaKH = value; }
        public string TenKH { get => _TenKH; set => _TenKH = value; }
        public string SDT { get => _SDT; set => _SDT = value; }
        public string DiaCh { get => _DiaChi; set => _DiaChi = value; }
        public DateTime NgaySinh { get => _NgaySinh; set => _NgaySinh = value; }
        public string Email { get => _Email; set => _Email = value; }
    }
}
