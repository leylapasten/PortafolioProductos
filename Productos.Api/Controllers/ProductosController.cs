using Microsoft.AspNetCore.Mvc;
using Productos.Application.DTOs;
using Productos.Application.Interfaces;

namespace Productos.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductosController : ControllerBase
{
    private readonly IProductoService _servicio;

    public ProductosController(IProductoService servicio)
    {
        _servicio = servicio;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ProductoResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ObtenerTodos()
    {
        var productos = await _servicio.ObtenerTodosAsync();
        return Ok(productos);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ProductoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObtenerPorId(int id)
    {
        var producto = await _servicio.ObtenerPorIdAsync(id);

        if (producto is null)
            return NotFound();

        return Ok(producto);
    }

    [HttpPost]
    [ProducesResponseType(typeof(ProductoResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Crear(ProductoRequest request)
    {
        try
        {
            var creado = await _servicio.CrearAsync(request);
            return CreatedAtAction(nameof(ObtenerPorId), new { id = creado.Id }, creado);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}

