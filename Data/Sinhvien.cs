using System;
using System.Collections.Generic;

namespace GiamSat_CanhBao.Data;

public partial class Sinhvien
{
    public string MaSinhVien { get; set; } = null!;

    public string HoTen { get; set; } = null!;

    public DateOnly? NgaySinh { get; set; }

    public string? GioiTinh { get; set; }

    public string? Email { get; set; }

    public int MaTaiKhoan { get; set; }

    public string MaLop { get; set; } = null!;

    public virtual ICollection<Chitietcanhbao> Chitietcanhbaos { get; set; } = new List<Chitietcanhbao>();

    public virtual ICollection<Ketquahoctap> Ketquahoctaps { get; set; } = new List<Ketquahoctap>();

    public virtual Lop MaLopNavigation { get; set; } = null!;

    public virtual Taikhoan MaTaiKhoanNavigation { get; set; } = null!;

    public virtual ICollection<Phuhuynh> Phuhuynhs { get; set; } = new List<Phuhuynh>();
}
