using Microsoft.AspNetCore.Mvc;
using productos.Models;

namespace productos.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductoController : ControllerBase
{
    [HttpGet("{id}")]
    public IActionResult GetProducto(int id)
    {
        if (id == 1)
        {
            var producto = new Producto
            {
                Id = 1,
                Nombre = "Laptop",
                Precio = 800,
                Detalle = "Laptop Dell Core i7"
            };

            return Ok(producto);
        }

        if (id == 2)
        {
            var producto = new Producto
            {
                Id = 2,
                Nombre = "Mouse",
                Precio = 20,
                Detalle = "Mouse inalámbrico"
            };

            return Ok(producto);
        }

        if (id == 3)
        {
            var producto = new Producto
            {
                Id = 3,
                Nombre = "Teclado",
                Precio = 35,
                Detalle = "Teclado mecánico"
            };

            return Ok(producto);
        }

        return NotFound();
    }
}