using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PozitifSozluk.Business.Abstract;
using PozitifSozluk.Models;

namespace PozitifSozluk.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize]
    public class TitleController : ControllerBase
    {
        private readonly ITitleService _titleService;

        public TitleController(ITitleService titleService)
        {
            _titleService = titleService;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Title title)
        {
            await _titleService.AddAsync(title);
            return Ok("Başlık başarıyla oluşturuldu.");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(string id)
        {
            var title = await _titleService.GetIdAsync(id);
            if (title == null)
            {
                return NotFound();
            }
            return Ok(title);
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll()
        {
            var titles = await _titleService.GetAllAsync();
            return Ok(titles);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] Title title)
        {
            title.Id = id;
            await _titleService.UpdateAsync(id, title);
            return Ok("Başlık başarıyla güncellendi.");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            await _titleService.DeleteAsync(id);
            return Ok("Başlık başarıyla silindi.");
        }
    }
}