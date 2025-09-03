using PozitifSozluk.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PozitifSozluk.Business.Abstract
{
    public interface ITitleService
    {
        Task AddAsync(Title title);
        Task<Title?> GetIdAsync(string id);
        Task<List<Title>> GetAllAsync();
        Task UpdateAsync(string id, Title title);
        Task DeleteAsync(string id);
    }
}