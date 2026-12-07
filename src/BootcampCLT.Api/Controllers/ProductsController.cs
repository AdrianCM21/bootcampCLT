using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using BootcampCLT.Application.Products;
using BootcampCLT.Application.Products.Commands.CreateProduct;
using BootcampCLT.Application.Products.Commands.DeleteProduct;
using BootcampCLT.Application.Products.Commands.UpdateProduct;
using BootcampCLT.Application.Products.Queries;

namespace BootcampCLT.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/products")]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public class ProductsController : ControllerBase
    {
        private readonly ListProductsHandler _listProducts;
        private readonly CreateProductHandler _createProduct;
        private readonly UpdateProductHandler _updateProduct;
        private readonly DeleteProductHandler _deleteProduct;
        private readonly GetProductByIdHandler _getProductById;

        public ProductsController(
            CreateProductHandler createProduct,
            UpdateProductHandler updateProduct,
            DeleteProductHandler deleteProduct,
            GetProductByIdHandler getProductById,
            ListProductsHandler listProducts)
        {
            _createProduct = createProduct;
            _updateProduct = updateProduct;
            _deleteProduct = deleteProduct;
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
        [ProducesResponseType<ProductResponse>(StatusCodes.Status201Created)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
        public async Task<ActionResult<ProductResponse>> Create(
            CreateProductRequest request,
            CancellationToken cancellationToken)
        {
            var command = new CreateProductCommand(
                request.Name, request.Description, request.Price, request.Stock);
            var product = await _createProduct.Handle(command, cancellationToken);

            return CreatedAtAction(
                nameof(GetById), new { id = product.Id, version = "1.0" }, product);
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> Update(
            int id,
            UpdateProductRequest request,
            CancellationToken cancellationToken)
        {
            var command = new UpdateProductCommand(
                id, request.Name, request.Description, request.Price, request.Stock);
            var updated = await _updateProduct.Handle(command, cancellationToken);

            return updated ? NoContent() : NotFound();
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult Delete(int id)
        {
            return _deleteProduct.Handle(new DeleteProductCommand(id)) ? NoContent() : NotFound();
        }
    }

    public sealed record CreateProductRequest(
        string Name, string? Description, decimal Price, int Stock);

    public sealed record UpdateProductRequest(
        string Name, string? Description, decimal Price, int Stock);
}
