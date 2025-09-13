namespace EasyAccounting.Domain.Entities
{
    public class VoucherNumberSeries
    {
        public int SeriesId { get; set; }
        public int CompanyId { get; set; }
        public int VoucherTypeId { get; set; }
        public string? Prefix { get; set; }
        public int LastNumber { get; set; }
        public int NumberLength { get; set; }
        public bool YearlyReset { get; set; }
        public int? LastResetYear { get; set; }
    }
}
