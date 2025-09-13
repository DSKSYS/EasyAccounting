using Microsoft.AspNetCore.Mvc;
using EasyAccounting.Application.Contracts;
using EasyAccounting.Application.Dtos;
using EasyAccounting.Domain.Entities;

namespace EasyAccounting.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CompaniesController : ControllerBase
    {
        private readonly ICompanyRepository _repo;

        public CompaniesController(ICompanyRepository repo) => _repo = repo;

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var c = await _repo.GetByIdAsync(id);
            if (c == null) return NotFound();
            return Ok(c);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _repo.GetAllAsync();
            return Ok(list);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCompanyDto dto)
        {
            var entity = new Company
            {
                Name = dto.Name,
                Address = dto.Address,
                GSTIN = dto.GSTIN,
                StartFiscalYear = dto.StartFiscalYear,
                EndFiscalYear = dto.EndFiscalYear,
                Phone = dto.Phone,
                Email = dto.Email,
                CurrencyId = dto.CurrencyId
            };

            var id = await _repo.CreateAsync(entity);
            return CreatedAtAction(nameof(Get), new { id }, new { id });
        }
    }
}
