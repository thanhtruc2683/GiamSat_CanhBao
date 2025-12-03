using System;
using System.Collections.Generic;

namespace GiamSat_CanhBao.Data;

public partial class ChuongtrinhDt
{
    public int Id { get; set; }

    public int HocKyDuKien { get; set; }

    public bool? MonBatBuoc { get; set; }

    public string MaNganh { get; set; } = null!;

    public string MaMonHoc { get; set; } = null!;

    public virtual Monhoc MaMonHocNavigation { get; set; } = null!;

    public virtual Nganh MaNganhNavigation { get; set; } = null!;
}
