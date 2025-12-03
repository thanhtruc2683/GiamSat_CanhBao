using System;
using System.Collections.Generic;

namespace GiamSat_CanhBao.Data;

public partial class Phuhuynh
{
    public int MaPhuHuynh { get; set; }

    public string? HoTen { get; set; }

    public int MaTaiKhoan { get; set; }

    public string MaSinhVien { get; set; } = null!;

    public virtual Sinhvien MaSinhVienNavigation { get; set; } = null!;

    public virtual Taikhoan MaTaiKhoanNavigation { get; set; } = null!;
}
