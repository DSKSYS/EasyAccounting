using Microsoft.AspNetCore.Mvc;
using EasyAccounting.Application.Contracts;
using EasyAccounting.Application.Dtos;
using EasyAccounting.Domain.Entities;
using EasyAccounting.Application.Infrastructure;
using EasyAccounting.Application.Services;

namespace EasyAccounting.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VouchersController : ControllerBase
    {
        private readonly IVoucherRepository _voucherRepo;
        private readonly IVoucherService _voucherService;
        private readonly IVoucherNumberService _voucherNumberService;

        public VouchersController(IVoucherRepository voucherRepo,IVoucherService voucherService,IVoucherNumberService voucherNumberService) => (_voucherRepo,_voucherService,_voucherNumberService) = (voucherRepo,voucherService,voucherNumberService);

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var v = await _voucherRepo.GetByIdAsync(id);
            if (v == null) return NotFound();
            return Ok(v);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateVoucherDto dto)
        {
            var voucher = new Voucher
            {
                CompanyId = dto.CompanyId,
                VoucherTypeId = dto.VoucherTypeId,
                VoucherNumber = dto.VoucherNumber,
                VoucherDate = dto.VoucherDate,
                ShortNarration = dto.ShortNarration,
                TotalAmount = dto.Details.Sum(d => d.Amount)
            };

            var details = dto.Details.Select(d => new VoucherDetail
            {
                AccountId = d.AccountId,
                Amount = d.Amount,
                EntryType = d.EntryType,
                PartyId = d.PartyId,
                Narration = d.Narration
            });

            var id = await _voucherRepo.CreateAsync(voucher, details);
            return CreatedAtAction(nameof(Get), new { id }, new { id });
        }
    }
}
