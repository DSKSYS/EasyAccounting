namespace EasyAccounting.Domain.Entities
{
    public class Party
    {
        public int PartyId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Contact { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int? CountryId { get; set; }
    }
}
