using LumitecAPI.Clases;
using LumitecAPI.Models.DTOS;
using System.Security.Claims;
namespace LumitecAPI.Services.AuthServices.AuthInterface
{
    public interface ISesionService
    {
        Task<ClsServiceResult<TokensDTO>> Login(string username, string password);
        Task<ClsServiceResult<string>> Register(string username, string password);
        Task<ClsServiceResult<TokensDTO>> RefreshToken(string token, string refreshtoken);
        Task<ClsServiceResult<bool>> Logout(ClaimsPrincipal User);

    }
}
