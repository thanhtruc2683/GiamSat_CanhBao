using System;
using System.Collections.Generic;

namespace GiamSat_CanhBao.Data;

public partial class Monhoctruoc
{
    public string MamonhocHt { get; set; } = null!;

    public string MaMonHocTruoc { get; set; } = null!;

    public virtual Monhoc MaMonHocTruocNavigation { get; set; } = null!;
}
