namespace EasyAccounting.Domain.Entities
{
    public class VoucherDetail
    {
        public int VoucherDetailId { get; set; }
        public int VoucherId { get; set; }
        public int AccountId { get; set; }
        public decimal Amount { get; set; }
        public string EntryType { get; set; } = string.Empty;
        public int? PartyId { get; set; }
        public string Narration { get; set; } = string.Empty;
    }
}
