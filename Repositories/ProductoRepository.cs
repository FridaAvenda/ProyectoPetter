using EcommerceApi.Data;
using EcommerceApi.Models;
using Microsoft.EntityFrameworkCore;

namespace EcommerceApi.Repositories;

public class ProductoRepository : IProductoRepository
{
    private readonly AppDbContext _context;
    public ProductoRepository(AppDbContext context) => _context = context;

    public async Task<IEnumerable<Producto>> GetAllAsync() =>
        await _context.Productos.Include(p => p.Categoria).ToListAsync();

    public async Task<Producto?> GetByIdAsync(int id) =>
        await _context.Productos.Include(p => p.Categoria).FirstOrDefaultAsync(p => p.Id == id);

    public async Task<Producto> AddAsync(Producto producto)
    {
        _context.Productos.Add(producto);
        await _context.SaveChangesAsync();
        return (await GetByIdAsync(producto.Id))!;
    }

    public async Task UpdateAsync(Producto producto)
    {
        _context.Productos.Update(producto);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Producto producto)
    {
        _context.Productos.Remove(producto);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> CategoriaExistsAsync(int categoriaId) =>
        await _context.Categorias.AnyAsync(c => c.Id == categoriaId);
}
