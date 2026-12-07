using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using BootcampCLT.Models;


namespace BootcampCLT.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/products")]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public class ProductsController : Controller
    {
        private static readonly List<Product> Products =
        [
            new(1, "Notebook", "Notebook para desarrollo", 1200.00m, 10),
            new(2, "Mouse", "Mouse inalámbrico", 25.50m, 30)
        ];

        private static int _nextId = 2;

        [HttpGet]
        [ProducesResponseType<IEnumerable<Product>>(StatusCodes.Status200OK)]
        public ActionResult<IEnumerable<Product>> GetAll()
        {
            return Ok(Products);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType<Product>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<Product> GetById(int id)
        {
            var product = Products.FirstOrDefault(product => product.Id == id);
            return product is null ? NotFound() : Ok(product);
        }

        [HttpPost]
        [ProducesResponseType<Product>(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]

        public ActionResult<Product> Create(CreateProductRequest request)
        {
            var product = new Product(
                ++_nextId, request.Name, request.Description, request.Price, request.Stock);
            Products.Add(product);

            // 201 + header Location apuntando al recurso nuevo
            return CreatedAtAction(
                nameof(GetById), new { id = product.Id, version = "1.0" }, product);
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        public IActionResult Update(int id, UpdateProductRequest request){
            var index = Products.FindIndex(product => product.Id == id);
            if (index < 0) return NotFound();

            Products[index] = new Product(
                id, request.Name, request.Description, request.Price, request.Stock);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        public IActionResult Delete(int id){
            var index = Products.FindIndex(product => product.Id == id);
            if (index < 0) return NotFound();

            Products.RemoveAt(index);
            return NoContent();
        }

      
        public sealed record CreateProductRequest(
            string Name, string? Description, decimal Price, int Stock);

        public sealed record UpdateProductRequest(
            string Name, string? Description, decimal Price, int Stock);
            }
}


