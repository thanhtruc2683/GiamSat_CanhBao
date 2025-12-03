using System;
using System.Collections.Generic;

namespace GiamSat_CanhBao.Data;

public partial class Lop
{
    public string MaLop { get; set; } = null!;

    public string NienKhoa { get; set; } = null!;

    public string MaNganh { get; set; } = null!;

    public string MaCvht { get; set; } = null!;

    public virtual Giangvien MaCvhtNavigation { get; set; } = null!;

    public virtual Nganh MaNganhNavigation { get; set; } = null!;

    public virtual ICollection<Sinhvien> Sinhviens { get; set; } = new List<Sinhvien>();
}
