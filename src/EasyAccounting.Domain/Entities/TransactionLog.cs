using System;
namespace EasyAccounting.Domain.Entities
{
    public class TransactionLog
    {
        public int LogId { get; set; }
        public int CompanyId { get; set; }
        public int UserId { get; set; }
        public string ActionType { get; set; } = string.Empty;
        public string TableName { get; set; } = string.Empty;
        public string RecordId { get; set; } = string.Empty;
        public DateTime ActionTime { get; set; }
        public string? Details { get; set; }
    }
}
