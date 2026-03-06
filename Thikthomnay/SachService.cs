using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Thikthomnay
{
    public class Sach
    {
        public string maSach { get; set; }
        public string tenSach { get; set; }
        public string tacGia { get; set; }
        public int namXuatBan { get; set; }
        public float gia { get; set; }
    }

    public class SachService
    {
        private List<Sach> danhSachSach = new List<Sach>();

        public void AddSach(Sach sach)
        {
            if (danhSachSach.Any(s => s.maSach == sach.maSach))
                throw new ArgumentException("Mã sách không được trùng nhau");
            danhSachSach.Add(sach);
        }
        public bool SuaSach(string maSachCanSua, Sach sachMoi)
        {
            var sachHienTai = danhSachSach.FirstOrDefault(s => s.maSach == maSachCanSua);
            if (sachHienTai == null) return false;

            if (maSachCanSua != sachMoi.maSach && danhSachSach.Any(s => s.maSach == sachMoi.maSach))
            {
                throw new ArgumentException("Mã sách mới đã tồn tại");
            }
            if (sachMoi.gia <= 0)
            {
                throw new ArgumentException("Giá sách phải lớn hơn 0");
            }

            sachHienTai.maSach = sachMoi.maSach;
            sachHienTai.tenSach = sachMoi.tenSach;
            sachHienTai.tacGia = sachMoi.tacGia;
            sachHienTai.namXuatBan = sachMoi.namXuatBan;
            sachHienTai.gia = sachMoi.gia;
            return true;
        }
    }
}
