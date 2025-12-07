using HexagonalSample.Application.DtoClasses.Categories;

namespace HexagonalSample.Application.PrimaryPorts.CategoryPorts
{
    public interface ICreateCategoryUseCase
    {
        Task ExecuteAsync(CreateCategoryCommand command);
    }
}
