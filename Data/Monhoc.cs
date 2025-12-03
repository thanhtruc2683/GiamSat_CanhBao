using System;
using System.Collections.Generic;

namespace GiamSat_CanhBao.Data;

public partial class Monhoc
{
    public string MaMonHoc { get; set; } = null!;

    public string TenMonHoc { get; set; } = null!;

    public int SoTinChi { get; set; }

    public virtual ICollection<ChuongtrinhDt> ChuongtrinhDts { get; set; } = new List<ChuongtrinhDt>();

    public virtual ICollection<Ketquahoctap> Ketquahoctaps { get; set; } = new List<Ketquahoctap>();

    public virtual ICollection<Monhoctruoc> Monhoctruocs { get; set; } = new List<Monhoctruoc>();
}
