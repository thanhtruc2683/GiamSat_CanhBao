using GiamSat_CanhBao.Data;

namespace GiamSat_CanhBao.Abstract
{
    public interface ITaikhoanRepository
    {
        Task<Taikhoan> GetByTenDangNhap(string tenDangNhap);
    }
}
