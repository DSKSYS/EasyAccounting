using EasyAccounting.Domain.Entities;

namespace EasyAccounting.Application.Contracts
{
    public interface ICountryRepository
    {
        Task<Country?> GetByIdAsync(int id, CancellationToken ct = default);
    }
}
