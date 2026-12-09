using Productos.Domain.Entities;
using Xunit;
namespace Productos.Tests;

public class ProductoTests
{
    [Fact]
    public void Crear_ConDatosValidos_AsignaValores()
    {
        // Arrange
        string nombre = "Teclado";
        decimal precio = 15000.00m;
        int stock = 10;

        // Act
        var producto = new Producto(nombre, precio, stock);

        // Assert
        Assert.Equal(nombre, producto.Nombre);
        Assert.Equal(precio, producto.Precio);
        Assert.Equal(stock, producto.Stock);
    }

    [Fact]
    public void Crear_ConPrecioNegativo_LanzaExcepcion()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Producto("Teclado", -1m, 10));
    }
    [Fact]
    public void Crear_ConStockNegativo_LanzaExcepcion()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Producto("Teclado", 100m, -5));
    }

    [Fact]
    public void Crear_ConNombreVacio_LanzaExcepcion()
    {
        Assert.Throws<ArgumentException>(() => new Producto("", 100m, 10));
    }

}