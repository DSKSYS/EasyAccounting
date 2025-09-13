using System;
namespace EasyAccounting.Domain.Entities
{
    public class Company
    {
        public int CompanyId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string GSTIN { get; set; } = string.Empty;
        public DateTime StartFiscalYear { get; set; }
        public DateTime EndFiscalYear { get; set; }
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int? CurrencyId { get; set; }
    }
}
