using Productos.Application.DTOs;

namespace Productos.Application.Interfaces;

public interface IProductoService
{
    Task<IEnumerable<ProductoResponse>> ObtenerTodosAsync();
    Task<ProductoResponse?> ObtenerPorIdAsync(int id);
    Task<ProductoResponse> CrearAsync(ProductoRequest request);
}