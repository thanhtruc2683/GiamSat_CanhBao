using System;
using System.Collections.Generic;

namespace GiamSat_CanhBao.Data;

public partial class Ketquahoctap
{
    public int Id { get; set; }

    public string MaSinhVien { get; set; } = null!;

    public string MaMonHoc { get; set; } = null!;

    public string? PhanTranKt { get; set; }

    public string? PhanTramThi { get; set; }

    public double? DiemQuaTrinh { get; set; }

    public double? DiemThi { get; set; }

    public double? DiemSo { get; set; }

    public string? DiemChu { get; set; }

    public int? HocKy { get; set; }

    public string? NamHoc { get; set; }

    public int? LanHoc { get; set; }

    public virtual Monhoc MaMonHocNavigation { get; set; } = null!;

    public virtual Sinhvien MaSinhVienNavigation { get; set; } = null!;
}
