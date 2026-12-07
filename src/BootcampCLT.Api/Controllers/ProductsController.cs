using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using BootcampCLT.Domain;
using BootcampCLT.Application.Products.Commands.CreateProduct;
using BootcampCLT.Application.Products.Commands.UpdateProduct;
using BootcampCLT.Application.Products.Queries;
using FluentValidation;

namespace BootcampCLT.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/products")]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public class ProductsController : ControllerBase
    {
        private readonly IProductRepository _repository;
        private readonly ListProductsHandler _listProducts;
        private readonly CreateProductHandler _createProduct;
        private readonly UpdateProductHandler _updateProduct;
        private readonly GetProductByIdHandler _getProductById;


        public ProductsController(
            IProductRepository repository,
            CreateProductHandler createProduct,
            UpdateProductHandler updateProduct,
            GetProductByIdHandler getProductById,
            ListProductsHandler listProducts)
        {
            _repository = repository;
            _createProduct = createProduct;
            _updateProduct = updateProduct;
            _getProductById = getProductById;
            _listProducts = listProducts;
        }

        [HttpGet]
        [ProducesResponseType<IReadOnlyList<ProductResponse>>(StatusCodes.Status200OK)]
        public ActionResult<IReadOnlyList<ProductResponse>> GetAll()
        {
            return Ok(_listProducts.Handle(new ListProductsQuery()));
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType<ProductResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<ProductResponse> GetById(int id)
        {
            var product = _getProductById.Handle(new GetProductByIdQuery(id));
            return product is null ? NotFound() : Ok(product);
        }

        [HttpPost]
        [ProducesResponseType<Product>(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<Product>> Create(
            CreateProductRequest request,
            CancellationToken cancellationToken)
        {
            try
            {
               var command = new CreateProductCommand(
                    request.Name, request.Description, request.Price, request.Stock);
                var product = await _createProduct.Handle(command, cancellationToken);
                return CreatedAtAction(
                    nameof(GetById), new { id = product.Id, version = "1.0" }, product);
            }
            catch (ValidationException ex)
            {   
                foreach (var error in ex.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                }

                return ValidationProblem(ModelState);
            }
            catch (DomainException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult Update(int id, UpdateProductRequest request)
        {
            try
            {
                var command = new UpdateProductCommand(
                    id, request.Name, request.Description, request.Price, request.Stock);
                return _updateProduct.Handle(command) ? NoContent() : NotFound();
            }
            catch (DomainException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult Delete(int id)
        {
            return _repository.Delete(id) ? NoContent() : NotFound();
        }
    }

    public sealed record CreateProductRequest(
        string Name, string? Description, decimal Price, int Stock);

    public sealed record UpdateProductRequest(
        string Name, string? Description, decimal Price, int Stock);
}
