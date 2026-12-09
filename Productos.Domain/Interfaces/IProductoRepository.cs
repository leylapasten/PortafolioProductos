using Productos.Domain.Entities;

namespace Productos.Domain.Interfaces;

public interface IProductoRepository
{
    Task<IEnumerable<Producto>> ObtenerTodosAsync();
    Task<Producto?> ObtenerPorIdAsync(int id);
    Task AgregarAsync(Producto producto);
    int ObtenerSiguienteId();
}