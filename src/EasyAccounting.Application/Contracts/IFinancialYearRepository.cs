using EasyAccounting.Domain.Entities;

namespace EasyAccounting.Application.Contracts
{
    public interface IFinancialYearRepository
    {
        Task<FinancialYear?> GetByIdAsync(int id, CancellationToken ct = default);
    }
}
