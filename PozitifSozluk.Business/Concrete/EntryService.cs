using System.Collections.Generic;
using System.Threading.Tasks;
using PozitifSozluk.Business.Abstract;
using PozitifSozluk.DataAccess.Abstract;
using PozitifSozluk.DataAccess.Concrete;
using PozitifSozluk.Models;

namespace PozitifSozluk.Business.Concrete
{
    public class EntryService : IEntryService
    {
        private readonly IRepository<Entry> _entryRepository;

        // Bu satırı değiştirdik, artık IRepository<Title> kullanıyoruz
        private readonly IRepository<Title> _titleRepository;

        // constructor'ı da buna göre güncelliyoruz
        public EntryService(IRepository<Entry> entryRepository, IRepository<Title> titleRepository)
        {
            _entryRepository = entryRepository;
            _titleRepository = titleRepository;
        }

        public async Task CreateEntryAsync(string titleId, Entry entry, string authorId)
        {
            // Öncelikle başlığın varlığını kontrol ediyoruz
            var title = await _titleRepository.GetIdAsync(titleId);
            if (title == null)
            {
                // Başlık bulunamazsa hata döndür
                throw new Exception("Entry'nin ekleneceği başlık bulunamadı.");
            }

            entry.TitleId = titleId;
            entry.AuthorId = authorId;
            entry.Title = title.Name;

            await _entryRepository.AddAsync(entry);
        }

        public async Task<Entry?> GetEntryByIdAsync(string id)
        {
            return await _entryRepository.GetIdAsync(id);
        }

        public async Task<List<Entry>> GetAllEntriesAsync()
        {
            return await _entryRepository.GetAllAsync();
        }

        public async Task UpdateEntryAsync(string id, Entry entry)
        {
            await _entryRepository.UpdateAsync(id, entry);
        }

        public async Task DeleteEntryAsync(string id)
        {
            await _entryRepository.DeleteAsync(id);
        }

        public async Task<List<Entry>> GetEntriesByTitleIdAsync(string titleId)
        {
            return await _entryRepository.FilterAsync(e=>e.TitleId == titleId && e.Content!=null);
        }

        public async Task<IEnumerable<string>> GetTitlesAsync()
        {
            var entries = await _entryRepository.GetAllAsync();
            var uniqueTitles = entries.Select(e => e.Title).Distinct();
            return uniqueTitles;
        }

        // PozitifSozluk.Business/Concrete/EntryService.cs

        public async Task<IEnumerable<Entry>> GetEntriesByTitleAsync(string title)
        {
            // Veritabanından gelen tüm verileri çek ve filtreleme işlemini burada yap
            var entries = await _entryRepository.GetAllAsync();

            // Filtreleme yaparken başlık karşılaştırmasını büyük/küçük harf farkı olmaksızın yap
            return entries.Where(e =>
                e.Title.Equals(title, StringComparison.OrdinalIgnoreCase));
        }
    }
}