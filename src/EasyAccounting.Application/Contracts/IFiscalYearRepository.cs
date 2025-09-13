using EasyAccounting.Domain.Entities;

namespace EasyAccounting.Application.Contracts
{
    public interface IFiscalYearRepository
    {
        Task<FiscalYear?> GetByIdAsync(int id, CancellationToken ct = default);
    }
}
