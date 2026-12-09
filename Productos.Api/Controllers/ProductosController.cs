using Microsoft.AspNetCore.Mvc;
using Productos.Domain.Entities;
using Productos.Domain.Interfaces;

namespace Productos.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductosController : ControllerBase
{
    private readonly IProductoRepository _repositorio;

    public ProductosController(IProductoRepository repositorio)
    {
        _repositorio = repositorio;
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerTodos()
    {
        var productos = await _repositorio.ObtenerTodosAsync();
        return Ok(productos);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> ObtenerPorId(int id)
    {
        var producto = await _repositorio.ObtenerPorIdAsync(id);
        if (producto is null)
            return NotFound();
        return Ok(producto);
    }

    [HttpPost]
    public async Task<IActionResult> Crear(CrearProductoRequest request)
    {
        try
        {
            var producto = new Producto(_repositorio.ObtenerSiguienteId(), request.Nombre, request.Precio, request.Stock);
            await _repositorio.AgregarAsync(producto);
            return CreatedAtAction(nameof(ObtenerPorId), new { id = producto.Id }, producto);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}

public record CrearProductoRequest(string Nombre, decimal Precio, int Stock);