using DOAN_CNNET.Model.Bang;
using DOAN_CNNET.QUANLYXETableAdapters;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DOAN_CNNET.Model
{
    public class PhieuSuaChuaService
    {
        private DBConnect db;
        PHIEU_LOI_LKTableAdapter daPhieuloilk;
        VW_PHIEU_LOI_DAYDUTableAdapter daView;
        public PhieuSuaChuaService()
        {
            db = new DBConnect();
            daPhieuloilk = new PHIEU_LOI_LKTableAdapter();
            daView = new VW_PHIEU_LOI_DAYDUTableAdapter();
        }

        // Lấy dữ liệu distinct MaPhieu cho combobox
        public DataTable GetDistinctMaPhieu()
        {
            DataTable dt = db.LoadPhieuSua();
            var distinctMP = dt.AsEnumerable()
                                .GroupBy(r => r.Field<int>("MaPhieu"))
                                .Select(g => g.First())
                                .CopyToDataTable();
            return distinctMP;
        }

        // Lấy dữ liệu distinct LinhKien cho combobox
        public DataTable GetDistinctLinhKien()
        {
            DataTable dtLK = db.LoadLinhKien();
            var distinctLK = dtLK.AsEnumerable()
                                 .GroupBy(r => r.Field<string>("TenLK"))
                                 .Select(g => g.First())
                                 .CopyToDataTable();
            return distinctLK;
        }

        // Lấy thông tin phiếu theo MaPhieu
        public DataRow GetPhieuByMaPhieu(int maPhieu)
        {
            DataTable dt = db.LoadPhieuSua();
            var row = dt.AsEnumerable()
                        .FirstOrDefault(r => r.Field<int>("MaPhieu") == maPhieu);
            return row;
        }

        // Lọc dữ liệu chi tiết phiếu theo MaPhieu
        public DataView FilterPhieuDetails(int maPhieu)
        {
            DataTable dt = LoadView();
            DataView dv = new DataView(dt);
            dv.RowFilter = $"MaPhieu = '{maPhieu}'";
            return dv;
        }
        public bool ThemPhieu(PHIEU_SUA_LOI pS_loi)
        {
            try
            {

                daPhieuloilk.Insert1(pS_loi.MaPhieu, pS_loi.BienSo, pS_loi.Loi, pS_loi.MaLK, pS_loi.SoLuong, pS_loi.ChiPhi, pS_loi.TienCong);
                return true;

            }
            catch
            {
                return false;
            }
        }
        public DataTable LoadView()
        {
            return daPhieuloilk.GetDataByDL();
        }


        public bool SuaPhieuSuaLoi(int stt, int maLK, int soLuong, decimal tienCong)
        {
            try
            {
                daPhieuloilk.UpdateQuery(maLK, soLuong, tienCong, stt);

                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool XoaPhieuSuaLoi(int stt)
        {
            try
            {
                daPhieuloilk.DeleteQuery(stt);

                return true;
            }
            catch
            {
                return false;
            }
        }
        public int GetNextMaPhieu()
        {
            DataTable dt = daPhieuloilk.GetData();
            if (dt.Rows.Count == 0)
                return 1;
            else
                return dt.AsEnumerable()
                         .Max(r => r.Field<int>("MaPhieu")) + 1;
        }
        private LINH_KIENTableAdapter lkAdapter = new LINH_KIENTableAdapter();
        public decimal GetDonGia(int maLK)
        {
            var dt = lkAdapter.GetDonGia(maLK);

            if (dt != null && dt.Rows.Count > 0)
            {
                return dt[0].GiaBan;
            }

            return 0;
        }
    }
}

