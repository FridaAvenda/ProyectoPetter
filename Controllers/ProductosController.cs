using EcommerceApi.DTOs;
using EcommerceApi.Services;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductosController : ControllerBase
{
    private readonly IProductoService _service;
    private readonly IValidator<ProductoCreateDto> _validator;

    public ProductosController(IProductoService service, IValidator<ProductoCreateDto> validator)
    {
        _service = service;
        _validator = validator;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductoResponseDto>>> GetAll()
    {
        return Ok(await _service.ObtenerTodosAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductoResponseDto>> GetById(int id)
    {
        var producto = await _service.ObtenerPorIdAsync(id);
        if (producto == null) return NotFound(new { mensaje = "Producto no encontrado" });
        return Ok(producto);
    }

    [Authorize]
    [HttpPost]
    public async Task<ActionResult<ProductoResponseDto>> Create(ProductoCreateDto dto)
    {
        var validation = await _validator.ValidateAsync(dto);
        if (!validation.IsValid)
            return BadRequest(validation.Errors.Select(e => e.ErrorMessage));

        var (data, error) = await _service.CrearAsync(dto);
        if (error != null) return BadRequest(new { mensaje = error });

        return CreatedAtAction(nameof(GetById), new { id = data!.Id }, data);
    }

    [Authorize]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, ProductoUpdateDto dto)
    {
        var actualizado = await _service.ActualizarAsync(id, dto);
        if (!actualizado) return NotFound();
        return Ok(new { mensaje = "Producto actualizado" });
    }

    [Authorize]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var eliminado = await _service.EliminarAsync(id);
        if (!eliminado) return NotFound();
        return Ok(new { mensaje = "Producto eliminado" });
    }
}
