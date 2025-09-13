using EasyAccounting.Application.Contracts;
using EasyAccounting.Application.Infrastructure;
using EasyAccounting.Application.Dtos;
using EasyAccounting.Domain.Entities;

namespace EasyAccounting.Application.Services
{
    public class VoucherService : IVoucherService
    {
        private readonly IVoucherRepository _voucherRepo;
        private readonly IVoucherTypeRepository _voucherTypeRepo;

        // short codes used to lookup voucher types if dto doesn't include an ID
        private const string JournalShortCode = "JE";
        private const string ReceiptShortCode = "REC";
        private const string PaymentShortCode = "PAY";

        public VoucherService(IVoucherRepository voucherRepo, IVoucherTypeRepository voucherTypeRepo)
        {
            _voucherRepo = voucherRepo;
            _voucherTypeRepo = voucherTypeRepo;
        }

        public Task<int> CreateJournalEntryAsync(CreateVoucherDto dto, CancellationToken ct = default)
            => CreateAsync(dto, voucherTypeShortCode: JournalShortCode, ct: ct);

        public Task<int> CreateReceiptAsync(CreateVoucherDto dto, CancellationToken ct = default)
            => CreateAsync(dto, voucherTypeShortCode: ReceiptShortCode, ct: ct);

        public Task<int> CreatePaymentAsync(CreateVoucherDto dto, CancellationToken ct = default)
            => CreateAsync(dto, voucherTypeShortCode: PaymentShortCode, ct: ct);

        public async Task<int> CreateAsync(CreateVoucherDto dto, int? voucherTypeId = null, string? voucherTypeShortCode = null, CancellationToken ct = default)
        {
            // Basic validation
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            if (dto.Details == null || !dto.Details.Any()) throw new InvalidOperationException("Voucher must have at least one detail line.");

            // Make sure amounts are positive
            if (dto.Details.Any(d => d.Amount <= 0)) throw new InvalidOperationException("All detail amounts must be greater than zero.");

            // Compute totals by EntryType (accept "D","Debit","C","Credit" case-insensitive)
            decimal totalDebits = dto.Details
                .Where(d => IsDebit(d.EntryType))
                .Sum(d => d.Amount);

            decimal totalCredits = dto.Details
                .Where(d => IsCredit(d.EntryType))
                .Sum(d => d.Amount);

            if (totalDebits != totalCredits)
                throw new InvalidOperationException($"Voucher is not balanced. Debits = {totalDebits}, Credits = {totalCredits}.");

            // Resolve voucher type id if not provided
            int typeId = voucherTypeId ?? dto.VoucherTypeId;
            if (typeId <= 0)
            {
                if (!string.IsNullOrWhiteSpace(voucherTypeShortCode))
                {
                    var vt = await _voucherTypeRepo.GetByShortCodeAsync(voucherTypeShortCode, ct);
                    if (vt == null)
                        throw new InvalidOperationException($"Voucher type with short code '{voucherTypeShortCode}' not found.");
                    typeId = vt.VoucherTypeId;
                }
                else if (dto.VoucherTypeId > 0)
                {
                    typeId = dto.VoucherTypeId;
                }
                else
                {
                    throw new InvalidOperationException("VoucherTypeId or voucher type short code must be provided.");
                }
            }

            // Map DTO to domain Voucher + details
            var voucher = new Voucher
            {
                CompanyId = dto.CompanyId,
                VoucherTypeId = typeId,
                VoucherNumber = dto.VoucherNumber,
                VoucherDate = dto.VoucherDate,
                ShortNarration = dto.ShortNarration,
                TotalAmount = dto.Details.Sum(d => d.Amount),
                FinancialYearId = null // set if you compute from company / config
            };

            var details = dto.Details.Select(d => new VoucherDetail
            {
                AccountId = d.AccountId,
                Amount = d.Amount,
                EntryType = d.EntryType,
                PartyId = d.PartyId,
                Narration = d.Narration
            });

            // Persist via IVoucherRepository (transactional inside repo)
            var createdId = await _voucherRepo.CreateAsync(voucher, details, ct);
            return createdId;
        }

        private static bool IsDebit(string entryType)
        {
            if (string.IsNullOrWhiteSpace(entryType)) return false;
            var t = entryType.Trim().ToLowerInvariant();
            return t == "d" || t == "debit";
        }

        private static bool IsCredit(string entryType)
        {
            if (string.IsNullOrWhiteSpace(entryType)) return false;
            var t = entryType.Trim().ToLowerInvariant();
            return t == "c" || t == "credit";
        }
    }
}
