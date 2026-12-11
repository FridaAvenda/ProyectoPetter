using EcommerceApi.Data;
using EcommerceApi.DTOs;
using EcommerceApi.Models;
using EcommerceApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EcommerceApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdenesController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IServiceProvider _serviceProvider;

    public OrdenesController(AppDbContext context, IServiceProvider serviceProvider)
    {
        _context = context;
        _serviceProvider = serviceProvider;
    }

    [HttpPost]
    public async Task<ActionResult<OrdenResponseDto>> CrearOrden(OrdenCreateDto dto)
    {
        if (dto.Items == null || !dto.Items.Any())
            return BadRequest(new { mensaje = "La orden debe tener al menos un producto." });

        var key = dto.TipoEnvio.ToLower() == "express" ? "express" : "estandar";
        var envioService = _serviceProvider.GetRequiredKeyedService<IEnvioService>(key);

        decimal subtotal = 0;
        var detalles = new List<DetalleOrden>();

        foreach (var item in dto.Items)
        {
            var prod = await _context.Productos.FindAsync(item.ProductoId);
            if (prod == null) return NotFound(new { mensaje = $"Producto {item.ProductoId} no existe" });

            subtotal += prod.PrecioMxn * item.Cantidad;
            detalles.Add(new DetalleOrden { ProductoId = prod.Id, Cantidad = item.Cantidad, PrecioUnitario = prod.PrecioMxn });
        }

        var costoEnvio = envioService.CalcularCostoEnvio(subtotal);
        var orden = new Orden
        {
            UsuarioId = dto.UsuarioId,
            MetodoEnvio = key,
            TotalMxn = subtotal + costoEnvio,
            Detalles = detalles
        };

        _context.Ordenes.Add(orden);
        await _context.SaveChangesAsync();

        return Created("", new OrdenResponseDto(orden.Id, orden.Fecha, orden.MetodoEnvio, costoEnvio, orden.TotalMxn));
    }
}
