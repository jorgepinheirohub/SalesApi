using Sales.Domain.Entities;

namespace Sales.Infrastructure.Interfaces
{
    public interface ICsvReader
    {
        Task<IEnumerable<Sale>> ReadAsync(Stream stream);
    }
}