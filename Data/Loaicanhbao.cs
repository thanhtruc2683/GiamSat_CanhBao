using System;
using System.Collections.Generic;

namespace GiamSat_CanhBao.Data;

public partial class Loaicanhbao
{
    public int MaLoaiCanhBao { get; set; }

    public string TenCanhBao { get; set; } = null!;

    public virtual ICollection<Canhbao> Canhbaos { get; set; } = new List<Canhbao>();
}
