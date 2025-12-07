using HexagonalSample.Domain.Entities;

namespace HexagonalSample.Domain.SecondaryPorts
{
    public interface IProductRepository
    {
        Task<List<Product>> GetAllAsync();
        Task<Product> GetByIdAsync(int id);
        Task CreateAsync(Product product);
    }
}
