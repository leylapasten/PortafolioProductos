using Productos.Domain.Entities;
using Productos.Domain.Interfaces;

namespace Productos.Infrastructure.Repositories;

public class ProductoRepositoryEnMemoria : IProductoRepository
{
    private readonly List<Producto> _productos = new();

    public Task<IEnumerable<Producto>> ObtenerTodosAsync()
        => Task.FromResult<IEnumerable<Producto>>(_productos);

    public Task<Producto?> ObtenerPorIdAsync(int id)
        => Task.FromResult(_productos.FirstOrDefault(p => p.Id == id));

    public Task AgregarAsync(Producto producto)
    {
        _productos.Add(producto);
        return Task.CompletedTask;
    }

    public int ObtenerSiguienteId() => _productos.Count + 1;
}