using Microsoft.AspNetCore.Mvc;
using EasyAccounting.Application.Contracts;
using EasyAccounting.Application.Dtos;
using EasyAccounting.Domain.Entities;

namespace EasyAccounting.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccountsController : ControllerBase
    {
        private readonly IAccountRepository _repo;

        public AccountsController(IAccountRepository repo) => _repo = repo;

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var account = await _repo.GetByIdAsync(id);
            if (account == null) return NotFound();
            return Ok(account);
        }

        [HttpGet("")]
        public async Task<IActionResult> GetAll ()
        {
            var account = await _repo.GetAllAsync();
            if (account == null) return NotFound();
            return Ok(account);
        }

        [HttpGet("company/{companyId:int}")]
        public async Task<IActionResult> GetByCompany(int companyId)
        {
            var accounts = await _repo.GetByCompanyAsync(companyId);
            return Ok(accounts);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateAccountDto dto)
        {
            var entity = new Account
            {
                AccountGroupId = dto.AccountGroupId,
                CompanyId = dto.CompanyId,
                Code = dto.Code,
                Name = dto.Name,
                OpeningBalance = dto.OpeningBalance
            };

            var id = await _repo.CreateAsync(entity);
            return CreatedAtAction(nameof(Get), new { id }, new { id });
        }
    }
}
