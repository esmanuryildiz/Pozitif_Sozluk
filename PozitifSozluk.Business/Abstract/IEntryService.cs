using PozitifSozluk.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PozitifSozluk.Business.Abstract
{
    public interface IEntryService
    {
        // authorId parametresini ekledik
        Task CreateEntryAsync(string titleId, Entry entry, string authorId);
        Task<Entry?> GetEntryByIdAsync(string id);
        Task<List<Entry>> GetAllEntriesAsync();
        Task UpdateEntryAsync(string id, Entry entry);
        Task DeleteEntryAsync(string id);
        Task<List<Entry>> GetEntriesByTitleIdAsync(string titleId);
        Task<IEnumerable<string>> GetTitlesAsync();
        Task<IEnumerable<Entry>> GetEntriesByTitleAsync(string title);
    }
}