using HexagonalSample.Domain.Entities;

namespace HexagonalSample.Domain.SecondaryPorts
{
    public interface ICategoryRepository
    {
        Task<List<Category>> GetAllAsync();
        Task<Category> GetByIdAsync(int id);
        Task CreateAsync(Category category);

    }
}
