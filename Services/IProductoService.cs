using EcommerceApi.DTOs;

namespace EcommerceApi.Services;

public interface IProductoService
{
    Task<IEnumerable<ProductoResponseDto>> ObtenerTodosAsync();
    Task<ProductoResponseDto?> ObtenerPorIdAsync(int id);
    Task<(ProductoResponseDto? Data, string? Error)> CrearAsync(ProductoCreateDto dto);
    Task<bool> ActualizarAsync(int id, ProductoUpdateDto dto);
    Task<bool> EliminarAsync(int id);
}
