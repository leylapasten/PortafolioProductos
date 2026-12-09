using Microsoft.EntityFrameworkCore;
using Productos.Domain.Entities;
using Productos.Domain.Interfaces;
using Productos.Infrastructure.Data;

namespace Productos.Infrastructure.Repositories;

public class ProductoRepository : IProductoRepository
{
    private readonly AppDbContext _contexto;

    public ProductoRepository(AppDbContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<IEnumerable<Producto>> ObtenerTodosAsync()
        => await _contexto.Productos.AsNoTracking().ToListAsync();

    public async Task<Producto?> ObtenerPorIdAsync(int id)
        => await _contexto.Productos.FindAsync(id);

    public async Task AgregarAsync(Producto producto)
    {
        _contexto.Productos.Add(producto);
        await _contexto.SaveChangesAsync();
    }
}