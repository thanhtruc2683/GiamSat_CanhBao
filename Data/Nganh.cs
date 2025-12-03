using System;
using System.Collections.Generic;

namespace GiamSat_CanhBao.Data;

public partial class Nganh
{
    public string MaNganh { get; set; } = null!;

    public string TenNganh { get; set; } = null!;

    public string? TenKhoa { get; set; }

    public virtual ICollection<ChuongtrinhDt> ChuongtrinhDts { get; set; } = new List<ChuongtrinhDt>();

    public virtual ICollection<Giangvien> Giangviens { get; set; } = new List<Giangvien>();

    public virtual ICollection<Lop> Lops { get; set; } = new List<Lop>();
}
