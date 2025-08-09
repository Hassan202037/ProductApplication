using Microsoft.AspNetCore.Mvc;
using ProductApplication.src.Services;

namespace ProductApplication.src.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _svc;
    public ProductsController(IProductService svc) => _svc = svc;

    // GET: api/products
    [HttpGet]
    public ActionResult GetAll() => Ok(_svc.GetAll());

    // GET: api/products/5
    [HttpGet("{id:int}")]
    public ActionResult GetById(int id)
    {
        var product = _svc.GetById(id);
        return product is null ? NotFound() : Ok(product);
    }

    // GET: api/products/ordered?desc=true
    [HttpGet("ordered")]
    public ActionResult GetOrdered([FromQuery] bool desc = false) =>
        Ok(_svc.GetOrderedByPrice(desc));
}
