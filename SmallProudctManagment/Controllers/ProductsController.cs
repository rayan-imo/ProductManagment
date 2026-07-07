using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmallProudctManagment.Features.Proudct.Command;
using SmallProudctManagment.Features.Proudct.Queries;

namespace SmallProudctManagment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController(IMediator _mediator) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult>GetAll()
        {
            var result = await _mediator.Send(new GetAllProductQuery());
            return Ok(result);
        }
        [HttpPost]
        public async Task<IActionResult>Create(CreateProductCommand createProductCommand)
        {
            var result=await _mediator.Send(createProductCommand);
            return Ok(result);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var product = await _mediator.Send(new GetProductByIdQuery(id));

            if (product == null)
                return NotFound("Product not found");

            return Ok(product);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result=await _mediator.Send(new DeleteProductCommand(id));
            return Ok(result);
        }
         [HttpPut]
        public async Task<IActionResult> Update(UpdateProductCommand command)
        {
            var updatedProduct = await _mediator.Send(command);
            return Ok(updatedProduct);
        }
    }
}
