using System;
namespace EasyAccounting.Domain.Entities
{
    public class FinancialYear
    {
        public int FinancialYearId { get; set; }
        public int CompanyId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsCurrent { get; set; }
    }
}
