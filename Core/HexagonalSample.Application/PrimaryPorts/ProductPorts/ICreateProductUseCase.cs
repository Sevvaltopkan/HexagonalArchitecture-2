using HexagonalSample.Application.DtoClasses.Products;

namespace HexagonalSample.Application.PrimaryPorts.ProductPorts
{
    public interface ICreateProductUseCase
    {
        Task ExecuteAsync(CreateProductCommand command);

    }
}
