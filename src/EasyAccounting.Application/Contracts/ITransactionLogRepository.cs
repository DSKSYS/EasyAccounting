using EasyAccounting.Domain.Entities;

namespace EasyAccounting.Application.Contracts
{
    public interface ITransactionLogRepository
    {
        Task<TransactionLog?> GetByIdAsync(int id, CancellationToken ct = default);
    }
}
