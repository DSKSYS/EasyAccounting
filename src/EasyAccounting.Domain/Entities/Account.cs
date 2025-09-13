using System;
namespace EasyAccounting.Domain.Entities
{
    public class Account
    {
        public int AccountId { get; set; }
        public int AccountGroupId { get; set; }
        public int CompanyId { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public decimal OpeningBalance { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool IsSystem { get; set; }
        public bool IsActive { get; set; }
    }
}
