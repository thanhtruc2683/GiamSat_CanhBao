using GiamSat_CanhBao.Abstract;
using GiamSat_CanhBao.Data;
using Microsoft.EntityFrameworkCore;

namespace GiamSat_CanhBao.Repository
{
    public class TaikhoanRepository : ITaikhoanRepository
    {
        private readonly GiamSatCanhBaoContext _context;
        public TaikhoanRepository(GiamSatCanhBaoContext context)
        {
            _context = context;
        }

        public async Task<Taikhoan> GetByTenDangNhap(string tenDangNhap)
        {
            // Lấy tài khoản và bao gồm (Include) cả thông tin Sinh viên nếu có quan hệ
            // Giả sử Taikhoan có quan hệ 1-1 hoặc 1-n với Sinhvien qua khóa ngoại
            return await _context.Taikhoans.FirstOrDefaultAsync(t => t.TenDangNhap == tenDangNhap);
        }
    }
}
