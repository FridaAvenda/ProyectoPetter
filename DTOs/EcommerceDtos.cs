namespace EcommerceApi.DTOs;

public record LoginRequestDto(string Email, string Password);
public record LoginResponseDto(string Token, string Email, string Rol);

public record ProductoCreateDto(string Nombre, decimal PrecioMxn, int Stock, int CategoriaId);
public record ProductoUpdateDto(string Nombre, decimal PrecioMxn, int Stock, int CategoriaId);
public record ProductoResponseDto(int Id, string Nombre, decimal PrecioMxn, decimal? PrecioUsd, int Stock, string CategoriaNombre);

public record OrdenCreateDto(int UsuarioId, string TipoEnvio, List<ItemOrdenDto> Items);
public record ItemOrdenDto(int ProductoId, int Cantidad);
public record OrdenResponseDto(int Id, DateTime Fecha, string MetodoEnvio, decimal CostoEnvio, decimal TotalMxn);
