using System;
using System.Collections.Generic;

namespace GiamSat_CanhBao.Data;

public partial class Canhbao
{
    public int MaCanhBao { get; set; }

    public int MaLoaiCanhBao { get; set; }

    public int NamHocApDung { get; set; }

    public double NguongGiaTri { get; set; }

    public bool? TrangThai { get; set; }

    public virtual ICollection<Chitietcanhbao> Chitietcanhbaos { get; set; } = new List<Chitietcanhbao>();

    public virtual Loaicanhbao MaLoaiCanhBaoNavigation { get; set; } = null!;
}
