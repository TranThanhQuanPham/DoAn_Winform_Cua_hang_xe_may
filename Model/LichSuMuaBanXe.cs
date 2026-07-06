using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DOAN_CNNET.Model
{
    public class LichSuMuaBanXe
    {
        private DBConnect db;
        private DataTable dtHoaDon;
        private DataTable dtChiTiet;

        public LichSuMuaBanXe()
        {
            db = new DBConnect();
            dtHoaDon = db.LoadHoaDonBanHang();
            dtChiTiet = db.LoadChiTietHoaDon();
        }

        public DataView LocHoaDon(string maKH, DateTime? ngay)
        {
            string filter = "";

            if (!string.IsNullOrEmpty(maKH))
                filter = $"MaKH = '{maKH}'";

            if (ngay.HasValue)
            {
                if (!string.IsNullOrEmpty(filter))
                    filter += " AND ";
                filter += $"NgayLap >= #{ngay.Value:MM/dd/yyyy}# AND NgayLap < #{ngay.Value.AddDays(1):MM/dd/yyyy}#";
            }

            return new DataView(dtHoaDon) { RowFilter = filter };
        }

        public DataView LayChiTietHoaDon(DataView dvHoaDon)
        {
            if (dvHoaDon.Count == 0) return null;

            string maHDFilter = string.Join(",", dvHoaDon.ToTable().AsEnumerable().Select(r => $"'{r["MaHD"]}'"));
            DataView dvChiTiet = new DataView(dtChiTiet)
            {
                RowFilter = $"MaHD IN ({maHDFilter})"
            };
            return dvChiTiet;
        }
    }
}
