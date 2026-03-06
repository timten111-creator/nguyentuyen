using Thikthomnay;

namespace ThiKTTest;

public class SachServiceTest
{
    private SachService _sachservice;

    [SetUp]
    public void Setup()
    {
        _sachservice = new SachService();
        _sachservice.AddSach(new Sach { maSach = "S01", tenSach = "Sach A", tacGia = "TG 1", namXuatBan = 2020, gia = 100 });
        _sachservice.AddSach(new Sach { maSach = "S02", tenSach = "Sach B", tacGia = "TG 2", namXuatBan = 2021, gia = 150 });
    }
    [Test]
    public void SuaSach_HopLe()
    {
        var sachMoi = new Sach { maSach = "S01", tenSach = "Sach A Mới", tacGia = "TG 1", namXuatBan = 2020, gia = 120 };
        bool result = _sachservice.SuaSach("S01", sachMoi);
        Assert.That(result, Is.True);
    }
    [Test]
    public void SuaSach_MaKhongTonTai()
    {
        var sachMoi = new Sach { maSach = "S03", tenSach = "Sách C", gia = 100 };
        bool result = _sachservice.SuaSach("S099", sachMoi);
        Assert.That(result, Is.False);
    }
    [Test]
    public void SuaSach_GiaAm()
    {
        var sachMoi = new Sach { maSach = "S01", tenSach = "Sach A", gia = -10 };
        Assert.Throws<ArgumentException>(() => _sachservice.SuaSach("S01", sachMoi));
    }
    [Test]
    public void SuaSach_GiaBang0()
    {
        var sachMoi = new Sach { maSach = "S01", tenSach = "Sach A", gia = 0 };
        Assert.Throws<ArgumentException>(() => _sachservice.SuaSach("S01", sachMoi));
    }
    [Test]
    public void SuaSach_TrungMaDaTonTai()
    {
        var sachMoi = new Sach { maSach = "S02", tenSach = "Sach A Mới", tacGia = "TG 1", namXuatBan = 2020, gia = 120 };
        Assert.Throws<ArgumentException>(() => _sachservice.SuaSach("S01", sachMoi));
    }
}
