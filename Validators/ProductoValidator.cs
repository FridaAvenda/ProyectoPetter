using EcommerceApi.DTOs;
using FluentValidation;

namespace EcommerceApi.Validators;

public class ProductoCreateValidator : AbstractValidator<ProductoCreateDto>
{
    public ProductoCreateValidator()
    {
        RuleFor(x => x.Nombre).NotEmpty().MaximumLength(100);
        RuleFor(x => x.PrecioMxn).GreaterThan(0).WithMessage("El precio debe ser mayor a 0.");
        RuleFor(x => x.Stock).GreaterThanOrEqualTo(0);
        RuleFor(x => x.CategoriaId).GreaterThan(0);
    }
}
