using ASP_HW_8.Filters;
using ASP_HW_8.Models;
using Microsoft.AspNetCore.Mvc;

namespace ASP_HW_8.Controlers;

[ApiController]
[Route("products")]
[LogFilter]
[AuthFilter]
public class ProductsController : ControllerBase
{
    private static readonly List<Product> Products = new()
    {
        new Product { Id = 1, Name = "Apple", Price = 10 },
        new Product { Id = 2, Name = "Banana", Price = 5 }
    };

    [HttpGet]
    public IActionResult GetProducts()
    {
        return Ok(Products);
    }

    [HttpGet("{id}")]
    public IActionResult GetProduct(int id)
    {
        var product = Products.FirstOrDefault(p => p.Id == id);

        if (product == null)
            throw new Exception("Product not found");

        return Ok(product);
    }

    [HttpPost]
    public IActionResult CreateProduct(Product product)
    {
        product.Id = Products.Max(p => p.Id) + 1;
        Products.Add(product);

        return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, product);
    }
}