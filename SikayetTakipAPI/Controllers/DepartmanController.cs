using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SikayetTakipAPI.Models.DTOs;
using SikayetTakipAPI.Services.Interfaces;

namespace SikayetTakipAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DepartmanController : ControllerBase
    {
        private readonly IDepartmanService _departmanService;

        public DepartmanController(IDepartmanService departmanService)
        {
            _departmanService = departmanService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var departmanlar = await _departmanService.GetAllAsync();
            return Ok(departmanlar);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var departman = await _departmanService.GetByIdAsync(id);
            if (departman == null)
                return NotFound(new { mesaj = "Departman bulunamadı." });

            return Ok(departman);
        }

        [HttpPost]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Create([FromBody] DepartmanCreateDto dto)
        {
            var departman = await _departmanService.CreateAsync(dto.Ad, dto.Kategori);
            return Ok(departman);
        }
    }
}