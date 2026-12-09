using Moq;
using Productos.Application.Services;
using Productos.Domain.Entities;
using Productos.Domain.Interfaces;

namespace Productos.Tests;

public class ProductoServiceTests
{
    [Fact]
    public async Task ObtenerPorId_ProductoExiste_DevuelveProducto()
    {
        // Arrange
        var producto = new Producto("Teclado", 15000m, 10);

        var repositorioFalso = new Mock<IProductoRepository>();
        repositorioFalso
            .Setup(r => r.ObtenerPorIdAsync(1))
            .ReturnsAsync(producto);

        var servicio = new ProductoService(repositorioFalso.Object);

        // Act
        var resultado = await servicio.ObtenerPorIdAsync(1);

        // Assert
        Assert.NotNull(resultado);
        Assert.Equal("Teclado", resultado.Nombre);
        Assert.Equal(15000m, resultado.Precio);
        Assert.Equal(10, resultado.Stock);
    }

    [Fact]
    public async Task ObtenerPorId_ProductoNoExiste_DevuelveNull()
    {
        // Arrange
        var repositorioFalso = new Mock<IProductoRepository>();
        repositorioFalso
            .Setup(r => r.ObtenerPorIdAsync(99))
            .ReturnsAsync((Producto?)null);

        var servicio = new ProductoService(repositorioFalso.Object);

        // Act
        var resultado = await servicio.ObtenerPorIdAsync(99);

        // Assert
        Assert.Null(resultado);
    }
}