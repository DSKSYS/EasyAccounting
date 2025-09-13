namespace EasyAccounting.Domain.Entities
{
    public class VoucherType
    {
        public int VoucherTypeId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string ShortCode { get; set; } = string.Empty;
        public bool IsSystem { get; set; }
    }
}
