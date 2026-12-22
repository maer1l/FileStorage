using System.Security.Claims;

namespace FileStorage.Services
{
    public interface IToken
    {
        Task<bool> Exists(IEnumerable<Claim> claims);
        Task<bool> Exists(string guid);
        Task<string> generateJTI();
        Task AddToBlackList(IEnumerable<Claim> claims);
    }
}
