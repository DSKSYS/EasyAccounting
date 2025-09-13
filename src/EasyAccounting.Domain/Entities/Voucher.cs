using System;
using System.Collections.Generic;
namespace EasyAccounting.Domain.Entities
{
    public class Voucher
    {
        public int VoucherId { get; set; }
        public int CompanyId { get; set; }
        public int VoucherTypeId { get; set; }
        public string VoucherNumber { get; set; } = string.Empty;
        public DateTime VoucherDate { get; set; }
        public string ShortNarration { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public int? FinancialYearId { get; set; }
        public List<VoucherDetail>? Details { get; set; }
    }
}
