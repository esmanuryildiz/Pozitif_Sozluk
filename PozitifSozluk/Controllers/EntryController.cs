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
            // Yetkili kullanıcının ID'sini alıyoruz
            var authorId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (authorId == null)
            {
                return Unauthorized("Token'dan yazar bilgisi alınamadı.");
            }

            // Service metodunu güncellediğimiz şekilde çağırıyoruz
            await _entryService.CreateEntryAsync(titleId, entry, authorId);

            return Ok("Entry başarıyla oluşturuldu.");
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(string id)
        {
            var entry = await _entryService.GetEntryByIdAsync(id);
            if (entry == null)
            {
                return NotFound();
            }
            return Ok(entry);
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll()
        {
            var entries = await _entryService.GetAllEntriesAsync();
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

        [HttpGet("by-title/{titleId}")]
        public async Task<IActionResult> GetByTitleId(string titleId)
        {
            var entries = await _entryService.GetEntriesByTitleIdAsync(titleId);
            return Ok(entries);
        }
    }
}