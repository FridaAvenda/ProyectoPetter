namespace EcommerceApi.Services;

public interface ICurrencyService
{
    Task<decimal?> ConvertMxnToUsdAsync(decimal amountMxn);
}
