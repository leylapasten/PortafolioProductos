using Productos.Application.DTOs;
using Productos.Application.Interfaces;
using Productos.Domain.Entities;
using Productos.Domain.Interfaces;

namespace Productos.Application.Services;

public class ProductoService : IProductoService
{
    private readonly IProductoRepository _repositorio;

    public ProductoService(IProductoRepository repositorio)
    {
        _repositorio = repositorio;
    }

    public async Task<IEnumerable<ProductoResponse>> ObtenerTodosAsync()
    {
        var productos = await _repositorio.ObtenerTodosAsync();
        return productos.Select(ConvertirAResponse);
    }

    public async Task<ProductoResponse?> ObtenerPorIdAsync(int id)
    {
        var producto = await _repositorio.ObtenerPorIdAsync(id);

        if (producto is null)
            return null;

        return ConvertirAResponse(producto);
    }

    public async Task<ProductoResponse> CrearAsync(ProductoRequest request)
    {
        var producto = new Producto(request.Nombre, request.Precio, request.Stock);

        await _repositorio.AgregarAsync(producto);

        return ConvertirAResponse(producto);
    }
    
    private static ProductoResponse ConvertirAResponse(Producto producto)
        => new(producto.Id, producto.Nombre, producto.Precio, producto.Stock);


}