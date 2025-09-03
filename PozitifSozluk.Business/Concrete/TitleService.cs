using PozitifSozluk.Business.Abstract;
using PozitifSozluk.DataAccess.Abstract;
using PozitifSozluk.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PozitifSozluk.Business.Concrete
{
    public class TitleService : ITitleService
    {
        private readonly IRepository<Title> _titleRepository;

        public TitleService(IRepository<Title> titleRepository)
        {
            _titleRepository = titleRepository;
        }

        public async Task AddAsync(Title title)
        {
            await _titleRepository.AddAsync(title);
        }

        public async Task<Title?> GetIdAsync(string id)
        {
            return await _titleRepository.GetIdAsync(id);
        }

        public async Task<List<Title>> GetAllAsync()
        {
            return await _titleRepository.GetAllAsync();
        }

        public async Task UpdateAsync(string id, Title title)
        {
            await _titleRepository.UpdateAsync(id, title);
        }

        public async Task DeleteAsync(string id)
        {
            await _titleRepository.DeleteAsync(id);
        }
    }
}