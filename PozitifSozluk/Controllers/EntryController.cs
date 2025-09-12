using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PozitifSozluk.Business.Abstract;
using PozitifSozluk.Models;

namespace PozitifSozluk.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class EntriesController : ControllerBase
    {

        private readonly IEntryService _entryService;

        public EntriesController(IEntryService entryService)
        {
            _entryService = entryService;
        }

        [HttpPost("{titleId}/create")]
        public async Task<IActionResult> Create(string titleId, [FromBody] Entry entry)
        {
            var authorId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (authorId == null)
            {
                return Unauthorized("Token'dan yazar bilgisi alınamadı.");
            }

            await _entryService.CreateEntryAsync(titleId, entry, authorId);

            return Ok("Entry başarıyla oluşturuldu.");
        }

        // Bu metot, tek bir yazıyı ID'sine göre getirir.
        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> Get(string id)
        {
            var entry = await _entryService.GetEntryByIdAsync(id);
            if (entry == null)
            {
                return NotFound();
            }
            return Ok(entry);
        }

        // Bu metot, tüm benzersiz başlıkları getirir.
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAllTitles()
        {
            var titles = await _entryService.GetTitlesAsync();
            return Ok(titles);
        }

        // Bu metot, başlık metnine göre tüm yazıları getirir.
        [HttpGet("by-title/{title}")] // Rotayı düzenle
        [AllowAnonymous]
        public async Task<IActionResult> GetByTitle(string title) // Parametre adını düzenle
        {
            var entries = await _entryService.GetEntriesByTitleAsync(title);
            if (entries == null || !entries.Any())
            {
                return NotFound();
            }
            return Ok(entries);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] Entry entry)
        {
            entry.Id = id;
            await _entryService.UpdateEntryAsync(id, entry);
            return Ok("Entry başarıyla güncellendi.");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            await _entryService.DeleteEntryAsync(id);
            return Ok("Entry başarıyla silindi.");
        }
    }
}