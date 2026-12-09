namespace Productos.Application.DTOs;

public record ProductoResponse(int Id, string Nombre, decimal Precio, int Stock);