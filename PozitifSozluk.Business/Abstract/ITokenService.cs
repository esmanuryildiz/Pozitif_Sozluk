using PozitifSozluk.Models;

namespace PozitifSozluk.Business.Abstract
{
    public interface ITokenService
    {
        string CreateToken(User user);
    }
}