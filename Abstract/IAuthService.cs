using GiamSat_CanhBao.DTO;

namespace GiamSat_CanhBao.Abstract
{
    public interface IAuthService
    {
        Task<Result<string>> LoginAsync(LoginDTO loginDto);
    }
}
