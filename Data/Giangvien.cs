using System;
using System.Collections.Generic;

namespace GiamSat_CanhBao.Data;

public partial class Giangvien
{
    public string MaGiangVien { get; set; } = null!;

    public string Hoten { get; set; } = null!;

    public string? Email { get; set; }

    public string? Sdt { get; set; }

    public int? MaTaiKhoan { get; set; }

    public string? MaNganh { get; set; }

    public virtual ICollection<Lop> Lops { get; set; } = new List<Lop>();

    public virtual Nganh? MaNganhNavigation { get; set; }

    public virtual Taikhoan? MaTaiKhoanNavigation { get; set; }
}
