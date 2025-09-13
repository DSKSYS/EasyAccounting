namespace EasyAccounting.Domain.Entities
{
    public class AccountGroup
    {
        public int AccountGroupId { get; set; }
        public int? ParentGroupId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Nature { get; set; } = string.Empty;
        public bool IsDefault { get; set; }
    }
}
