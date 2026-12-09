using System;

namespace Productos.Domain.Entities;

public class Producto
{
    public int Id { get; private set; }    
    public string Nombre { get; set; }
    public decimal Precio { get; set; }
    public int Stock { get; set; }

    private Producto() { }   
    
    public Producto(string nombre, decimal precio, int stock)
    {
        if (string.IsNullOrWhiteSpace(nombre))
        {
            throw new ArgumentException("El nombre del producto no puede estar vacío.", nameof(nombre));
        }
        if (precio < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(precio), "El precio del producto no puede ser negativo.");
        }
        if (stock < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(stock), "El stock del producto no puede ser negativo.");
        }

        Nombre = nombre;
        Precio = precio;
        Stock = stock;
    }
}
