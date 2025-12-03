using System;
using System.Collections.Generic;

namespace GiamSat_CanhBao.Data;

public partial class Taikhoan
{
    public int MaTaiKhoan { get; set; }

    public string TenDangNhap { get; set; } = null!;

    public string MatKhauHash { get; set; } = null!;

    public bool? TrangThai { get; set; }

    public string VaiTro { get; set; } = null!;

    public virtual ICollection<Giangvien> Giangviens { get; set; } = new List<Giangvien>();

    public virtual ICollection<Phuhuynh> Phuhuynhs { get; set; } = new List<Phuhuynh>();

    public virtual ICollection<Sinhvien> Sinhviens { get; set; } = new List<Sinhvien>();
}
