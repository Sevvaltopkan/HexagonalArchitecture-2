using HexagonalSample.Application.DtoClasses.Categories;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace HexagonalSample.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    
    public class CategoryController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CategoryController(IMediator mediator)
        {
            _mediator = mediator;
        }

        public record CreateCategoryRequest(string Name,string Description);

        [HttpPost]
        public async Task<IActionResult> CreateCategory([FromBody] CreateCategoryRequest request)
        {
            CreateCategoryCommand command = new()
            {
                Name = request.Name,
                Description = request.Description
            };

            await _mediator.Send(command);
            return Ok("Category created");
        }
    }
}
