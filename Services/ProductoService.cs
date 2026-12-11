using EcommerceApi.DTOs;
using EcommerceApi.Models;
using EcommerceApi.Repositories;

namespace EcommerceApi.Services;

public class ProductoService : IProductoService
{
    private readonly IProductoRepository _repo;
    private readonly ICurrencyService _currencyService;

    public ProductoService(IProductoRepository repo, ICurrencyService currencyService)
    {
        _repo = repo;
        _currencyService = currencyService;
    }

    public async Task<IEnumerable<ProductoResponseDto>> ObtenerTodosAsync()
    {
        var productos = await _repo.GetAllAsync();
        return productos.Select(p => new ProductoResponseDto(
            p.Id, p.Nombre, p.PrecioMxn, null, p.Stock, p.Categoria?.Nombre ?? "Sin categoría"));
    }

    public async Task<ProductoResponseDto?> ObtenerPorIdAsync(int id)
    {
        var p = await _repo.GetByIdAsync(id);
        if (p == null) return null;

        var precioUsd = await _currencyService.ConvertMxnToUsdAsync(p.PrecioMxn);
        return new ProductoResponseDto(p.Id, p.Nombre, p.PrecioMxn, precioUsd, p.Stock, p.Categoria?.Nombre ?? "Sin categoría");
    }

    public async Task<(ProductoResponseDto? Data, string? Error)> CrearAsync(ProductoCreateDto dto)
    {
        if (!await _repo.CategoriaExistsAsync(dto.CategoriaId))
            return (null, "La categoría especificada no existe.");

        var entidad = new Producto
        {
            Nombre = dto.Nombre,
            PrecioMxn = dto.PrecioMxn,
            Stock = dto.Stock,
            CategoriaId = dto.CategoriaId
        };

        var creado = await _repo.AddAsync(entidad);
        var response = new ProductoResponseDto(creado.Id, creado.Nombre, creado.PrecioMxn, null, creado.Stock, creado.Categoria?.Nombre ?? "");
        return (response, null);
    }

    public async Task<bool> ActualizarAsync(int id, ProductoUpdateDto dto)
    {
        var existente = await _repo.GetByIdAsync(id);
        if (existente == null) return false;

        existente.Nombre = dto.Nombre;
        existente.PrecioMxn = dto.PrecioMxn;
        existente.Stock = dto.Stock;
        existente.CategoriaId = dto.CategoriaId;

        await _repo.UpdateAsync(existente);
        return true;
    }

    public async Task<bool> EliminarAsync(int id)
    {
        var existente = await _repo.GetByIdAsync(id);
        if (existente == null) return false;

        await _repo.DeleteAsync(existente);
        return true;
    }
}
