namespace EasyAccounting.Application.Dtos
{
    public record CreateCompanyDto(string Name, string Address, string GSTIN, DateTime StartFiscalYear, DateTime EndFiscalYear, string Phone, string Email, int? CurrencyId);
    public record LoginDto(string Username, string Password);
    public record RegisterDto(string Username, string Password, string? Role);
    public record CreateAccountDto(int AccountGroupId, int CompanyId, string Code, string Name, decimal OpeningBalance, DateTime? StartDate = null, DateTime? EndDate = null, bool IsSystem = false,bool isActive=true);
    public record VoucherDetailDto(int AccountId, decimal Amount, string EntryType, int? PartyId, string Narration);
    public record CreateVoucherDto(int CompanyId, int VoucherTypeId, string VoucherNumber, DateTime VoucherDate, string ShortNarration, IEnumerable<VoucherDetailDto> Details);


 }
