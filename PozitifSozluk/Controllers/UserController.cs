using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PozitifSozluk.Business.Abstract;
using PozitifSozluk.Models;
using PozitifSozluk.Models.ViewModels;

namespace PozitifSozluk.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly ITokenService _tokenService;

        public UsersController(IUserService userService, ITokenService tokenService) // constructor'ı güncelle
        {
            _userService = userService;
            _tokenService = tokenService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> RegisterUser([FromBody] User user)
        {
            if (user == null)
            {
                return BadRequest("Kullanıcı verisi boş olamaz.");
            }

            try
            {
                await _userService.CreateUserAsync(user);
                return Ok("Kullanıcı başarıyla kaydedildi.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPost("login")]
        [AllowAnonymous] // Login metodu herkes tarafından çağrılabilmeli
        public async Task<IActionResult> Login([FromBody] LoginViewModel loginViewModel)
        {
            var user = await _userService.GetUserByEmailAsync(loginViewModel.Email);

            if (user == null || !user.Password.Equals(loginViewModel.Password))
            {
                return Unauthorized("Kullanıcı adı veya şifre yanlış.");
            }

            var token = _tokenService.CreateToken(user);

            return Ok(new { token = token });
        }

    }
}