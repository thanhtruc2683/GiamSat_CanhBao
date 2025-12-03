using System;
using System.Collections.Generic;

namespace GiamSat_CanhBao.Data;

public partial class Chitietcanhbao
{
    public int Id { get; set; }

    public string MaSinhVien { get; set; } = null!;

    public int MaCauHinh { get; set; }

    public string? NoiDung { get; set; }

    public DateOnly? NgayLap { get; set; }

    public int? HocKy { get; set; }

    public virtual Canhbao MaCauHinhNavigation { get; set; } = null!;

    public virtual Sinhvien MaSinhVienNavigation { get; set; } = null!;
}
