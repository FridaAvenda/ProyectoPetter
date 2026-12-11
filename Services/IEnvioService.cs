namespace EcommerceApi.Services;

public interface IEnvioService
{
    decimal CalcularCostoEnvio(decimal subtotal);
}

public class EnvioEstandarService : IEnvioService
{
    public decimal CalcularCostoEnvio(decimal subtotal) => subtotal >= 1000 ? 0m : 150m;
}

public class EnvioExpressService : IEnvioService
{
    public decimal CalcularCostoEnvio(decimal subtotal) => 350m;
}
